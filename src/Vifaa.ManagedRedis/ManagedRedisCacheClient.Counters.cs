namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public Task<long> IncrementCounterAsync(string key, TimeSpan expiration, long value = 1, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        ManagedRedisArguments.RequireExpiration(expiration);
        // The expiration is set only when the counter has none, so the counter counts within a fixed window.
        return WriteWithExpirationAsync(key, expiration, database => database.StringIncrementAsync(key, value), ExpireWhen.HasNoExpiry,
            "Failed to increment the counter.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<long?> GetCounterIfExistsAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var value = await SendAsync(database => database.StringGetAsync(key), "Failed to read the counter.", cancellationToken).ConfigureAwait(false);
        if (value.IsNull) return null;
        return value.TryParse(out long count) ? count : throw new InvalidOperationException("The key does not hold a counter.");
    }
}
