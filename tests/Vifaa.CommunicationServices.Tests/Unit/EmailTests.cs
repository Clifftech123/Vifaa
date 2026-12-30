using System.Net;
using System.Text.Json;
using Azure.Communication.Email;
using Azure.Core;
using Azure.Identity;

namespace Vifaa.CommunicationServices.Tests.Unit;

[Trait("Category", "Unit")]
public class EmailTests {
    private readonly FakeCommunication _service = new();
    private readonly string _sender;
    private readonly string _recipient;
    private readonly string _text;

    public EmailTests() {
        var faker = FakeCommunication.Faker();
        _sender = faker.Internet.ExampleEmail("sender");
        _recipient = faker.Internet.ExampleEmail("recipient");
        _text = faker.Lorem.Sentence();
    }

    private CommunicationEmailMessage Message() => new(_sender, _recipient, "Your order") { PlainTextBody = _text };

    private static string Status(string status, string? error = null) =>
        $$"""{"id":"x","status":"{{status}}"{{(error == null ? "" : ",\"error\":" + error)}}}""";

    [Fact]
    public async Task TheWholeEmailIsSentUnderTheGivenOperationId() {
        _service.Answer(HttpStatusCode.Accepted, Status("Running"));
        var message = Message();
        message.OperationId = Guid.NewGuid();
        message.HtmlBody = "<p>Hi</p>";
        message.Cc.Add(new CommunicationEmailAddress("cc@example.com", "Copy"));
        message.Bcc.Add(new CommunicationEmailAddress("bcc@example.com"));
        message.ReplyTo.Add(new CommunicationEmailAddress("reply@example.com"));
        message.Attachments.Add(new CommunicationEmailAttachment("a.txt", "text/plain", BinaryData.FromString("abc")) { ContentId = "cid1" });
        message.Headers["x-priority"] = "1";
        message.DisableEngagementTracking = true;

        var status = await _service.Email().SendEmailAsync(message);

        Assert.Equal((message.OperationId.Value, CommunicationEmailState.Running, false), (status.OperationId, status.State, status.IsFinished));
        var request = Assert.Single(_service.Requests);
        Assert.Equal(message.OperationId.ToString(), request.OperationId);
        using var sent = JsonDocument.Parse(request.Body);
        Assert.Equal(_recipient, sent.RootElement.GetProperty("recipients").GetProperty("to")[0].GetProperty("address").GetString());
        foreach (var part in new[] { "cc@example.com", "bcc@example.com", "reply@example.com", "cid1", "x-priority", "userEngagementTrackingDisabled" })
            Assert.Contains(part, request.Body);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task ASendIsNeverRetried(HttpStatusCode code) {
        _service.Answer(code, """{"error":{"code":"Busy","message":"later"}}""");

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().SendEmailAsync(Message()));

        Assert.Single(_service.Requests);
        Assert.Equal(((int)code, "Busy"), (error.StatusCode, error.ErrorCode));
    }

    [Fact]
    public async Task ALostConnectionSendsOnceAndNamesTheOperation() {
        _service.Fail(new HttpRequestException("connection reset"));
        var message = Message();
        message.OperationId = Guid.NewGuid();

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().SendEmailAsync(message));

