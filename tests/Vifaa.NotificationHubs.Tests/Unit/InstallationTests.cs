using System.Net;
using System.Text.Json;
using Microsoft.Azure.NotificationHubs;
using Vifaa.Tests;

namespace Vifaa.NotificationHubs.Tests.Unit;

/// <summary>Installations, registrations and the new ways to send: the real client and SDK against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class InstallationTests {
    private static (NotificationHubClient Sdk, FakeHttpHandler Http) Hub(Func<HttpRequestMessage, HttpResponseMessage> respond) {
        var http = new FakeHttpHandler(respond);
        var settings = new NotificationHubSettings { MessageHandler = http };
        settings.RetryOptions.MaxRetries = 0;
        return (new NotificationHubClient(TestData.ConnectionString(), "hub", settings), http);
    }

    private static HttpResponseMessage Created(string location) =>
        FakeHttpHandler.Answer(HttpStatusCode.Created, null, ("Location", location), ("TrackingId", "t-1"));

    [Fact]
    public async Task AnInstallationIsSentAsTheServiceDocumentsIt() {
        var (sdk, http) = Hub(_ => FakeHttpHandler.Answer(HttpStatusCode.OK));
        var installation = new NotificationHubsInstallation {
            InstallationId = "device-1", Platform = NotificationHubsPlatform.FcmV1, PushChannel = "token-1", UserId = "ama",
            Tags = ["sports", "news"],
            Templates = { ["greeting"] = new NotificationHubsInstallationTemplate { Body = """{"message":{"data":{"text":"$(text)"}}}""" } }
        };

        await NotificationHubsInstallationClient.FromClient(sdk).SetInstallationAsync(installation);

        Assert.Equal(("PUT", "/hub/installations/device-1"), (http.Last.Method.Method, http.Last.Uri.AbsolutePath));
        var body = JsonDocument.Parse(http.Last.Body!).RootElement;
        Assert.Equal(("token-1", "ama"), (body.GetProperty("pushChannel").GetString(), body.GetProperty("userId").GetString()));
        Assert.Equal("fcmv1", body.GetProperty("platform").GetString()!.ToLowerInvariant());
        Assert.Equal(["sports", "news"], body.GetProperty("tags").EnumerateArray().Select(tag => tag.GetString()));
        Assert.Contains("$(text)", body.GetProperty("templates").GetProperty("greeting").GetProperty("body").GetString());
    }

    [Fact]
    public async Task AnInstallationIsRead() {
        var (sdk, _) = Hub(_ => FakeHttpHandler.Answer(HttpStatusCode.OK,
            """{"installationId":"device-1","platform":"apns","pushChannel":"abc","tags":["vip"],"pushChannelExpired":false}""",
            ("Content-Type", "application/json")));

        var installation = await NotificationHubsInstallationClient.FromClient(sdk).GetInstallationAsync("device-1");

        Assert.Equal(("device-1", NotificationHubsPlatform.Apns, "abc"), (installation.InstallationId, installation.Platform, installation.PushChannel));
        Assert.Equal(["vip"], installation.Tags);
    }

    [Fact]
    public async Task TagsAndTemplatesChangeWithPatches() {
        var (sdk, http) = Hub(_ => FakeHttpHandler.Answer(HttpStatusCode.OK));
        var client = NotificationHubsInstallationClient.FromClient(sdk);

        await client.AddInstallationTagsAsync("device-1", ["a", "b", "a"]);
        await client.RemoveInstallationTagAsync("device-1", "a");
        await client.SetInstallationTemplateAsync("device-1", "greeting", new NotificationHubsInstallationTemplate { Body = "{}" });

        Assert.All(http.Requests, request => Assert.Equal(("PATCH", "/hub/installations/device-1"), (request.Method.Method, request.Uri.AbsolutePath)));
        var add = JsonDocument.Parse(http.Requests[0].Body!).RootElement;
        Assert.Equal(["a", "b"], add.EnumerateArray().Select(operation => operation.GetProperty("value").GetString()));
        Assert.Equal("/tags/a", JsonDocument.Parse(http.Requests[1].Body!).RootElement[0].GetProperty("path").GetString());
        var template = JsonDocument.Parse(http.Requests[2].Body!).RootElement[0];
        Assert.Equal("/templates/greeting", template.GetProperty("path").GetString());
        Assert.Equal("{}", JsonDocument.Parse(template.GetProperty("value").GetString()!).RootElement.GetProperty("body").GetString());
    }

    [Theory]
    [InlineData("a/b")]
    [InlineData("has space")]
    [InlineData("")]
    public async Task InstallationIdsThatWouldChangeTheAddressAreRejected(string installationId) {
        var (sdk, http) = Hub(_ => FakeHttpHandler.Answer(HttpStatusCode.OK));

        await Assert.ThrowsAsync<ArgumentException>(() => NotificationHubsInstallationClient.FromClient(sdk).DeleteInstallationAsync(installationId));

        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task BadTagsAndTemplateNamesAreRejected() {
        var (sdk, http) = Hub(_ => FakeHttpHandler.Answer(HttpStatusCode.OK));
        var client = NotificationHubsInstallationClient.FromClient(sdk);

        await Assert.ThrowsAsync<ArgumentException>(() => client.AddInstallationTagsAsync("d", ["no spaces"]));
        await Assert.ThrowsAsync<ArgumentException>(() => client.AddInstallationTagsAsync("d", Enumerable.Range(0, 61).Select(index => $"t{index}")));
        await Assert.ThrowsAsync<ArgumentException>(() => client.RemoveInstallationTemplateAsync("d", "a/b"));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task DeletingAMissingRegistrationIsNotAFailure() {
        var (sdk, http) = Hub(_ => FakeHttpHandler.Answer(HttpStatusCode.NotFound));

        await NotificationHubsInstallationClient.FromClient(sdk).DeleteRegistrationAsync("reg-1");

        Assert.Equal(("DELETE", "/hub/registrations/reg-1"), (http.Last.Method.Method, http.Last.Uri.AbsolutePath));
    }

    [Fact]
    public async Task RegistrationsArePagedUntilTheLastPage() {
        var hub = new Mock<INotificationHubClient>();
        ICollectionQueryResult<RegistrationDescription> Page(string? next, params string[] ids) {
            var page = new Mock<ICollectionQueryResult<RegistrationDescription>>();
            page.Setup(x => x.ContinuationToken).Returns(next!);
            page.Setup(x => x.GetEnumerator()).Returns(() =>
                ids.Select(id => (RegistrationDescription)new FcmV1RegistrationDescription("token") { RegistrationId = id }).GetEnumerator());
            return page.Object;
        }
        hub.Setup(x => x.GetRegistrationsByTagAsync("vip", null, 100, It.IsAny<CancellationToken>())).ReturnsAsync(Page("next", "r1", "r2"));
        hub.Setup(x => x.GetRegistrationsByTagAsync("vip", "next", 100, It.IsAny<CancellationToken>())).ReturnsAsync(Page(null, "r3"));

        var ids = new List<string>();
        await foreach (var registration in NotificationHubsInstallationClient.FromClient(hub.Object).GetRegistrationsByTagAsync("vip"))
            ids.Add(registration.RegistrationId);

        Assert.Equal(["r1", "r2", "r3"], ids);
    }

    [Fact]
    public async Task ABroadcastHasNoTags() {
        var (sdk, http) = Hub(_ => Created("https://contoso.servicebus.windows.net/hub/messages/n-1?api-version=2020-06"));

        var result = await NotificationHubsPushClient.FromClient(sdk).SendNotificationToAllAsync(TestData.Android());

        Assert.Equal("/hub/messages", http.Last.Uri.AbsolutePath);
        Assert.Null(http.Last.Header("ServiceBusNotification-Tags"));
        Assert.Equal("n-1", result.NotificationId);
    }

    [Fact]
    public async Task ADirectSendNamesTheDevice() {
        var (sdk, http) = Hub(_ => Created("https://contoso.servicebus.windows.net/hub/messages/n-2?api-version=2020-06"));

        await NotificationHubsPushClient.FromClient(sdk).SendDirectNotificationAsync(TestData.Android(), ["token-1"]);

        Assert.Equal("token-1", http.Last.Header("ServiceBusNotification-DeviceHandle"));
        Assert.Contains("direct", http.Last.Uri.Query);
    }

    [Fact]
    public async Task AScheduledNotificationCarriesItsTimeAndId() {
        var (sdk, http) = Hub(_ => Created("https://contoso.servicebus.windows.net/hub/schedulednotifications/s-1?api-version=2020-06"));
        var when = DateTimeOffset.UtcNow.AddHours(1);

        var scheduled = await NotificationHubsPushClient.FromClient(sdk).ScheduleNotificationAsync(TestData.Android(), when, "sports");

        Assert.Equal("/hub/schedulednotifications", http.Last.Uri.AbsolutePath);
        Assert.Equal("sports", http.Last.Header("ServiceBusNotification-Tags"));
        Assert.NotNull(http.Last.Header("ServiceBusNotification-ScheduleTime"));
        Assert.Equal("s-1", scheduled.ScheduledNotificationId);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            NotificationHubsPushClient.FromClient(sdk).ScheduleNotificationAsync(TestData.Android(), DateTimeOffset.UtcNow.AddMinutes(-1)));
    }

    [Fact]
    public async Task WindowsAndBaiduMessagesUseTheirPlatforms() {
        var (sdk, http) = Hub(_ => Created("https://contoso.servicebus.windows.net/hub/messages/n-3?api-version=2020-06"));
        var client = NotificationHubsPushClient.FromClient(sdk);

        await client.SendNotificationToAllAsync(new NotificationHubsWindowsMessage("hello", isRaw: true));
        await client.SendNotificationToAllAsync(new NotificationHubsBaiduMessage("""{"title":"hi"}"""));

        Assert.Equal(["windows", "baidu"], http.Requests.Select(request => request.Header("ServiceBusNotification-Format")));
        Assert.Equal("wns/raw", http.Requests[0].Header("X-WNS-Type"));
    }
}
