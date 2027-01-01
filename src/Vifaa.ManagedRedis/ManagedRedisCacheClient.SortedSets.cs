namespace Vifaa.ManagedRedis;

public partial class ManagedRedisCacheClient {
    /// <inheritdoc/>
    public Task<long> AddSortedSetMembersAsync(string key, IEnumerable<KeyValuePair<string, double>> members, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (members == null) throw new ArgumentNullException(nameof(members));
        var entries = members.Select(member => {
            if (member.Key == null) throw new ArgumentException("No member may be null.", nameof(members));
            ManagedRedisArguments.RequireScore(member.Value, nameof(members));
            return new SortedSetEntry(member.Key, member.Value);
        }).ToArray();
        if (entries.Length is 0 or > ManagedRedisArguments.MaxItems)
            throw new ArgumentException($"Give 1 to {ManagedRedisArguments.MaxItems} members.", nameof(members));
        ManagedRedisArguments.RequireExpiration(expiration);
        return WriteWithExpirationAsync(key, expiration, database => database.SortedSetAddAsync(key, entries), ExpireWhen.Always,
            "Failed to add members to the sorted set.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<double> IncrementSortedSetScoreAsync(string key, string member, double value, TimeSpan expiration, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (member == null) throw new ArgumentNullException(nameof(member));
        ManagedRedisArguments.RequireScore(value, nameof(value));
        ManagedRedisArguments.RequireExpiration(expiration);
        return WriteWithExpirationAsync(key, expiration, database => database.SortedSetIncrementAsync(key, member, value), ExpireWhen.Always,
            "Failed to change the score of a member.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ManagedRedisSortedSetEntry>> GetSortedSetMembersByRankAsync(string key, long start = 0, long stop = -1, bool descending = false,
        CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var entries = await SendAsync(database => database.SortedSetRangeByRankWithScoresAsync(key, start, stop, descending ? Order.Descending : Order.Ascending),
            "Failed to read the sorted set.", cancellationToken).ConfigureAwait(false);
        return ToEntries(entries);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ManagedRedisSortedSetEntry>> GetSortedSetMembersByScoreAsync(string key, double minimum = double.NegativeInfinity,
        double maximum = double.PositiveInfinity, bool descending = false, long skip = 0, long take = -1, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        ManagedRedisArguments.RequireScore(minimum, nameof(minimum));
        ManagedRedisArguments.RequireScore(maximum, nameof(maximum));
        if (skip < 0) throw new ArgumentOutOfRangeException(nameof(skip), "Skip zero or more members.");
        if (take < -1) throw new ArgumentOutOfRangeException(nameof(take), "Take zero or more members, or -1 for all.");
        var entries = await SendAsync(database => database.SortedSetRangeByScoreWithScoresAsync(key, minimum, maximum, Exclude.None,
            descending ? Order.Descending : Order.Ascending, skip, take), "Failed to read the sorted set.", cancellationToken).ConfigureAwait(false);
        return ToEntries(entries);
    }

    /// <inheritdoc/>
    public Task<long?> GetSortedSetRankAsync(string key, string member, bool descending = false, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (member == null) throw new ArgumentNullException(nameof(member));
        return SendAsync(database => database.SortedSetRankAsync(key, member, descending ? Order.Descending : Order.Ascending),
            "Failed to read the rank of a member.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<double?> GetSortedSetScoreAsync(string key, string member, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        if (member == null) throw new ArgumentNullException(nameof(member));
        return SendAsync(database => database.SortedSetScoreAsync(key, member), "Failed to read the score of a member.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> RemoveSortedSetMembersAsync(string key, IEnumerable<string> members, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        var values = ManagedRedisArguments.RequireItems(members, nameof(members));
        return SendAsync(database => database.SortedSetRemoveAsync(key, values), "Failed to remove members from the sorted set.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<long> GetSortedSetLengthAsync(string key, CancellationToken cancellationToken = default) {
        ManagedRedisArguments.RequireKey(key);
        return SendAsync(database => database.SortedSetLengthAsync(key), "Failed to read the size of the sorted set.", cancellationToken);
    }

    private static List<ManagedRedisSortedSetEntry> ToEntries(SortedSetEntry[] entries) =>
        entries.Select(entry => new ManagedRedisSortedSetEntry((string)entry.Element!, entry.Score)).ToList();
}
