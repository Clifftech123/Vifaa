namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public Task<TimeSpan?> GetTimeToLiveAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return SendAsync(database => database.KeyTimeToLiveAsync(key), "Failed to read the expiration of a key.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> SetExpirationAsync(string key, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        ManagedRedisArguments.RequireExpiration(expiration);
        return SendAsync(database => database.KeyExpireAsync(key, expiration, ExpireWhen.Always), "Failed to set the expiration of a key.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> PublishMessageAsync(string channel, string message, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireName(channel, nameof(channel));
        if (message == null) throw new ArgumentNullException(nameof(message));
        return SendAsync(database => database.PublishAsync(RedisChannel.Literal(channel), message), "Failed to publish the message.", cancellationToken);
    }
}
