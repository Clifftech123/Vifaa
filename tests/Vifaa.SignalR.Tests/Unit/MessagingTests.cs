using Azure.Identity;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Azure.SignalR.Common;

namespace Vifaa.SignalR.Tests.Unit;

/// <summary>The real client against stand-ins for the SDK's classes.</summary>
[Trait("Category", "Unit")]
public class MessagingTests {
    private readonly Mock<ServiceManager> _sdk = new();
    private readonly Mock<ServiceHubContext> _hub = new();
    private readonly Mock<IHubClients> _clients = new();
    private readonly Mock<IClientProxy> _all = new();

    public MessagingTests() {
        _sdk.Setup(x => x.CreateHubContextAsync("chat", CancellationToken.None)).ReturnsAsync(_hub.Object);
        _hub.Setup(x => x.Clients).Returns(_clients.Object);
        _clients.Setup(x => x.All).Returns(_all.Object);
    }

    private SignalRMessagingClient Client() => SignalRMessagingClient.FromClient(_sdk.Object, "chat");

    private void SendFails(Exception error) =>
        _all.Setup(x => x.SendCoreAsync("changed", It.IsAny<object?[]>(), It.IsAny<CancellationToken>())).ThrowsAsync(error);

    [Fact]
    public async Task SignInFailuresAreWrapped() {
        SendFails(new AuthenticationFailedException("no identity"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendToAllAsync("changed", 1));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
        Assert.IsType<AuthenticationFailedException>(error.InnerException);
    }

    public static TheoryData<Exception> Failures => new() {
        new AzureSignalRException("failed"), new TaskCanceledException("timed out"), new IOException("cut off"),
        new HttpRequestException("no network"), new TimeoutException()
    };

    [Theory]
    [MemberData(nameof(Failures))]
    public async Task SdkAndNetworkFailuresAreWrapped(Exception failure) {
        SendFails(failure);

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendToAllAsync("changed", 1));

        Assert.Same(failure, error.InnerException);
    }

    [Fact]
    public async Task AnSdkErrorCausedByCancellingIsReportedAsCancellation() {
        using var source = new CancellationTokenSource();
        _all.Setup(x => x.SendCoreAsync("changed", It.IsAny<object?[]>(), source.Token))
            .Callback(source.Cancel).ThrowsAsync(new AzureSignalRException("cancelled", new OperationCanceledException()));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Client().SendToAllAsync("changed", 1, cancellationToken: source.Token));
    }

    [Fact]
    public async Task AnArrayIsSentAsOneValue() {
        var values = new object[] { "a", "b" };

        await Client().SendToAllAsync("changed", values);

        _all.Verify(x => x.SendCoreAsync("changed", It.Is<object?[]>(a => a.Length == 1 && a[0] == values), default));
    }

    [Fact]
    public async Task TheHubIsOpenedOnceAndAFailureIsNotKept() {
        _sdk.SetupSequence(x => x.CreateHubContextAsync("chat", CancellationToken.None))
            .ThrowsAsync(new AzureSignalRException("not yet")).ReturnsAsync(_hub.Object);
        var client = Client();

        await Assert.ThrowsAsync<AzureServiceException>(() => client.SendToAllAsync("changed", 1));
        await client.SendToAllAsync("changed", 1);
        await client.SendToAllAsync("changed", 1);

        _sdk.Verify(x => x.CreateHubContextAsync("chat", CancellationToken.None), Times.Exactly(2));
    }

    [Fact]
    public async Task DisposingClosesTheHubButNotTheApplicationsClient() {
        var client = Client();
        await client.SendToAllAsync("changed", 1);

        client.Dispose();
        await client.DisposeAsync();

        _hub.Verify(x => x.DisposeAsync(), Times.Once);
        _sdk.Verify(x => x.Dispose(), Times.Never);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.SendToAllAsync("changed", 1));
        _sdk.Verify(x => x.CreateHubContextAsync("chat", CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task NothingOpensAfterDisposingAnUnusedClient() {
        var client = Client();

        client.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.NegotiateAsync("ama"));
        _sdk.Verify(x => x.CreateHubContextAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ANegotiationAsksForTheUserAndLifetime() {
        NegotiationOptions? asked = null;
        _hub.Setup(x => x.NegotiateAsync(It.IsAny<NegotiationOptions>(), default))
            .Callback<NegotiationOptions, CancellationToken>((options, _) => asked = options)
            .Returns(new ValueTask<NegotiationResponse>(new NegotiationResponse { Url = "https://a", AccessToken = "t" }));

        var connection = await Client().NegotiateAsync("ama", TimeSpan.FromMinutes(5));

        Assert.Equal(("ama", TimeSpan.FromMinutes(5)), (asked!.UserId, asked.TokenLifetime));
        Assert.Equal(("https://a", "t"), (connection.Url, connection.GetAccessToken()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a/b")]
    [InlineData("..")]
    [InlineData("a?b")]
    public async Task NamesThatWouldChangeTheRequestAddressAreRefused(string name) {
        var client = Client();

        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToUserAsync(name, "changed", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToGroupAsync(name, "changed", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToUsersAsync(["ama", name], "changed", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToGroupsAsync(["sales", name], "changed", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.AddUserToGroupAsync(name, "ama"));
        await Assert.ThrowsAsync<ArgumentException>(() => client.RemoveUserFromGroupAsync("sales", name));
        await Assert.ThrowsAsync<ArgumentException>(() => client.RemoveUserFromAllGroupsAsync(name));
        await Assert.ThrowsAsync<ArgumentException>(() => client.IsUserInGroupAsync(name, "ama"));
        await Assert.ThrowsAsync<ArgumentException>(() => client.UserExistsAsync(name));
        await Assert.ThrowsAsync<ArgumentException>(() => client.NegotiateAsync(name));
        _sdk.Verify(x => x.CreateHubContextAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OtherBadArgumentsAreRefused() {
        var client = Client();

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendToUsersAsync(null!, "changed", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToAllAsync(" ", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToGroupAsync(new string('g', 1025), "changed", 1));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.AddUserToGroupAsync("sales", "ama", TimeSpan.FromMilliseconds(1)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.AddUserToGroupAsync("sales", "ama", TimeSpan.FromDays(366)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.NegotiateAsync("ama", TimeSpan.Zero));
    }

    [Theory]
    [InlineData(" Endpoint=http://example.com;AccessKey=")]
    [InlineData("Endpoint=https://a.service.signalr.net;ClientEndpoint=http://example.com;AccessKey=")]
    [InlineData("Endpoint=https://a.service.signalr.net;ServerEndpoint=http://example.com;AccessKey=")]
    public void PlainHttpIsRefusedHoweverItIsWritten(string start) {
        var options = new SignalRMessagingOptions {
            HubName = "chat",
            ConnectionString = start + new string('a', 44) + ";Version=1.0;"
        };

        Assert.Throws<ArgumentException>(options.Validate);
    }

    [Fact]
    public async Task ASignInFailureInsideAnSdkErrorIsStillASignInFailure() {
        SendFails(new AggregateException(new AzureSignalRException("refused", new AuthenticationFailedException("no identity"))));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendToAllAsync("changed", 1));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }
}
