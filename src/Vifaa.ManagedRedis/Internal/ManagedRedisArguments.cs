namespace Vifaa.ManagedRedis.Internal;

/// <summary>Checks keys and expirations before anything is sent.</summary>
internal static class ManagedRedisArguments {
    // Redis counts in whole milliseconds.
    private static readonly TimeSpan s_shortestExpiration = TimeSpan.FromMilliseconds(1);

    internal static void RequireKey(string key) => Guard.NotBlank(key, nameof(key));

    internal static void RequireExpiration(TimeSpan expiration) {
        if (expiration < s_shortestExpiration)
            throw new ArgumentOutOfRangeException(nameof(expiration), "The expiration must be at least one millisecond.");
        // StackExchange.Redis reads this value as "never expires".
        if (expiration == TimeSpan.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(expiration), "Every value needs an expiration. TimeSpan.MaxValue would keep it forever.");
    }

    // A Redis string holds at most 512 MB; a batch this size keeps one request well under the client's limits.
    internal const int MaxItems = 10_000;

    internal static void RequireName(string name, string parameterName) => Guard.NotBlank(name, parameterName);

    internal static RedisValue[] RequireItems(IEnumerable<string> items, string parameterName) {
        if (items == null) throw new ArgumentNullException(parameterName);
        var values = items.Select(item => item == null ? throw new ArgumentException("No item may be null.", parameterName) : (RedisValue)item).ToArray();
        if (values.Length is 0 or > MaxItems) throw new ArgumentException($"Give 1 to {MaxItems} items.", parameterName);
        return values;
    }

    internal static void RequireScore(double score, string parameterName) {
        if (double.IsNaN(score)) throw new ArgumentOutOfRangeException(parameterName, "A score must be a number.");
    }
}
