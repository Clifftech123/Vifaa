namespace Vifaa.ManagedRedis;

/// <summary>Caches values in Azure Managed Redis, each for a limited time.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddManagedRedisCache(...)</c> and inject this interface.</para>
/// <para>Every write needs an expiration, so no key stays in the cache by accident. Vifaa never writes a key or a value to a message of its own exceptions.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/managedredis.md">the Vifaa Managed Redis guide</see>.</para>
/// </remarks>
public interface IManagedRedisCacheClient {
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
    Task<ManagedRedisCacheResult<T>> GetValueIfExistsAsync<T>(string key, CancellationToken cancellationToken = default);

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
    Task SetValueAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default);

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
    Task<T> GetOrCreateValueAsync<T>(string key, Func<CancellationToken, Task<T>> valueFactory, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetTextIfExistsAsync"/> operation reads one value as UTF-8 text, if the key is in the
    /// cache.
    /// </summary>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back.
    /// </param>
    /// <returns>
    /// The text, or <c>null</c> if the key is not in the cache.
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
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<string?> GetTextIfExistsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetTextAsync"/> operation stores text as UTF-8 for a limited time, without turning it into
    /// JSON. It replaces the value and the expiration that the key had.
    /// </summary>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="text">
    /// The text to store. It may be empty.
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
    /// A task that ends when the text is stored.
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
    Task SetTextAsync(string key, string text, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetBytesIfExistsAsync"/> operation reads the bytes of one value, if the key is in the
    /// cache.
    /// </summary>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken
    /// back.
    /// </param>
    /// <returns>
    /// The bytes, or <c>null</c> if the key is not in the cache.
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
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<byte[]?> GetBytesIfExistsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetBytesAsync"/> operation stores bytes as they are for a limited time. It replaces the
    /// value and the expiration that the key had.
    /// </summary>
    /// <param name="key">
    /// The key of the value. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="bytes">
    /// The bytes to store. The array may be empty. Do not change it before the operation ends.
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
    /// A task that ends when the bytes are stored.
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
    Task SetBytesAsync(string key, byte[] bytes, TimeSpan expiration, CancellationToken cancellationToken = default);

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
    Task<bool> DeleteValueAsync(string key, CancellationToken cancellationToken = default);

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
    Task<bool> ValueExistsAsync(string key, CancellationToken cancellationToken = default);
}
