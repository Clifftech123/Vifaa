namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public Task<long> AddListItemsAsync(string key, IEnumerable<string> items, TimeSpan expiration, bool addToStart = false, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var values = ManagedRedisArguments.RequireItems(items, nameof(items));
        ManagedRedisArguments.RequireExpiration(expiration);
        return WriteWithExpirationAsync(key, expiration,
            database => addToStart ? database.ListLeftPushAsync(key, values) : database.ListRightPushAsync(key, values), ExpireWhen.Always,
            "Failed to add items to the list.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<string?> RemoveFirstListItemAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var value = await SendAsync(database => database.ListLeftPopAsync(key), "Failed to take an item from the list.", cancellationToken).ConfigureAwait(false);
        return value.IsNull ? null : (string?)value;
    }

    /// <inheritdoc/>
    public async Task<string?> RemoveLastListItemAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var value = await SendAsync(database => database.ListRightPopAsync(key), "Failed to take an item from the list.", cancellationToken).ConfigureAwait(false);
        return value.IsNull ? null : (string?)value;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<string>> GetListItemsAsync(string key, long start = 0, long stop = -1, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var values = await SendAsync(database => database.ListRangeAsync(key, start, stop), "Failed to read the list.", cancellationToken).ConfigureAwait(false);
        return values.Select(value => (string)value!).ToList();
    }

    /// <inheritdoc/>
    public Task<long> GetListLengthAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return SendAsync(database => database.ListLengthAsync(key), "Failed to read the length of the list.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task TrimListAsync(string key, long start, long stop, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return SendAsync(async database => {
            await database.ListTrimAsync(key, start, stop).ConfigureAwait(false);
            return true;
        }, "Failed to trim the list.", cancellationToken);
    }
}
