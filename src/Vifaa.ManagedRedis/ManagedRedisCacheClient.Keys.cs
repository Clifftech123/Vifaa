namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <summary>
    /// The <see cref="DeleteValueAsync"/> operation removes one value from the cache. It does nothing if the key
    /// is not there.
    /// </summary>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back, so the change may still happen.
    /// </param>
    /// <returns>
    /// <c>true</c> if a value was removed, or <c>false</c> if the key was not in the cache.
    /// </returns>
    /// <remarks>
    /// <para>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code
    /// of Redis, when there is one.</para>
    /// <para>When a retry follows a lost reply, the result can be <c>false</c> although this call removed the
    /// value.</para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    public async Task<bool> DeleteValueAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return await SendAsync(database => database.KeyDeleteAsync(key), "Failed to delete from the cache.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="ValueExistsAsync"/> operation checks whether a key is in the cache, without reading its
    /// value.
    /// </summary>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back.
    /// </param>
    /// <returns>
    /// <c>true</c> if the key is in the cache.
    /// </returns>
    /// <remarks>
    /// <para>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code
    /// of Redis, when there is one.</para>
    /// <para>The value can expire right after the check. To use it, read it and look at the result
    /// instead.</para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    public async Task<bool> ValueExistsAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return await SendAsync(database => database.KeyExistsAsync(key), "Failed to look up a key in the cache.", cancellationToken).ConfigureAwait(false);
    }
}
