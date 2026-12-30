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
}
