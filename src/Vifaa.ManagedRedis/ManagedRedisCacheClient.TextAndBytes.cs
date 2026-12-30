using System.Text;

namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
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
    public async Task<string?> GetTextIfExistsAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var utf8 = await ReadAsync(key, cancellationToken).ConfigureAwait(false);
        return utf8 == null ? null : Encoding.UTF8.GetString(utf8);
    }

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
    public async Task SetTextAsync(string key, string text, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (text == null) throw new ArgumentNullException(nameof(text));
        ManagedRedisArguments.RequireExpiration(expiration);
        await WriteAsync(key, text, expiration, cancellationToken).ConfigureAwait(false);
    }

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
    public async Task<byte[]?> GetBytesIfExistsAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return await ReadAsync(key, cancellationToken).ConfigureAwait(false);
    }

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
    public async Task SetBytesAsync(string key, byte[] bytes, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (bytes == null) throw new ArgumentNullException(nameof(bytes));
        ManagedRedisArguments.RequireExpiration(expiration);
        await WriteAsync(key, bytes, expiration, cancellationToken).ConfigureAwait(false);
    }
}
