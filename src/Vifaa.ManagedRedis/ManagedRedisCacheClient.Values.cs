namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <summary>
    /// The <see cref="GetValueIfExistsAsync{T}"/> operation reads one value, if the key is in the cache.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the value. It is read from JSON with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back.
    /// </param>
    /// <returns>
    /// A <see cref="ManagedRedisCacheResult{T}"/>. Its <see cref="ManagedRedisCacheResult{T}.HasValue"/> tells a
    /// missing key from a stored <c>null</c> or default value.
    /// </returns>
    /// <remarks>
    /// <para>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code
    /// of Redis, when there is one.</para>
    /// <para>A stored value that is not JSON for <typeparamref name="T"/> fails with the error code
    /// <c>InvalidValue</c>.</para>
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
    public async Task<ManagedRedisCacheResult<T>> GetValueIfExistsAsync<T>(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var json = await ReadAsync(key, cancellationToken).ConfigureAwait(false);
        return json == null ? default : new ManagedRedisCacheResult<T>(ManagedRedisValueSerializer.Deserialize<T>(json));
    }

    /// <summary>
    /// The <see cref="SetValueAsync{T}"/> operation stores one value for a limited time. It replaces the value
    /// and the expiration that the key had.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the value. It is written as JSON with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="value">
    /// The value to store. A <c>null</c> is stored too, and is read back as a value that was found.
    /// </param>
    /// <param name="expiration">
    /// How long the value is kept, from one millisecond up. The value may leave the cache earlier when memory
    /// runs out.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back, so the change may still happen.
    /// </param>
    /// <returns>
    /// A task that ends when the value is stored.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than one millisecond, or is <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    public async Task SetValueAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        ManagedRedisArguments.RequireExpiration(expiration);
        await WriteAsync(key, ManagedRedisValueSerializer.Serialize(value), expiration, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="GetOrCreateValueAsync{T}"/> operation reads one value. If the key is not in the cache, it
    /// runs <paramref name="valueFactory"/> and stores the result.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the value. It is stored as JSON with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="valueFactory">
    /// Creates the value. It gets the <paramref name="cancellationToken"/> of the caller that runs it. It must
    /// not ask this method for the same key, because it would wait for itself.
    /// </param>
    /// <param name="expiration">
    /// How long a created value is kept, from one millisecond up. The expiration of a value that was found does
    /// not change.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back, so the change may still happen.
    /// </param>
    /// <returns>
    /// The stored value, or the one that was created.
    /// </returns>
    /// <remarks>
    /// <para>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code
    /// of Redis, when there is one.</para>
    /// <para>Callers that ask this client for the same key and type at the same time share one run of
    /// <paramref name="valueFactory"/>, and its failure. If the caller that runs it is cancelled, another one
    /// takes over. Other processes do not take part, so each may create the value once.</para>
    /// <para>A <c>null</c> result is stored like any other value. A stored value that is not JSON for
    /// <typeparamref name="T"/> is created again and replaced.</para>
    /// <para>An error of <paramref name="valueFactory"/> reaches the caller unchanged, and nothing is
    /// stored.</para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than one millisecond, or is <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    public async Task<T> GetOrCreateValueAsync<T>(string key, Func<CancellationToken, Task<T>> valueFactory, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (valueFactory == null) throw new ArgumentNullException(nameof(valueFactory));
        ManagedRedisArguments.RequireExpiration(expiration);
        return await _valueCreator.GetOrCreateAsync(key, async () => {
            var stored = await ReadAsync(key, cancellationToken).ConfigureAwait(false);
            if (stored != null && ManagedRedisValueSerializer.TryDeserialize<T>(stored, out var found)) return (found, stored);

            var created = await valueFactory(cancellationToken).ConfigureAwait(false);
            var json = ManagedRedisValueSerializer.Serialize(created);
            await WriteAsync(key, json, expiration, cancellationToken).ConfigureAwait(false);
            return (created, json);
        }, cancellationToken).ConfigureAwait(false);
    }
}
