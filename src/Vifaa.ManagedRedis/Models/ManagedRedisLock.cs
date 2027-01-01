namespace Vifaa.ManagedRedis.Models;

/// <summary>
/// A lock held in the cache, returned by <see cref="IManagedRedisCacheClient.AcquireLockAsync"/>. Disposing it releases it.
/// </summary>
/// <remarks>
/// The lock ends on its own when its expiration passes, so a crashed holder never blocks others for long.
/// Extend it before then if the work takes longer. Only the holder that took it can extend or release it.
/// </remarks>
public sealed class ManagedRedisLock : IAsyncDisposable {
    private readonly Func<TimeSpan, CancellationToken, Task<bool>> _extend;
    private readonly Func<CancellationToken, Task<bool>> _release;
    private int _released;

    internal ManagedRedisLock(string key, Func<TimeSpan, CancellationToken, Task<bool>> extend, Func<CancellationToken, Task<bool>> release) {
        Key = key;
        _extend = extend;
        _release = release;
    }

    /// <summary>The key of the lock.</summary>
    public string Key { get; }

    /// <summary>
    /// The <see cref="ExtendAsync"/> operation restarts the expiration of the lock, if this holder still has it.
    /// </summary>
    /// <param name="expiration">How long the lock lasts from now.</param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns><c>true</c> if it was extended; <c>false</c> if the lock had expired or was released.</returns>
    /// <remarks>An <see cref="AzureServiceException"/> will be thrown if a failure occurs.</remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.</exception>
    public Task<bool> ExtendAsync(TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireExpiration(expiration);
        return Volatile.Read(ref _released) == 1 ? Task.FromResult(false) : _extend(expiration, cancellationToken);
    }

    /// <summary>The <see cref="ReleaseAsync"/> operation releases the lock, if this holder still has it.</summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns><c>true</c> if it was released; <c>false</c> if it had expired or was already released.</returns>
    /// <remarks>An <see cref="AzureServiceException"/> will be thrown if a failure occurs.</remarks>
    public Task<bool> ReleaseAsync(CancellationToken cancellationToken = default) =>
        Interlocked.Exchange(ref _released, 1) == 1 ? Task.FromResult(false) : _release(cancellationToken);

    /// <summary>Releases the lock. A failure is ignored: the lock then ends when its expiration passes.</summary>
    /// <returns>A <see cref="ValueTask"/> that completes when the lock is released.</returns>
    public async ValueTask DisposeAsync() {
        try {
            await ReleaseAsync().ConfigureAwait(false);
        }
        catch (AzureServiceException) {
        }
    }
}
