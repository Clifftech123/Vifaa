using System.Net;
using Azure;
using Azure.Core;
using Azure.Identity;

namespace Vifaa.EventGrid.Tests.Unit;

[Trait("Category", "Unit")]
public class FailureTests {
    private readonly FakeEventGrid _service = new();

    private static Func<Task>[] EveryRequest(IEventGridPublishingClient client, CancellationToken token = default) {
        var outgoing = EventGridOutgoingEvent.FromText("/orders", "Contoso.OrderPlaced", "hi");
        return [
            () => client.SendEventAsync(outgoing, token),
            () => client.SendEventsAsync([outgoing, outgoing], token),
        ];
    }

    private static async Task<AzureServiceException> AllFailAsync(IEnumerable<Func<Task>> calls, int? status, string? errorCode) {
        AzureServiceException? last = null;
        foreach (var call in calls) {
            last = await Assert.ThrowsAsync<AzureServiceException>(call);
            Assert.Equal((status, errorCode), (last.StatusCode, last.ErrorCode));
            Assert.NotNull(last.InnerException);
            Assert.DoesNotContain(FakeEventGrid.Key, last.ToString());
        }
        return last!;
    }

    [Fact]
    public async Task ARefusedRequestCarriesTheStatusAndErrorCode() {
        _service.Returns(HttpStatusCode.Unauthorized, "Unauthorized");

        var error = await AllFailAsync(EveryRequest(_service.Client()), 401, "Unauthorized");

        Assert.IsType<RequestFailedException>(error.InnerException);
    }

    [Fact]
    public async Task ABatchThatIsTooLargeSaysSoAndIsNotRetried() {
        _service.Returns(HttpStatusCode.RequestEntityTooLarge, "RequestEntityTooLarge");

        var error = await AllFailAsync(EveryRequest(_service.Client(retries: 2)), 413, "RequestEntityTooLarge");

        Assert.Contains("1 MB", error.Message);
        Assert.Equal(2, _service.Requests.Count);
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

        await AllFailAsync(EveryRequest(_service.Client(retries)), 0, null);
    }

    [Fact]
    public async Task AFailureAfterRetriesKeepsTheLastStatus() {
        _service.Returns(HttpStatusCode.ServiceUnavailable);

        await AllFailAsync(EveryRequest(_service.Client(2)), 503, null);
        Assert.Equal(6, _service.Requests.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ASignInFailureIsAServiceFailure(int retries) {
        var credential = new Mock<TokenCredential>();
        credential.Setup(x => x.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .Throws(new AuthenticationFailedException("sign-in failed"));

        await AllFailAsync(EveryRequest(_service.Client(retries, credential.Object)), null, "AuthenticationFailed");
        Assert.Empty(_service.Requests);
    }

    [Fact]
    public async Task ACancelledTokenSendsNothing() {
        var client = _service.Client();
        var cancelled = new CancellationToken(true);

        foreach (var call in EveryRequest(client, cancelled))
            await Assert.ThrowsAnyAsync<OperationCanceledException>(call);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.SendEventsAsync([], cancelled));

        Assert.Empty(_service.Requests);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task CancellingARequestInFlightStaysACancellation(int retries) {
        for (var index = 0; index < 2; index++) {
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
