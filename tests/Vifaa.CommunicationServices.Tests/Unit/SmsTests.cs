using System.Net;
using System.Text.Json;

namespace Vifaa.CommunicationServices.Tests.Unit;

[Trait("Category", "Unit")]
public class SmsTests {
    private readonly FakeCommunication _service = new();
    // Numbers in the 555-01XX range are reserved for examples.
    private readonly string _from = "+12025550100";
    private readonly string _to;
    private readonly string _text;

    public SmsTests() {
        var faker = FakeCommunication.Faker();
        _to = faker.Phone.PhoneNumber("+1202555 01##").Replace(" ", "");
        _text = faker.Lorem.Sentence();
    }

    private static string Result(string to, bool accepted) =>
        $$"""{"to":"{{to}}","messageId":"m1","httpStatusCode":{{(accepted ? 202 : 400)}},"successful":{{(accepted ? "true" : "false")}},"errorMessage":"bad {{to}}"}""";

    private void Answer(params string[] results) =>
        _service.Answer(HttpStatusCode.Accepted, $$"""{"value":[{{string.Join(",", results)}}]}""");

    [Fact]
    public async Task AMessageIsSentWithItsDeliveryReportSettings() {
        Answer(Result(_to, true));

        var result = await _service.Sms().SendSmsAsync(_from, _to, _text,
            new CommunicationSmsSendOptions { EnableDeliveryReport = true, Tag = "order" });

        Assert.Equal((_to, "m1", true, 202), (result.To, result.MessageId, result.Accepted, result.StatusCode));
        using var sent = JsonDocument.Parse(Assert.Single(_service.Requests).Body);
        var options = sent.RootElement.GetProperty("smsSendOptions");
        Assert.True(options.GetProperty("enableDeliveryReport").GetBoolean());
        Assert.Equal("order", options.GetProperty("tag").GetString());
    }

    [Fact]
    public async Task SeveralRecipientsAreReportedOneByOne() {
        Answer(Result(_to, true), Result("+12025550199", false));

        var results = await _service.Sms().SendSmsToRecipientsAsync(_from, [_to, "+12025550199"], _text);

        Assert.Equal([true, false], results.Select(result => result.Accepted));
    }

    [Fact]
    public async Task ARejectedSingleRecipientThrowsWithoutPersonalData() {
        Answer(Result(_to, false));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Sms().SendSmsAsync(_from, _to, _text));

        Assert.Equal(400, error.StatusCode);
        Assert.DoesNotContain(_to, error.ToString());
        Assert.DoesNotContain(_text, error.ToString());
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task ASendIsNeverRetried(HttpStatusCode code) {
        _service.Answer(code, $$"""{"error":{"code":"Busy","message":"{{_to}}"} }""");

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _service.Sms().SendSmsAsync(_from, _to, _text));
        await Assert.ThrowsAsync<AzureServiceException>(() => _service.Sms().SendSmsToRecipientsAsync(_from, [_to], _text));

        Assert.Equal(2, _service.Requests.Count);
        Assert.DoesNotContain(_to, error.ToString());
    }

    [Fact]
    public async Task NetworkFailuresAreWrappedAndCancellationIsNot() {
        _service.Fail(new HttpRequestException("reset"));
        await Assert.ThrowsAsync<AzureServiceException>(() => _service.Sms().SendSmsAsync(_from, _to, _text));
        Assert.Single(_service.Requests);

        using var source = new CancellationTokenSource();
        source.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.Sms().SendSmsAsync(_from, _to, _text, cancellationToken: source.Token));
    }

    [Theory]
    [InlineData("12025550123")]
    [InlineData("+0123456")]
    [InlineData("+1 202 555 0123")]
    [InlineData("+12025550123\n")]
    public async Task ANumberThatIsNotE164IsRejectedWithoutBeingRepeated(string number) {
        var error = await Assert.ThrowsAsync<ArgumentException>(() => _service.Sms().SendSmsAsync(_from, number, _text));

        Assert.DoesNotContain(number, error.Message);
        Assert.Empty(_service.Requests);
    }

    [Fact]
    public async Task MissingArgumentsSendNothing() {
        var client = _service.Sms();

        await Assert.ThrowsAsync<ArgumentException>(() => client.SendSmsAsync(" ", _to, _text));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendSmsAsync(_from, _to, ""));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendSmsAsync(_from, null!, _text));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendSmsToRecipientsAsync(_from, null!, _text));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendSmsToRecipientsAsync(_from, [], _text));
        Assert.Empty(_service.Requests);
    }
}
