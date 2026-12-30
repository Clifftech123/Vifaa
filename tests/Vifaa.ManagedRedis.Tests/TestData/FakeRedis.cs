using System.Collections.Concurrent;

namespace Vifaa.ManagedRedis.Tests.TestData;

/// <summary>Stands in for the StackExchange.Redis connection and keeps the values in memory. Nothing expires.</summary>
internal sealed class FakeRedis {
    internal FakeRedis() {
        Database.Setup(x => x.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .Returns((RedisKey key, CommandFlags _) => {
                Interlocked.Increment(ref _reads);
                return Task.FromResult(Values.TryGetValue(key!, out var value) ? value : RedisValue.Null);
            });
        Database.Setup(x => x.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<Expiration>(),
                It.IsAny<ValueCondition>(), It.IsAny<CommandFlags>()))
            .Returns((RedisKey key, RedisValue value, Expiration expiration, ValueCondition _, CommandFlags _) => {
                Values[key!] = value;
                Expirations[key!] = expiration;
                return Task.FromResult(true);
            });
        Database.Setup(x => x.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .Returns((RedisKey key, CommandFlags _) => Task.FromResult(Values.TryRemove(key!, out var _)));
        Database.Setup(x => x.KeyExistsAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .Returns((RedisKey key, CommandFlags _) => Task.FromResult(Values.ContainsKey(key!)));
        Multiplexer.Setup(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>())).Returns(Database.Object);
    }

    private int _reads;

    internal int Reads => _reads;

    internal ConcurrentDictionary<string, RedisValue> Values { get; } = new();

    internal ConcurrentDictionary<string, Expiration> Expirations { get; } = new();

    internal Mock<IDatabase> Database { get; } = new();

    internal Mock<IConnectionMultiplexer> Multiplexer { get; } = new();

    internal ManagedRedisCacheClient Client() => ManagedRedisCacheClient.FromClient(Multiplexer.Object);

    /// <summary>Makes every read answer with <paramref name="reply"/>.</summary>
    internal void ReadsAnswer(Func<Task<RedisValue>> reply) =>
        Database.Setup(x => x.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>())).Returns(reply);

    /// <summary>Makes every write answer with <paramref name="reply"/>.</summary>
    internal void WritesAnswer(Func<Task<bool>> reply) =>
        Database.Setup(x => x.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<Expiration>(),
            It.IsAny<ValueCondition>(), It.IsAny<CommandFlags>())).Returns(reply);
}