        Assert.Single(_service.Requests);
        Assert.Equal(0, error.StatusCode);
        Assert.Contains(message.OperationId.ToString()!, error.Message);
    }

    [Fact]
    public async Task ARejectionLeavesNoPersonalDataInTheException() {
        _service.Answer(HttpStatusCode.BadRequest, $$"""{"error":{"code":"InvalidRequest","message":"{{_recipient}} {{_text}}"} }""");

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().SendEmailAsync(Message()));

        Assert.DoesNotContain(_recipient, error.ToString());
        Assert.DoesNotContain(_text, error.ToString());
    }

    [Fact]
    public async Task AnAnswerThatIsNotJsonIsWrapped() {
        _service.Answer(HttpStatusCode.Accepted, $"<html>{_recipient}</html>");

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().SendEmailAsync(Message()));

        Assert.DoesNotContain(_recipient, error.ToString());
    }

    [Fact]
    public async Task ATimeoutIsAFailureAndCallerCancellationIsNot() {
        _service.Fail(new TaskCanceledException());
        await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().SendEmailAsync(Message()));

        using var source = new CancellationTokenSource();
        source.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _service.Email().SendEmailAsync(Message(), source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _service.Email().GetEmailStatusAsync(Guid.NewGuid(), source.Token));
    }

    [Fact]
    public async Task ASignInFailureIsWrapped() {
        var client = CommunicationEmailClient.FromClient(new EmailClient(new Uri("https://contoso.communication.azure.com"),
            new NoSignIn(), new EmailClientOptions { Transport = _service.Transport }));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => client.SendEmailAsync(Message()));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
        Assert.Empty(_service.Requests);
    }

    private sealed class NoSignIn : TokenCredential {
        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            throw new CredentialUnavailableException("no identity");

        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            throw new CredentialUnavailableException("no identity");
    }

    [Theory]
    [InlineData("NotStarted", CommunicationEmailState.NotStarted)]
    [InlineData("Running", CommunicationEmailState.Running)]
    [InlineData("Succeeded", CommunicationEmailState.OutForDelivery)]
    [InlineData("Failed", CommunicationEmailState.Failed)]
    [InlineData("Canceled", CommunicationEmailState.Canceled)]
    [InlineData("SomethingNew", CommunicationEmailState.Unknown)]
    public async Task EveryStateIsReported(string status, CommunicationEmailState state) {
        _service.Answer(HttpStatusCode.OK, Status(status));
        var id = Guid.NewGuid();

        var result = await _service.Email().GetEmailStatusAsync(id);

        Assert.Equal((id, state), (result.OperationId, result.State));
        Assert.EndsWith($"/emails/operations/{id}", Assert.Single(_service.Requests).Path);
    }

    [Fact]
    public async Task AFailedSendReportsItsCodeWithoutTheMessage() {
        _service.Answer(HttpStatusCode.OK, Status("Failed", $$"""{"code":"EmailDropped","message":"{{_recipient}}"}"""));

        var result = await _service.Email().GetEmailStatusAsync(Guid.NewGuid());

        Assert.Equal((CommunicationEmailState.Failed, "EmailDropped"), (result.State, result.ErrorCode));
    }

    [Fact]
    public async Task ReadingAStatusIsRetried() {
        _service.Answer(HttpStatusCode.ServiceUnavailable, "{}").Answer(HttpStatusCode.OK, Status("Running"));

        await _service.Email().GetEmailStatusAsync(Guid.NewGuid());

        Assert.Equal(2, _service.Requests.Count);
    }

    [Fact]
    public async Task WhenEveryRetryFailsTheErrorIsWrapped() {
        _service.Fail(new HttpRequestException("no such host"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().GetEmailStatusAsync(Guid.NewGuid()));

        Assert.Equal((0, 3), (error.StatusCode, _service.Requests.Count));
    }

    [Theory]
    [InlineData(int.MaxValue, 0)]
    [InlineData(1, 1000)]
    public async Task RetrySettingsOutsideTheSdkRangeDoNotCrash(int attempts, int maxDelayDays) {
        _service.Answer(HttpStatusCode.OK, Status("Running"));
        var retry = new VifaaRetryOptions { MaxRetryAttempts = attempts, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.FromDays(maxDelayDays) };

        Assert.Equal(CommunicationEmailState.Running, (await _service.Email(retry).GetEmailStatusAsync(Guid.NewGuid())).State);
    }

    [Fact]
    public async Task TurningRetriesOffAlsoCoversReads() {
        _service.Answer(HttpStatusCode.ServiceUnavailable, "{}");

        await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email(VifaaRetryOptions.None).GetEmailStatusAsync(Guid.NewGuid()));

        Assert.Single(_service.Requests);
    }

    [Fact]
    public async Task AnUnknownOperationThrows() {
        _service.Answer(HttpStatusCode.NotFound, """{"error":{"code":"NotFound","message":"no"}}""");

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Email().GetEmailStatusAsync(Guid.NewGuid()));

        Assert.Equal(404, error.StatusCode);
    }

    [Fact]
    public async Task WaitingEndsWhenTheOperationFinishes() {
        _service.Answer(HttpStatusCode.OK, Status("Running")).Answer(HttpStatusCode.OK, Status("Succeeded"));

        var result = await _service.Email().WaitForEmailAsync(Guid.NewGuid(), TimeSpan.FromMilliseconds(1));

        Assert.Equal((CommunicationEmailState.OutForDelivery, 2), (result.State, _service.Requests.Count));
    }

    [Fact]
    public async Task WaitingCanBeCancelled() {
        _service.Answer(HttpStatusCode.OK, Status("Running"));
        using var source = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.Email().WaitForEmailAsync(Guid.NewGuid(), cancellationToken: source.Token));
    }

    [Fact]
    public async Task BadArgumentsSendNothing() {
        var client = _service.Email();
        var noBody = new CommunicationEmailMessage(_sender, _recipient, "s");
        var noRecipient = new CommunicationEmailMessage { SenderAddress = _sender, Subject = "s", PlainTextBody = "x" };
        var noSender = Message();
        noSender.SenderAddress = " ";
        var emptyId = Message();
        emptyId.OperationId = Guid.Empty;
        var nullRecipient = Message();
        nullRecipient.To.Add(null!);

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendEmailAsync(null!));
        foreach (var message in new[] { noBody, noRecipient, noSender, emptyId, nullRecipient })
            await Assert.ThrowsAsync<ArgumentException>(() => client.SendEmailAsync(message));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEmailStatusAsync(Guid.Empty));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.WaitForEmailAsync(Guid.NewGuid(), TimeSpan.Zero));
        Assert.Throws<ArgumentException>(() => new CommunicationEmailAddress(""));
        Assert.Empty(_service.Requests);
    }
}
