using System.Security.Authentication;

namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>How failures of Redis, and cancellation, reach the caller.</summary>
[Trait("Category", "Unit")]
public class FailureTests {
    private readonly FakeRedis _redis = new();

    private async Task<AzureServiceException> ReadFailsWith(Exception failure) {
        _redis.ReadsAnswer(() => Task.FromException<RedisValue>(failure));
        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _redis.Client().GetTextIfExistsAsync("customer:ama"));
        Assert.Same(failure, error.InnerException);
        Assert.Null(error.StatusCode);
        Assert.DoesNotContain("customer:ama", error.ToString());
        return error;
    }

    public static TheoryData<Exception, string?> Failures => new() {
        { new RedisTimeoutException(CommandFlags.None, "slow", CommandStatus.Sent), "Timeout" },
        { Refused(ConnectionFailureType.UnableToConnect, null), "UnableToConnect" },
        { new RedisServerException(RedisErrorKind.WrongType, CommandFlags.None, "WRONGTYPE"), "WrongType" },
        { new RedisServerException(RedisErrorKind.NoPermission, CommandFlags.None, "NOPERM"), "NoPermission" },
        { new RedisServerException(RedisErrorKind.UnknownError, CommandFlags.None, "ERR"), null },
        { new RedisCommandException("not available"), null },
        { new TaskCanceledException("dropped with its connection"), null }
    };

    [Theory]
    [MemberData(nameof(Failures), DisableDiscoveryEnumeration = true)]
    public async Task AFailureKeepsItsCodeAndCause(Exception failure, string? errorCode) =>
        Assert.Equal(errorCode, (await ReadFailsWith(failure)).ErrorCode);

    // The shapes StackExchange.Redis 3.6.0 produces: a refused first connect, and a connection refused later.
    public static TheoryData<Exception> RefusedSignIns => [
        new RedisServerException(RedisErrorKind.NoAuth, CommandFlags.None, "NOAUTH"),
        Refused(ConnectionFailureType.AuthenticationFailure, new RedisServerException(RedisErrorKind.WrongPass, CommandFlags.None, "WRONGPASS")),
        Refused(ConnectionFailureType.AuthenticationFailure,
            Refused(ConnectionFailureType.AuthenticationFailure, new Exception("NOAUTH Authentication required."))),
        Refused(ConnectionFailureType.UnableToResolvePhysicalConnection,
            new AggregateException(new RedisServerException(RedisErrorKind.WrongPass, CommandFlags.None, "WRONGPASS")))
    ];

    [Theory]
    [MemberData(nameof(RefusedSignIns), DisableDiscoveryEnumeration = true)]
    public async Task ARefusedKeyOrTokenIsAFailedSignIn(Exception failure) =>
        Assert.Equal("AuthenticationFailed", (await ReadFailsWith(failure)).ErrorCode);

    [Fact]
    public async Task ATlsErrorDoesNotLookLikeAFailedSignIn() {
        var certificate = Refused(ConnectionFailureType.AuthenticationFailure, new AuthenticationException("The certificate is not valid."));
        var stream = Refused(ConnectionFailureType.AuthenticationFailure, new IOException("Unexpected end of stream."));

        Assert.Equal("TlsFailure", (await ReadFailsWith(certificate)).ErrorCode);
        Assert.Equal("TlsFailure", (await ReadFailsWith(stream)).ErrorCode);
    }

    [Fact]
    public async Task EveryOperationReportsFailures() {
        var failure = new RedisTimeoutException(CommandFlags.None, "slow", CommandStatus.Sent);
        _redis.WritesAnswer(() => Task.FromException<bool>(failure));
        _redis.Database.Setup(x => x.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>())).ThrowsAsync(failure);
        _redis.Database.Setup(x => x.KeyExistsAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>())).ThrowsAsync(failure);
        var client = _redis.Client();

        await Assert.ThrowsAsync<AzureServiceException>(() => client.SetValueAsync("key", 1, TimeSpan.FromMinutes(1)));
        await Assert.ThrowsAsync<AzureServiceException>(() => client.DeleteValueAsync("key"));
        await Assert.ThrowsAsync<AzureServiceException>(() => client.ValueExistsAsync("key"));
    }

    [Fact]
    public async Task ACancelledCallSendsNothing() {
        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _redis.Client().SetValueAsync("key", 1, TimeSpan.FromMinutes(1), new CancellationToken(true)));

        Assert.IsNotType<AzureServiceException>(error);
        _redis.Database.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancellingStopsWaitingForACommandThatWasSent() {
        var reply = new TaskCompletionSource<RedisValue>();
        _redis.ReadsAnswer(() => reply.Task);
        using var cancellation = new CancellationTokenSource();
        var read = _redis.Client().GetTextIfExistsAsync("key", cancellation.Token);
        Assert.False(read.IsCompleted);

        await cancellation.CancelAsync();

        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => read.WaitAsync(TimeSpan.FromSeconds(30)));
        Assert.Equal(cancellation.Token, error.CancellationToken);
    }

    private static RedisConnectionException Refused(ConnectionFailureType type, Exception? cause) =>
        new(type, CommandFlags.None, "No connection.", cause, CommandStatus.Unknown);
}
