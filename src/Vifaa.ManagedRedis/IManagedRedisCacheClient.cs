namespace Vifaa.ManagedRedis;

/// <summary>
/// Caches values in Azure Managed Redis, each for a limited time: values, text and bytes, counters, hashes, lists,
/// sets and sorted sets, with locks and published messages.
/// </summary>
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

    /// <summary>
    /// The <see cref="GetTimeToLiveAsync"/> operation reads how long a key is still kept.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The time left, or <c>null</c> if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<TimeSpan?> GetTimeToLiveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetExpirationAsync"/> operation sets a new expiration on a key, such as to keep a session for
    /// longer.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// <c>true</c> if it was set; <c>false</c> if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<bool> SetExpirationAsync(string key, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PublishMessageAsync"/> operation publishes a message to the subscribers of a channel. Nothing
    /// is kept: a subscriber that is not connected misses it.
    /// </summary>
    /// <param name="channel">
    /// The name of the channel.
    /// </param>
    /// <param name="message">
    /// The text of the message.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// How many subscribers received it. In a clustered cache, only those on the node that received the message are
    /// counted.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> PublishMessageAsync(string channel, string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="IncrementCounterAsync"/> operation adds to a counter, creating it at zero first. It is safe
    /// when many callers count at once.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="expiration">
    /// How long the counter is kept. It is set when the counter is created, and later increments keep it, so the
    /// counter counts within a fixed window, as a rate limit needs.
    /// </param>
    /// <param name="value">
    /// The amount to add. Negative to subtract.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The value after the increment.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<long> IncrementCounterAsync(string key, TimeSpan expiration, long value = 1, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetCounterIfExistsAsync"/> operation reads a counter.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The value, or <c>null</c> if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The key holds text that is not a whole number.
    /// </exception>
    Task<long?> GetCounterIfExistsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetHashFieldsAsync"/> operation sets fields of a hash, creating it if needed, and keeps the
    /// other fields.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="fields">
    /// The names and values of the fields: 1 to 10,000.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now. Each write sets it again for the whole key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when they are stored.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task SetHashFieldsAsync(string key, IEnumerable<KeyValuePair<string, string>> fields, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetHashFieldIfExistsAsync"/> operation reads one field of a hash.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="field">
    /// The name of the field.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The value, or <c>null</c> if the hash or the field is not there.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<string?> GetHashFieldIfExistsAsync(string key, string field, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetHashFieldsAsync"/> operation reads every field of a hash.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The fields and values. Empty if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<IReadOnlyDictionary<string, string>> GetHashFieldsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="HashFieldExistsAsync"/> operation checks whether a hash has a field.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="field">
    /// The name of the field.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// <c>true</c> when it has; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<bool> HashFieldExistsAsync(string key, string field, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteHashFieldsAsync"/> operation deletes fields of a hash. Deleting the last field deletes
    /// the key.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="fields">
    /// The names of the fields: 1 to 10,000.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// How many fields were deleted.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> DeleteHashFieldsAsync(string key, IEnumerable<string> fields, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="IncrementHashFieldAsync"/> operation adds to a whole-number field of a hash, creating it at
    /// zero first.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="field">
    /// The name of the field.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now. Each write sets it again for the whole key.
    /// </param>
    /// <param name="value">
    /// The amount to add. Negative to subtract.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The value after the increment.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<long> IncrementHashFieldAsync(string key, string field, TimeSpan expiration, long value = 1, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddListItemsAsync"/> operation adds items to a list, creating it if needed.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="items">
    /// The items: 1 to 10,000.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now. Each write sets it again for the whole key.
    /// </param>
    /// <param name="addToStart">
    /// Optional. <c>true</c> adds them at the start, each before the one before it; the default adds them at the
    /// end, in order.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The length of the list after the add.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<long> AddListItemsAsync(string key, IEnumerable<string> items, TimeSpan expiration, bool addToStart = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveFirstListItemAsync"/> operation removes and returns the first item of a list. With
    /// <see cref="AddListItemsAsync"/> at the end, the list works as a queue.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The item, or <c>null</c> if the list is empty or not there.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<string?> RemoveFirstListItemAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveLastListItemAsync"/> operation removes and returns the last item of a list. With
    /// <see cref="AddListItemsAsync"/> at the end, the list works as a stack.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The item, or <c>null</c> if the list is empty or not there.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<string?> RemoveLastListItemAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetListItemsAsync"/> operation reads items of a list by position, without removing them.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="start">
    /// Optional. The position of the first item, from 0. A negative position counts from the end: -1 is the last
    /// item.
    /// </param>
    /// <param name="stop">
    /// Optional. The position of the last item, included. The default reads to the end.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The items. Empty if there are none in the range.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<IReadOnlyList<string>> GetListItemsAsync(string key, long start = 0, long stop = -1, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetListLengthAsync"/> operation reads the number of items in a list.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The length. 0 if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> GetListLengthAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="TrimListAsync"/> operation keeps only the items of a list between two positions, such as the
    /// latest 100.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="start">
    /// The position of the first item to keep, from 0. Negative counts from the end.
    /// </param>
    /// <param name="stop">
    /// The position of the last item to keep, included.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the list is trimmed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task TrimListAsync(string key, long start, long stop, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddSetMembersAsync"/> operation adds members to a set, creating it if needed. A set keeps
    /// each member once.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="members">
    /// The members: 1 to 10,000.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now. Each write sets it again for the whole key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// How many members were new.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<long> AddSetMembersAsync(string key, IEnumerable<string> members, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveSetMembersAsync"/> operation removes members from a set.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="members">
    /// The members: 1 to 10,000.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// How many members were removed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> RemoveSetMembersAsync(string key, IEnumerable<string> members, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSetMembersAsync"/> operation reads every member of a set, in no particular order.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The members. Empty if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<IReadOnlyList<string>> GetSetMembersAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetMemberExistsAsync"/> operation checks whether a set has a member.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="member">
    /// The member.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// <c>true</c> when it has; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<bool> SetMemberExistsAsync(string key, string member, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSetLengthAsync"/> operation reads the number of members of a set.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The number. 0 if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> GetSetLengthAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddSortedSetMembersAsync"/> operation adds members to a sorted set with their scores, or
    /// replaces the score of members it has.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="members">
    /// The members and their scores: 1 to 10,000.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now. Each write sets it again for the whole key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// How many members were new.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<long> AddSortedSetMembersAsync(string key, IEnumerable<KeyValuePair<string, double>> members, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="IncrementSortedSetScoreAsync"/> operation adds to the score of a member, adding it at zero
    /// first, such as for a leaderboard.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="member">
    /// The member.
    /// </param>
    /// <param name="value">
    /// The amount to add. Negative to subtract.
    /// </param>
    /// <param name="expiration">
    /// How long the key is kept from now. Each write sets it again for the whole key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The score after the increment.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="value"/> is not a number.
    /// </exception>
    Task<double> IncrementSortedSetScoreAsync(string key, string member, double value, TimeSpan expiration, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSortedSetMembersByRankAsync"/> operation reads members of a sorted set by their position
    /// in score order.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="start">
    /// Optional. The position of the first member, from 0. Negative counts from the end.
    /// </param>
    /// <param name="stop">
    /// Optional. The position of the last member, included. The default reads to the end.
    /// </param>
    /// <param name="descending">
    /// Optional. <c>true</c> counts from the highest score, such as for a top-10.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The members with their scores.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<IReadOnlyList<ManagedRedisSortedSetEntry>> GetSortedSetMembersByRankAsync(string key, long start = 0, long stop = -1, bool descending = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSortedSetMembersByScoreAsync"/> operation reads the members of a sorted set whose scores
    /// are in a range, such as events between two times.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="minimum">
    /// Optional. The lowest score, included.
    /// </param>
    /// <param name="maximum">
    /// Optional. The highest score, included.
    /// </param>
    /// <param name="descending">
    /// Optional. <c>true</c> returns the highest scores first.
    /// </param>
    /// <param name="skip">
    /// Optional. How many matching members to skip, for paging.
    /// </param>
    /// <param name="take">
    /// Optional. How many members to return. -1 returns all.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The members with their scores.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A score is not a number, or <paramref name="skip"/> or <paramref name="take"/> is out of range.
    /// </exception>
    Task<IReadOnlyList<ManagedRedisSortedSetEntry>> GetSortedSetMembersByScoreAsync(string key, double minimum = double.NegativeInfinity, double maximum = double.PositiveInfinity, bool descending = false, long skip = 0, long take = -1, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSortedSetRankAsync"/> operation reads the position of a member in score order.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="member">
    /// The member.
    /// </param>
    /// <param name="descending">
    /// Optional. <c>true</c> counts from the highest score.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The position, from 0, or <c>null</c> if the member is not there.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long?> GetSortedSetRankAsync(string key, string member, bool descending = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSortedSetScoreAsync"/> operation reads the score of a member.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="member">
    /// The member.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The score, or <c>null</c> if the member is not there.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<double?> GetSortedSetScoreAsync(string key, string member, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveSortedSetMembersAsync"/> operation removes members from a sorted set.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="members">
    /// The members: 1 to 10,000.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// How many members were removed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> RemoveSortedSetMembersAsync(string key, IEnumerable<string> members, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSortedSetLengthAsync"/> operation reads the number of members of a sorted set.
    /// </summary>
    /// <param name="key">
    /// The key. Redis compares keys by their exact characters, including case.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// The number. 0 if the key is not in the cache.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// Redis, when there is one. A key that holds another type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task<long> GetSortedSetLengthAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AcquireLockAsync"/> operation takes a lock, so that only one caller at a time does a piece of
    /// work, if no one else holds it. It does not wait.
    /// </summary>
    /// <param name="key">
    /// The key of the lock. Use a key that holds nothing else.
    /// </param>
    /// <param name="expiration">
    /// How long the lock lasts if it is not released or extended.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to stop waiting. A command that was already sent is not taken back.
    /// </param>
    /// <returns>
    /// A <see cref="ManagedRedisLock"/> to release with <c>await using</c>, or <c>null</c> if someone else holds
    /// it.
    /// </returns>
    /// <remarks>
    /// The lock lives on one node. If that node fails over before it copies the lock, another caller can take it.
    /// Do not use it where two holders at once would lose data. An <see cref="AzureServiceException"/> will be
    /// thrown if a failure occurs. It carries the error code of Redis, when there is one. A key that holds another
    /// type of data fails with the error code <c>WrongType</c>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A key, name or list of items is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiration"/> is shorter than a millisecond or <see cref="TimeSpan.MaxValue"/>.
    /// </exception>
    Task<ManagedRedisLock?> AcquireLockAsync(string key, TimeSpan expiration, CancellationToken cancellationToken = default);
}
