namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public Task<long> AddSetMembersAsync(string key, IEnumerable<string> members, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var values = ManagedRedisArguments.RequireItems(members, nameof(members));
        ManagedRedisArguments.RequireExpiration(expiration);
        return WriteWithExpirationAsync(key, expiration, database => database.SetAddAsync(key, values), ExpireWhen.Always,
            "Failed to add members to the set.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> RemoveSetMembersAsync(string key, IEnumerable<string> members, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var values = ManagedRedisArguments.RequireItems(members, nameof(members));
        return SendAsync(database => database.SetRemoveAsync(key, values), "Failed to remove members from the set.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<string>> GetSetMembersAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var values = await SendAsync(database => database.SetMembersAsync(key), "Failed to read the set.", cancellationToken).ConfigureAwait(false);
        return values.Select(value => (string)value!).ToList();
    }

    /// <inheritdoc/>
    public Task<bool> SetMemberExistsAsync(string key, string member, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (member == null) throw new ArgumentNullException(nameof(member));
        return SendAsync(database => database.SetContainsAsync(key, member), "Failed to look up a member of the set.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> GetSetLengthAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return SendAsync(database => database.SetLengthAsync(key), "Failed to read the size of the set.", cancellationToken);
    }
}
