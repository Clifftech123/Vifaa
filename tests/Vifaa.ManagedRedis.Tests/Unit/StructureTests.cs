namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>Counters, hashes, lists, sets, sorted sets, locks and expirations, against a stand-in connection.</summary>
[Trait("Category", "Unit")]
public class StructureTests {
    private static readonly TimeSpan s_expiration = TimeSpan.FromMinutes(5);

    private readonly FakeRedis _redis = new();
    private readonly Mock<ITransactionAsync> _transaction = new();

    public StructureTests() {
        _redis.Database.As<IDatabaseAsync>().Setup(x => x.CreateTransaction(It.IsAny<object>())).Returns(_transaction.Object);
        _transaction.Setup(x => x.ExecuteAsync(It.IsAny<CommandFlags>())).ReturnsAsync(true);
        _transaction.Setup(x => x.KeyExpireAsync(It.IsAny<RedisKey>(), It.IsAny<TimeSpan?>(), It.IsAny<ExpireWhen>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(true);
    }

    private void VerifyExpiration(string key, ExpireWhen when) =>
        _transaction.Verify(x => x.KeyExpireAsync(key, s_expiration, when, It.IsAny<CommandFlags>()), Times.Once);

    [Fact]
    public async Task ACounterSetsItsWindowOnlyWhenItIsCreated() {
        _transaction.Setup(x => x.StringIncrementAsync("hits", 3L, It.IsAny<CommandFlags>())).ReturnsAsync(7);

        Assert.Equal(7, await _redis.Client().IncrementCounterAsync("hits", s_expiration, 3));

        VerifyExpiration("hits", ExpireWhen.HasNoExpiry);
        _redis.Database.Verify(x => x.StringIncrementAsync(It.IsAny<RedisKey>(), It.IsAny<long>(), It.IsAny<CommandFlags>()), Times.Never);
    }

    [Fact]
    public async Task ACounterIsReadAsANumber() {
        _redis.Values["hits"] = 42;
        _redis.Values["name"] = "ama";

        Assert.Equal(42, await _redis.Client().GetCounterIfExistsAsync("hits"));
        Assert.Null(await _redis.Client().GetCounterIfExistsAsync("missing"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => _redis.Client().GetCounterIfExistsAsync("name"));
    }

    [Fact]
    public async Task AWriteThatDidNotRunFails() {
        _transaction.Setup(x => x.ExecuteAsync(It.IsAny<CommandFlags>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<AzureServiceException>(() => _redis.Client().AddSetMembersAsync("tags", ["a"], s_expiration));
    }

    [Fact]
    public async Task HashFieldsAreWrittenWithTheirExpiration() {
        HashEntry[]? written = null;
        _transaction.Setup(x => x.HashSetAsync("user:1", It.IsAny<HashEntry[]>(), It.IsAny<CommandFlags>()))
            .Callback((RedisKey _, HashEntry[] entries, CommandFlags _) => written = entries).Returns(Task.CompletedTask);

        await _redis.Client().SetHashFieldsAsync("user:1", new Dictionary<string, string> { ["name"] = "Ama", ["city"] = "Accra" }, s_expiration);

        Assert.Equal(["name=Ama", "city=Accra"], written!.Select(entry => $"{entry.Name}={entry.Value}"));
        VerifyExpiration("user:1", ExpireWhen.Always);
    }

    [Fact]
    public async Task HashFieldsAreRead() {
        _redis.Database.Setup(x => x.HashGetAllAsync("user:1", It.IsAny<CommandFlags>()))
            .ReturnsAsync([new HashEntry("name", "Ama"), new HashEntry("city", "Accra")]);
        _redis.Database.Setup(x => x.HashGetAsync("user:1", "age", It.IsAny<CommandFlags>())).ReturnsAsync(RedisValue.Null);

        var fields = await _redis.Client().GetHashFieldsAsync("user:1");

        Assert.Equal("Accra", fields["city"]);
        Assert.Null(await _redis.Client().GetHashFieldIfExistsAsync("user:1", "age"));
    }

    [Fact]
    public async Task ListItemsGoToTheChosenEnd() {
        _transaction.Setup(x => x.ListRightPushAsync("jobs", It.IsAny<RedisValue[]>(), It.IsAny<When>(), It.IsAny<CommandFlags>())).ReturnsAsync(2);
        _transaction.Setup(x => x.ListLeftPushAsync("jobs", It.IsAny<RedisValue[]>(), It.IsAny<When>(), It.IsAny<CommandFlags>())).ReturnsAsync(3);

        Assert.Equal(2, await _redis.Client().AddListItemsAsync("jobs", ["a", "b"], s_expiration));
        Assert.Equal(3, await _redis.Client().AddListItemsAsync("jobs", ["c"], s_expiration, addToStart: true));
    }

    [Fact]
    public async Task AnEmptyListGivesNoItem() {
        _redis.Database.Setup(x => x.ListLeftPopAsync("jobs", It.IsAny<CommandFlags>())).ReturnsAsync(RedisValue.Null);
        _redis.Database.Setup(x => x.ListRightPopAsync("jobs", It.IsAny<CommandFlags>())).ReturnsAsync("last");

        Assert.Null(await _redis.Client().RemoveFirstListItemAsync("jobs"));
        Assert.Equal("last", await _redis.Client().RemoveLastListItemAsync("jobs"));
    }

    [Fact]
    public async Task SortedSetMembersComeBackWithTheirScores() {
        _redis.Database.Setup(x => x.SortedSetRangeByRankWithScoresAsync("board", 0, 2, Order.Descending, It.IsAny<CommandFlags>()))
            .ReturnsAsync([new SortedSetEntry("kofi", 90), new SortedSetEntry("ama", 80)]);

        var top = await _redis.Client().GetSortedSetMembersByRankAsync("board", 0, 2, descending: true);

        Assert.Equal(["kofi:90", "ama:80"], top.Select(entry => $"{entry.Member}:{entry.Score}"));
    }

    [Fact]
    public async Task BadItemsAndScoresAreRejectedBeforeSending() {
        var client = _redis.Client();

        await Assert.ThrowsAsync<ArgumentException>(() => client.AddSetMembersAsync("tags", [], s_expiration));
        await Assert.ThrowsAsync<ArgumentException>(() => client.AddListItemsAsync("jobs", ["a", null!], s_expiration));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.IncrementSortedSetScoreAsync("board", "ama", double.NaN, s_expiration));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.AddSetMembersAsync("tags", ["a"], TimeSpan.Zero));
        _redis.Database.As<IDatabaseAsync>().Verify(x => x.CreateTransaction(It.IsAny<object>()), Times.Never);
    }

    [Fact]
    public async Task ALockIsHeldByOneCallerAndReleasedOnce() {
        RedisValue heldBy = RedisValue.Null;
        _redis.Database.Setup(x => x.LockTakeAsync("job", It.IsAny<RedisValue>(), s_expiration, It.IsAny<CommandFlags>()))
            .Returns((RedisKey _, RedisValue token, TimeSpan _, CommandFlags _) => {
                if (!heldBy.IsNull) return Task.FromResult(false);
                heldBy = token;
                return Task.FromResult(true);
            });
        _redis.Database.Setup(x => x.LockReleaseAsync("job", It.IsAny<RedisValue>(), It.IsAny<CommandFlags>()))
            .Returns((RedisKey _, RedisValue token, CommandFlags _) => Task.FromResult(token == heldBy));

        await using (var first = await _redis.Client().AcquireLockAsync("job", s_expiration)) {
            Assert.NotNull(first);
            Assert.Null(await _redis.Client().AcquireLockAsync("job", s_expiration));
        }

        _redis.Database.Verify(x => x.LockReleaseAsync("job", heldBy, It.IsAny<CommandFlags>()), Times.Once);
    }

    [Fact]
    public async Task AReleasedLockIsNotReleasedOrExtendedAgain() {
        _redis.Database.Setup(x => x.LockTakeAsync("job", It.IsAny<RedisValue>(), s_expiration, It.IsAny<CommandFlags>())).ReturnsAsync(true);
        _redis.Database.Setup(x => x.LockReleaseAsync("job", It.IsAny<RedisValue>(), It.IsAny<CommandFlags>())).ReturnsAsync(true);
        var held = (await _redis.Client().AcquireLockAsync("job", s_expiration))!;

        Assert.True(await held.ReleaseAsync());
        Assert.False(await held.ReleaseAsync());
        Assert.False(await held.ExtendAsync(s_expiration));
        _redis.Database.Verify(x => x.LockExtendAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan>(), It.IsAny<CommandFlags>()), Times.Never);
    }

    [Fact]
    public async Task AMessageIsPublishedToALiteralChannel() {
        _redis.Database.Setup(x => x.PublishAsync(It.IsAny<RedisChannel>(), "hello", It.IsAny<CommandFlags>())).ReturnsAsync(2);

        Assert.Equal(2, await _redis.Client().PublishMessageAsync("news.*", "hello"));

        _redis.Database.Verify(x => x.PublishAsync(It.Is<RedisChannel>(channel => !channel.IsPattern && channel == RedisChannel.Literal("news.*")),
            "hello", It.IsAny<CommandFlags>()));
    }

    [Fact]
    public async Task ExpirationsAreReadAndSet() {
        _redis.Database.Setup(x => x.KeyTimeToLiveAsync("session", It.IsAny<CommandFlags>())).ReturnsAsync(TimeSpan.FromSeconds(30));
        _redis.Database.Setup(x => x.KeyExpireAsync("session", s_expiration, ExpireWhen.Always, It.IsAny<CommandFlags>())).ReturnsAsync(true);

        Assert.Equal(TimeSpan.FromSeconds(30), await _redis.Client().GetTimeToLiveAsync("session"));
        Assert.True(await _redis.Client().SetExpirationAsync("session", s_expiration));
    }
}
