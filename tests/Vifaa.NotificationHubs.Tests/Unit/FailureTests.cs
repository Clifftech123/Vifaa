using System.Net;
using System.Net.Sockets;

namespace Vifaa.NotificationHubs.Tests.Unit;

[Trait("Category", "Unit")]
public class FailureTests {
    private static Task<NotificationHubsPushResult> Send(FakeHub hub, string text = "hello", CancellationToken cancellationToken = default) =>
        NotificationHubsPushClient.FromClient(hub.SdkClient(TestData.ConnectionString()))
            .SendNotificationAsync(TestData.Android(text), ["red"], cancellationToken);

    [Theory]
    [InlineData(401, "Unauthorized")]
    [InlineData(403, "Unauthorized")]
    [InlineData(404, "MessagingEntityNotFound")]
    [InlineData(429, "QuotaExceeded")]
    [InlineData(500, "ServerBusy")]
    public async Task AServiceFailureKeepsStatusButNotTheSdkError(int status, string code) {
        var hub = new FakeHub(_ => new HttpResponseMessage((HttpStatusCode)status));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Send(hub));

        Assert.Equal((status, code), (error.StatusCode, error.ErrorCode));
        Assert.Null(error.InnerException);
    }

    [Theory]
    [InlineData(400)]
    [InlineData(413)]
    public async Task ARejectionThatQuotesTheRequestDoesNotReachTheException(int status) {
        var secret = TestData.Faker().Random.AlphaNumeric(20);
        var hub = new FakeHub(_ => new HttpResponseMessage((HttpStatusCode)status) {
            Content = new StringContent($"<Error><Code>{status}</Code><Detail>{secret}</Detail></Error>")
        });

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Send(hub, secret));

        Assert.Equal(status, error.StatusCode);
        Assert.DoesNotContain(secret, error.ToString());
    }

    [Theory]
    [InlineData(SocketError.HostNotFound)]
    [InlineData(SocketError.ConnectionReset)]
    public async Task ANetworkFailureIsWrapped(SocketError socketError) {
        var hub = new FakeHub(_ => throw new HttpRequestException("unreachable", new SocketException((int)socketError)));

        Assert.Equal(0, (await Assert.ThrowsAsync<AzureServiceException>(() => Send(hub))).StatusCode);
    }

    [Fact]
    public async Task ATransportErrorWithoutASocketIsWrapped() {
        var hub = new FakeHub(_ => throw new HttpRequestException("tls"));

        await Assert.ThrowsAsync<AzureServiceException>(() => Send(hub));
    }

    [Fact]
    public async Task ATimeoutIsAFailureNotACancellation() {
        var hub = new FakeHub(_ => throw new TaskCanceledException("timeout", new TimeoutException()));

        Assert.Equal(0, (await Assert.ThrowsAsync<AzureServiceException>(() => Send(hub))).StatusCode);
    }

    [Fact]
    public async Task CancellingStaysACancellation() {
        using var source = new CancellationTokenSource();
        var hub = new FakeHub(_ => {
            source.Cancel();
            throw new TaskCanceledException();
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Send(hub, cancellationToken: source.Token));
    }

    [Fact]
    public async Task ACancelledTokenSendsNothing() {
        var hub = new FakeHub();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Send(hub, cancellationToken: new CancellationToken(true)));

        Assert.Empty(hub.Requests);
    }
}
