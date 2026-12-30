using System.Net;
using Azure.Core;
using Azure.Identity;

namespace Vifaa.WebPubSub.Tests.Unit;

[Trait("Category", "Unit")]
public class FailureTests {
    private readonly FakeWebPubSub _service = new();

    private static Func<Task>[] EveryRequest(IWebPubSubMessagingClient client, CancellationToken token = default) {
        var message = WebPubSubOutgoingMessage.FromText("hi");
        return [
            () => client.AddUserToGroupAsync("room", "ann", token),
            () => client.RemoveUserFromGroupAsync("room", "ann", token),
            () => client.RemoveUserFromAllGroupsAsync("ann", token),
            () => client.AddConnectionToGroupAsync("room", "c1", token),
            () => client.RemoveConnectionFromGroupAsync("room", "c1", token),
            () => client.RemoveConnectionFromAllGroupsAsync("c1", token),
            () => client.SendToAllAsync(message, cancellationToken: token),
            () => client.SendToGroupAsync("room", message, cancellationToken: token),
            async () => { await foreach (var _ in client.GetGroupConnectionsAsync("room", token)) { } },
        ];
    }

    private static async Task AllFailAsync(IEnumerable<Func<Task>> calls, int? status, string? errorCode) {
        foreach (var call in calls) {
            var error = await Assert.ThrowsAsync<AzureServiceException>(call);
            Assert.Equal((status, errorCode), (error.StatusCode, error.ErrorCode));
            Assert.DoesNotContain(FakeWebPubSub.Key, error.ToString());
        }
    }

    [Fact]
    public async Task ARefusedRequestCarriesTheStatusAndErrorCode() {
        _service.Returns(HttpStatusCode.NotFound, """{"code":"ConnectionNotExist"}""", "ConnectionNotExist");

        await AllFailAsync(EveryRequest(_service.Client()), 404, "ConnectionNotExist");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task AnUnreachableServiceIsReportedWithStatusZero(int retries) {
        _service.Respond = (_, _) => throw new HttpRequestException("no such host");

        await AllFailAsync(EveryRequest(_service.Client(retries)), 0, null);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ATimeoutNobodyAskedForIsAServiceFailure(int retries) {
        _service.Respond = (_, _) => throw new TaskCanceledException();

        foreach (var call in EveryRequest(_service.Client(retries)))
            await Assert.ThrowsAsync<AzureServiceException>(call);
    }

    [Fact]
    public async Task AFailureAfterRetriesKeepsTheLastStatus() {
        _service.Returns(HttpStatusCode.ServiceUnavailable);

        await AllFailAsync(EveryRequest(_service.Client(2)), 503, null);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ASignInFailureIsAServiceFailure(int retries) {
        var credential = new Mock<TokenCredential>();
        credential.Setup(x => x.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .Throws(new AuthenticationFailedException("sign-in failed"));
        var client = _service.Client(retries, credential.Object);

        await AllFailAsync(EveryRequest(client), null, "AuthenticationFailed");
        await AllFailAsync([() => client.GetClientAccessUriAsync()], null, "AuthenticationFailed");
    }

    [Fact]
    public async Task AListingThatIsNotJsonIsAServiceFailure() {
        _service.Returns(HttpStatusCode.OK, "<html></html>");

        await Assert.ThrowsAsync<AzureServiceException>(async () => {
            await foreach (var _ in _service.Client().GetGroupConnectionsAsync("room")) { }
        });
    }

    [Fact]
    public async Task ACancelledTokenSendsNothing() {
        foreach (var call in EveryRequest(_service.Client(), new CancellationToken(true)))
            await Assert.ThrowsAnyAsync<OperationCanceledException>(call);

        Assert.Empty(_service.Requests);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task CancellingARequestInFlightStaysACancellation(int retries) {
        for (var index = 0; index < 9; index++) {
            using var source = new CancellationTokenSource();
            _service.Respond = async (_, token) => {
                source.Cancel();
                // Ends only if the caller's token reaches the request.
                await Task.Delay(TimeSpan.FromSeconds(10), token);
                return new HttpResponseMessage(HttpStatusCode.InternalServerError);
            };

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                EveryRequest(_service.Client(retries), source.Token)[index]);
        }
    }
}
