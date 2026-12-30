using Azure.Core;
using Azure.Identity;
using Vifaa.ManagedRedis.Internal;

namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>Opening, sharing and closing the connection. The connection itself is a stand-in.</summary>
[Trait("Category", "Unit")]
public class ConnectionTests {
    private static readonly TimeSpan s_patience = TimeSpan.FromSeconds(30);

    private readonly FakeRedis _redis = new();
    private int _attempts;

    private ManagedRedisCacheClient Client(Func<Task<IConnectionMultiplexer>> connect) => new(new ManagedRedisConnection(() => {
        Interlocked.Increment(ref _attempts);
        return connect();
    }, multiplexer => multiplexer.GetDatabase()));

    [Fact]
    public async Task ManyFirstCallersShareOneConnection() {
        var opened = NewAttempt();
        await using var client = Client(() => opened.Task);

        var reads = Enumerable.Range(0, 20).Select(_ => client.GetTextIfExistsAsync("key")).ToArray();
        opened.SetResult(_redis.Multiplexer.Object);
        await Task.WhenAll(reads).WaitAsync(s_patience);
        await client.GetTextIfExistsAsync("key");

        Assert.Equal(1, _attempts);
        Assert.Equal(21, _redis.Reads);
    }

    [Fact]
    public async Task TheNextCallConnectsAgainAfterAFailedAttempt() {
        await using var client = Client(() => _attempts == 1
            ? throw new RedisConnectionException(ConnectionFailureType.UnableToConnect, CommandFlags.None, "down", null, CommandStatus.Unknown)
            : Task.FromResult(_redis.Multiplexer.Object));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => client.GetTextIfExistsAsync("key"));

        Assert.Equal("UnableToConnect", error.ErrorCode);
        Assert.Null(await client.GetTextIfExistsAsync("key"));
        Assert.Equal(2, _attempts);
    }

    [Fact]
    public async Task TheConnectionDoesNotKeepTheContextOfTheFirstCaller() {
        var request = new AsyncLocal<string?> { Value = "first request" };
        string? seen = "not connected";
        await using var client = Client(() => {
            seen = request.Value;
            return Task.FromResult(_redis.Multiplexer.Object);
        });

        await client.GetTextIfExistsAsync("key");

        Assert.Null(seen);
        Assert.Equal("first request", request.Value);
    }

    [Fact]
    public async Task CancellingOneCallerDoesNotStopTheAttempt() {
        var opened = NewAttempt();
        await using var client = Client(() => opened.Task);
        using var cancellation = new CancellationTokenSource();
        var cancelled = client.SetTextAsync("cancelled", "a", TimeSpan.FromMinutes(1), cancellation.Token);
        var patient = client.SetTextAsync("patient", "a", TimeSpan.FromMinutes(1));

        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled.WaitAsync(s_patience));
        opened.SetResult(_redis.Multiplexer.Object);
        await patient.WaitAsync(s_patience);

        Assert.Equal(1, _attempts);
        Assert.Equal(["patient"], _redis.Values.Keys);
    }

    [Fact]
    public async Task AFailedSignInIsReportedAndTriedAgain() {
        var failure = new CredentialUnavailableException("no identity");
        var credential = new Mock<TokenCredential>();
        credential.Setup(x => x.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>())).ThrowsAsync(failure);
        await using var client = Client(ConnectorWith(credential.Object).ConnectAsync);

        for (var i = 0; i < 2; i++) {
            var error = await Assert.ThrowsAsync<AzureServiceException>(() => client.GetTextIfExistsAsync("key"));
            Assert.Equal("AuthenticationFailed", error.ErrorCode);
            Assert.Same(failure, error.InnerException);
        }

        // Once for each call: a failure is not repeated in the background.
        credential.Verify(x => x.GetTokenAsync(
            It.Is<TokenRequestContext>(context => context.Scopes.Single() == "https://redis.azure.com/.default"),
            It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task AnyErrorOfTheCredentialIsAFailedSignIn() {
        var credential = new Mock<TokenCredential>();
        credential.Setup(x => x.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException("The sign-in took too long."));
        await using var client = Client(ConnectorWith(credential.Object).ConnectAsync);

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => client.GetTextIfExistsAsync("key"));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }

    [Fact]
    public async Task DisposingClosesAConnectionThatVifaaOpened() {
        var client = Client(() => Task.FromResult(_redis.Multiplexer.Object));
        await client.GetTextIfExistsAsync("key");

        await client.DisposeAsync();
        await client.DisposeAsync();

        _redis.Multiplexer.Verify(x => x.DisposeAsync(), Times.Once);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.GetTextIfExistsAsync("key"));
    }

    [Fact]
    public async Task DisposingWhileConnectingClosesTheConnectionOnceItIsOpen() {
        var opened = NewAttempt();
        var closed = new TaskCompletionSource();
        _redis.Multiplexer.Setup(x => x.Dispose()).Callback(closed.SetResult);
        var client = Client(() => opened.Task);
        var read = client.GetTextIfExistsAsync("key");

        client.Dispose();
        opened.SetResult(_redis.Multiplexer.Object);

        await closed.Task.WaitAsync(s_patience);
        await read.WaitAsync(s_patience);
    }

    [Fact]
    public async Task DisposingWithoutAnyCallDoesNotConnect() {
        await Client(() => Task.FromResult(_redis.Multiplexer.Object)).DisposeAsync();

        Assert.Equal(0, _attempts);
    }

    [Fact]
    public async Task AConnectionOfTheApplicationStaysOpen() {
        var client = _redis.Client();
        await client.GetTextIfExistsAsync("key");

        client.Dispose();
        await client.DisposeAsync();

        _redis.Multiplexer.Verify(x => x.Dispose(), Times.Never);
        _redis.Multiplexer.Verify(x => x.DisposeAsync(), Times.Never);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.GetTextIfExistsAsync("key"));
    }

    private static ManagedRedisConnector ConnectorWith(TokenCredential credential) => new(
        ManagedRedisConfigurationFactory.Create(
            new ManagedRedisCacheOptions { Endpoint = "contoso.eastus.redis.azure.net" }, VifaaRetryOptions.None), credential);

    private static TaskCompletionSource<IConnectionMultiplexer> NewAttempt() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
