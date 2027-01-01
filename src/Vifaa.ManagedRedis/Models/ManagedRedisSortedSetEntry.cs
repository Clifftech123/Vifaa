namespace Vifaa.ManagedRedis.Models;

/// <summary>A member of a sorted set and its score.</summary>
public sealed class ManagedRedisSortedSetEntry {
    /// <summary>Creates an entry.</summary>
    /// <param name="member">The member.</param>
    /// <param name="score">The score that orders the member.</param>
    public ManagedRedisSortedSetEntry(string member, double score) {
        Member = member;
        Score = score;
    }

    /// <summary>The member.</summary>
    public string Member { get; }

    /// <summary>The score that orders the member. Members with the same score are ordered by their text.</summary>
    public double Score { get; }
}
