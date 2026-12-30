namespace Vifaa.ManagedRedis.Internal;

/// <summary>
/// Holds the one connection of a client. It opens on first use, is shared by every operation, and is opened again
/// by the next operation when an attempt fails.
/// </summary>
internal sealed class ManagedRedisConnection {
    private readonly object _gate = new();
    private readonly Func<Task<IConnectionMultiplexer>> _connect;
    private readonly Func<IConnectionMultiplexer, IDatabaseAsync> _getDatabase;
    private readonly bool _ownsMultiplexer;
    private Task<IConnectionMultiplexer>? _connecting;
    private bool _disposed;

    /// <summary>Uses connections that this package opens, and closes them.</summary>
    internal ManagedRedisConnection(Func<Task<IConnectionMultiplexer>> connect, Func<IConnectionMultiplexer, IDatabaseAsync> getDatabase) {
        _connect = connect;
        _getDatabase = getDatabase;
        _ownsMultiplexer = true;
    }

    /// <summary>Uses a connection of the application, which stays open.</summary>
    internal ManagedRedisConnection(IConnectionMultiplexer multiplexer) {
        _connecting = Task.FromResult(multiplexer);
        _connect = () => _connecting;
        _getDatabase = connected => connected.GetDatabase();
    }

    /// <summary>
    /// Returns the database, connecting first if needed. Cancelling stops this wait only: the attempt goes on for
    /// the other callers.
    /// </summary>
    internal async Task<IDatabaseAsync> GetDatabaseAsync(CancellationToken cancellationToken) {
        Task<IConnectionMultiplexer> connecting;
        lock (_gate) {
            if (_disposed) throw new ObjectDisposedException(nameof(ManagedRedisCacheClient));
            if (_connecting == null || _connecting.IsFaulted || _connecting.IsCanceled)
                _connecting = StartConnecting();
            connecting = _connecting;
        }
        return _getDatabase(await connecting.WaitForAsync(cancellationToken).ConfigureAwait(false));
    }

    private Task<IConnectionMultiplexer> StartConnecting() {
        // Not run by the caller, so that a slow credential does not hold the lock. The connection outlives the
        // request that opens it, so it must not keep the context of that request, such as its trace.
        if (ExecutionContext.IsFlowSuppressed()) return Task.Run(_connect);
        using (ExecutionContext.SuppressFlow()) return Task.Run(_connect);
    }

    internal async ValueTask DisposeAsync() {
        var multiplexer = Release();
        if (multiplexer != null) await multiplexer.DisposeAsync().ConfigureAwait(false);
    }

    internal void Dispose() => Release()?.Dispose();

    /// <summary>Refuses further use, and returns the open connection when this instance has to close it.</summary>
    private IConnectionMultiplexer? Release() {
        Task<IConnectionMultiplexer>? connecting;
        lock (_gate) {
            if (_disposed) return null;
            _disposed = true;
            connecting = _connecting;
        }
        if (!_ownsMultiplexer || connecting == null) return null;
        if (connecting.IsCompletedSuccessfully) return connecting.Result;

        // An attempt that is still running is not waited for, but what it opens must not stay open.
        _ = connecting.ContinueWith(attempt => {
            if (attempt.IsCompletedSuccessfully) attempt.Result.Dispose();
            else _ = attempt.Exception;
        }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
        return null;
    }
}
