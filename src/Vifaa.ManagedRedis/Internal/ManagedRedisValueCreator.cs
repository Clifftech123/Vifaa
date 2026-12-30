using System.Collections.Concurrent;

namespace Vifaa.ManagedRedis.Internal;

/// <summary>
/// Lets one caller of this process look up and create a missing value, while the others with the same key and type
/// wait for its result.
/// </summary>
internal sealed class ManagedRedisValueCreator {
    // The result is the JSON, so that every caller gets an object of its own. It is null when the caller doing the
    // work was cancelled, which is no reason to fail the others.
    private readonly ConcurrentDictionary<(string Key, Type Type), TaskCompletionSource<byte[]?>> _running = new();

    /// <summary>Runs <paramref name="create"/>, or waits for the caller that is already running it.</summary>
    /// <param name="key">The cache key.</param>
    /// <param name="create">Finds or creates the value, and returns it with its JSON.</param>
    /// <param name="cancellationToken">The token of this caller, which <paramref name="create"/> uses too.</param>
    internal async Task<T> GetOrCreateAsync<T>(string key, Func<Task<(T Value, byte[] Json)>> create, CancellationToken cancellationToken) {
        while (true) {
            cancellationToken.ThrowIfCancellationRequested();
            var own = new TaskCompletionSource<byte[]?>(TaskCreationOptions.RunContinuationsAsynchronously);
            var running = _running.GetOrAdd((key, typeof(T)), own);
            if (running != own) {
                var json = await running.Task.WaitForAsync(cancellationToken).ConfigureAwait(false);
                if (json != null) return ManagedRedisValueSerializer.Deserialize<T>(json);
                continue;
            }

            // The entry is removed before the others are told, so that one of them can take over.
            try {
                var created = await create().ConfigureAwait(false);
                _running.TryRemove((key, typeof(T)), out _);
                own.SetResult(created.Json);
                return created.Value;
            }
            catch (Exception error) {
                _running.TryRemove((key, typeof(T)), out _);
                if (cancellationToken.IsCancellationRequested) {
                    own.TrySetResult(null);
                }
                else {
                    own.TrySetException(error);
                    // Looked at here, because there may be nobody waiting.
                    _ = own.Task.Exception;
                }
                throw;
            }
        }
    }
}
