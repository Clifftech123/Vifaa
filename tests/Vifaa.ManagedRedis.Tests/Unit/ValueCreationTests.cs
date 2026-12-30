namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>Get-or-create, alone and with many callers at once.</summary>
[Trait("Category", "Unit")]
public class ValueCreationTests {
    private static readonly TimeSpan s_expiration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan s_patience = TimeSpan.FromSeconds(30);

    private readonly FakeRedis _redis = new();
    private int _runs;

    [Fact]
    public async Task AMissingValueIsCreatedOnce() {
        var client = _redis.Client();

        var created = await client.GetOrCreateValueAsync("key", Create, s_expiration);
        var found = await client.GetOrCreateValueAsync("key", Create, s_expiration);

        Assert.Equal(new Product("Kente", 40), created);
        Assert.Equal(created, found);
        Assert.Equal(1, _runs);
    }

    [Fact]
    public async Task ACreatedNullIsRemembered() {
        var client = _redis.Client();
        Task<Product?> Nothing(CancellationToken _) {
            _runs++;
            return Task.FromResult<Product?>(null);
        }

        Assert.Null(await client.GetOrCreateValueAsync("key", Nothing, s_expiration));
        Assert.Null(await client.GetOrCreateValueAsync("key", Nothing, s_expiration));

        Assert.Equal(1, _runs);
    }

    [Fact]
    public async Task CallersAtTheSameTimeShareOneRunAndGetTheirOwnObject() {
        var client = _redis.Client();
        var finish = NewSignal();
        async Task<Product> Slow(CancellationToken token) {
            await finish.Task;
            return await Create(token);
        }

        var callers = Enumerable.Range(0, 50).Select(_ => client.GetOrCreateValueAsync("key", Slow, s_expiration)).ToArray();
        finish.SetResult();
        var products = await Task.WhenAll(callers).WaitAsync(s_patience);

        Assert.Equal(1, _runs);
        Assert.All(products, product => Assert.Equal(new Product("Kente", 40), product));
        Assert.Equal(products.Length, products.Distinct(ReferenceEqualityComparer.Instance).Count());
    }

    [Fact]
    public async Task ManyThreadsNeverCreateTheValueTwice() {
        var client = _redis.Client();

        await Parallel.ForEachAsync(Enumerable.Range(0, 2_000), new ParallelOptions { MaxDegreeOfParallelism = 16 },
            async (i, _) => await client.GetOrCreateValueAsync($"key:{i % 20}", Create, s_expiration));

        Assert.Equal(20, _runs);
    }

    [Fact]
    public async Task DifferentKeysDoNotWaitForEachOther() {
        var client = _redis.Client();
        var finish = NewSignal();
        var slow = client.GetOrCreateValueAsync("slow", async token => {
            await finish.Task;
            return await Create(token);
        }, s_expiration);

        await client.GetOrCreateValueAsync("fast", Create, s_expiration).WaitAsync(s_patience);

        Assert.False(slow.IsCompleted);
        finish.SetResult();
        await slow.WaitAsync(s_patience);
    }

    [Fact]
    public async Task AFailingFactoryFailsEveryWaitingCallerAndStoresNothing() {
        var client = _redis.Client();
        var finish = NewSignal();
        var failure = new InvalidOperationException("The database is down.");
        async Task<Product> Fail(CancellationToken _) {
            Interlocked.Increment(ref _runs);
            await finish.Task;
            throw failure;
        }

        var callers = Enumerable.Range(0, 5).Select(_ => client.GetOrCreateValueAsync("key", Fail, s_expiration)).ToArray();
        finish.SetResult();

        foreach (var caller in callers)
            Assert.Same(failure, await Assert.ThrowsAsync<InvalidOperationException>(() => caller.WaitAsync(s_patience)));
        Assert.Equal(1, _runs);
        Assert.Empty(_redis.Values);
        Assert.Equal(new Product("Kente", 40), await client.GetOrCreateValueAsync("key", Create, s_expiration));
    }

    [Fact]
    public async Task AnotherCallerTakesOverWhenTheFirstIsCancelled() {
        var client = _redis.Client();
        using var cancellation = new CancellationTokenSource();
        var first = client.GetOrCreateValueAsync<Product>("key", async token => {
            await Task.Delay(Timeout.Infinite, token);
            throw new InvalidOperationException("Not reached.");
        }, s_expiration, cancellation.Token);
        var second = client.GetOrCreateValueAsync("key", Create, s_expiration);
        Assert.False(second.IsCompleted);

        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => first.WaitAsync(s_patience));
        Assert.Equal(new Product("Kente", 40), await second.WaitAsync(s_patience));
        Assert.Equal(1, _runs);
    }

    [Fact]
    public async Task ACancelledWaitingCallerLeavesTheOthersAlone() {
        var client = _redis.Client();
        var finish = NewSignal();
        using var cancellation = new CancellationTokenSource();
        var first = client.GetOrCreateValueAsync("key", async token => {
            await finish.Task;
            return await Create(token);
        }, s_expiration);
        var second = client.GetOrCreateValueAsync("key", Create, s_expiration, cancellation.Token);

        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => second.WaitAsync(s_patience));
        finish.SetResult();
        await first.WaitAsync(s_patience);
        Assert.Equal(1, _runs);
    }

    [Fact]
    public async Task ATimeoutInsideTheFactoryIsNotTheCancellationOfTheCaller() {
        var failure = new TaskCanceledException("The HTTP request timed out.");

        var error = await Assert.ThrowsAsync<TaskCanceledException>(() =>
            _redis.Client().GetOrCreateValueAsync<Product>("key", _ => throw failure, s_expiration));

        Assert.Same(failure, error);
    }

    [Fact]
    public async Task AValueThatCannotBeReadIsCreatedAgain() {
        _redis.Values["key"] = "{\"name\":";

        await _redis.Client().GetOrCreateValueAsync("key", Create, s_expiration);

        Assert.Equal(1, _runs);
        Assert.Equal("Kente", (await _redis.Client().GetValueIfExistsAsync<Product>("key")).Value.Name);
    }

    [Fact]
    public async Task TheFactoryDoesNotRunWhenTheCacheCannotBeRead() {
        _redis.ReadsAnswer(() => throw new RedisTimeoutException(CommandFlags.None, "slow", CommandStatus.Sent));

        await Assert.ThrowsAsync<AzureServiceException>(() => _redis.Client().GetOrCreateValueAsync("key", Create, s_expiration));

        Assert.Equal(0, _runs);
    }

    [Fact]
    public async Task AFailedWriteIsReported() {
        _redis.WritesAnswer(() => throw new RedisServerException(RedisErrorKind.OutOfMemory, CommandFlags.None, "OOM"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _redis.Client().GetOrCreateValueAsync("key", Create, s_expiration));

        Assert.Equal("OutOfMemory", error.ErrorCode);
    }

    private Task<Product> Create(CancellationToken _) {
        Interlocked.Increment(ref _runs);
        return Task.FromResult(new Product("Kente", 40));
    }

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
