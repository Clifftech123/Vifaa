namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public async Task<ManagedRedisLock?> AcquireLockAsync(string key, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        ManagedRedisArguments.RequireExpiration(expiration);
        // A random token marks this holder, so no one else can extend or release the lock.
        RedisValue token = Guid.NewGuid().ToString("N");
        var taken = await SendAsync(database => database.LockTakeAsync(key, token, expiration), "Failed to take the lock.", cancellationToken)
            .ConfigureAwait(false);
        if (!taken) return null;
        return new ManagedRedisLock(key,
            (extension, cancellation) => SendAsync(database => database.LockExtendAsync(key, token, extension), "Failed to extend the lock.", cancellation),
            cancellation => SendAsync(database => database.LockReleaseAsync(key, token), "Failed to release the lock.", cancellation));
    }
}
