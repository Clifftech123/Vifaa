namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public Task SetHashFieldsAsync(string key, IEnumerable<KeyValuePair<string, string>> fields, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (fields == null) throw new ArgumentNullException(nameof(fields));
        var entries = fields.Select(field => field.Key == null || field.Value == null
            ? throw new ArgumentException("No field name or value may be null.", nameof(fields))
            : new HashEntry(field.Key, field.Value)).ToArray();
        if (entries.Length is 0 or > ManagedRedisArguments.MaxItems)
            throw new ArgumentException($"Give 1 to {ManagedRedisArguments.MaxItems} fields.", nameof(fields));
        ManagedRedisArguments.RequireExpiration(expiration);
        return WriteWithExpirationAsync(key, expiration, async database => {
            await database.HashSetAsync(key, entries).ConfigureAwait(false);
            return true;
        }, ExpireWhen.Always, "Failed to set fields of the hash.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<string?> GetHashFieldIfExistsAsync(string key, string field, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (field == null) throw new ArgumentNullException(nameof(field));
        var value = await SendAsync(database => database.HashGetAsync(key, field), "Failed to read a field of the hash.", cancellationToken).ConfigureAwait(false);
        return value.IsNull ? null : (string?)value;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, string>> GetHashFieldsAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var entries = await SendAsync(database => database.HashGetAllAsync(key), "Failed to read the hash.", cancellationToken).ConfigureAwait(false);
        return entries.ToDictionary(entry => (string)entry.Name!, entry => (string)entry.Value!, StringComparer.Ordinal);
    }

    /// <inheritdoc/>
    public Task<bool> HashFieldExistsAsync(string key, string field, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (field == null) throw new ArgumentNullException(nameof(field));
        return SendAsync(database => database.HashExistsAsync(key, field), "Failed to look up a field of the hash.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> DeleteHashFieldsAsync(string key, IEnumerable<string> fields, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var names = ManagedRedisArguments.RequireItems(fields, nameof(fields));
        return SendAsync(database => database.HashDeleteAsync(key, names), "Failed to delete fields of the hash.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> IncrementHashFieldAsync(string key, string field, TimeSpan expiration, long value = 1, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (field == null) throw new ArgumentNullException(nameof(field));
        ManagedRedisArguments.RequireExpiration(expiration);
        return WriteWithExpirationAsync(key, expiration, database => database.HashIncrementAsync(key, field, value), ExpireWhen.Always,
            "Failed to increment a field of the hash.", cancellationToken);
    }
}
