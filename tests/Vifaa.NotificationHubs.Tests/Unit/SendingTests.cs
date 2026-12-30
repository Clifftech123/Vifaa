namespace Vifaa.NotificationHubs.Tests.Unit;

/// <summary>The real client and the real SDK against a stand-in transport.</summary>
[Trait("Category", "Unit")]
public class SendingTests {
    private static INotificationHubsPushClient Client(FakeHub hub) =>
        NotificationHubsPushClient.FromClient(hub.SdkClient(TestData.ConnectionString()));

    [Fact]
    public async Task TagsAreSentAsAnOrExpression() {
        var hub = new FakeHub();

        var result = await Client(hub).SendNotificationAsync(TestData.Android(), ["red", "$UserId:{ann@contoso.com}"]);

        var request = Assert.Single(hub.Requests);
        Assert.Equal("/hub/messages", request.Address.AbsolutePath);
        Assert.Equal("fcmv1", request.Headers["ServiceBusNotification-Format"]);
        Assert.Equal("red || $UserId:{ann@contoso.com}", request.Headers["ServiceBusNotification-Tags"]);
        Assert.Equal(TestData.Android().Payload, request.Body);
        Assert.Equal("abc-123", result.NotificationId);
        Assert.NotNull(result.TrackingId);
    }

    [Fact]
    public async Task WithoutALocationThereIsNoNotificationId() {
        var hub = new FakeHub(_ => new HttpResponseMessage(System.Net.HttpStatusCode.Created));

        Assert.Null((await Client(hub).SendNotificationAsync(TestData.Android(), ["red"])).NotificationId);
    }

    [Fact]
    public async Task AppleHeadersAreSent() {
        var hub = new FakeHub();
        var message = new NotificationHubsAppleMessage("""{"aps":{"alert":"hi"}}""") {
            PushType = NotificationHubsApplePushType.Alert,
            Priority = NotificationHubsApplePriority.Immediate,
            ExpiresOn = DateTimeOffset.FromUnixTimeSeconds(1_900_000_000),
            CollapseId = "match-42"
        };

        await Client(hub).SendNotificationToTagExpressionAsync(message, "red && !blue");

        var headers = Assert.Single(hub.Requests).Headers;
        Assert.Equal("apple", headers["ServiceBusNotification-Format"]);
        Assert.Equal(("alert", "10", "1900000000", "match-42"),
            (headers["apns-push-type"], headers["apns-priority"], headers["apns-expiration"], headers["apns-collapse-id"]));
        Assert.Equal("red && !blue", headers["ServiceBusNotification-Tags"]);
    }

    [Fact]
    public async Task ABackgroundNotificationGetsLowPriorityAndAPlainOneNoHeaders() {
        var hub = new FakeHub();
        var client = Client(hub);

        await client.SendNotificationAsync(new NotificationHubsAppleMessage("{}") { PushType = NotificationHubsApplePushType.Background }, ["red"]);
        await client.SendNotificationAsync(new NotificationHubsAppleMessage("{}"), ["red"]);

        Assert.Equal(("background", "5"), (hub.Requests[0].Headers["apns-push-type"], hub.Requests[0].Headers["apns-priority"]));
        Assert.DoesNotContain(hub.Requests[1].Headers.Keys, key => key.StartsWith("apns-", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task TemplateValuesAreSentAsJson() {
        var hub = new FakeHub();

        await Client(hub).SendNotificationAsync(new NotificationHubsTemplateMessage(new Dictionary<string, string> { ["message"] = "hi \"you\"" }), ["red"]);

        var request = Assert.Single(hub.Requests);
        Assert.Equal("template", request.Headers["ServiceBusNotification-Format"]);
        Assert.Equal("""{"message":"hi \"you\""}""", request.Body);
    }

    [Fact]
    public async Task ABusyServiceIsRetried() {
        var hub = new FakeHub(attempt => attempt == 1 ? new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable) : FakeHub.Created());
        var client = NotificationHubsPushClient.FromClient(hub.SdkClient(TestData.ConnectionString(), VifaaRetryOptions.Default));

        await client.SendNotificationAsync(TestData.Android(), ["red"]);

        Assert.Equal(2, hub.Requests.Count);
    }
}
