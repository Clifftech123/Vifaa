using System.Net;
using Azure.Core.Pipeline;
using Azure.Messaging.ServiceBus.Administration;
using Vifaa.Tests;

namespace Vifaa.ServiceBus.Tests.Unit;

/// <summary>The management client against a fake Service Bus endpoint. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class ManagementTests {
    private const string ConnectionString = "Endpoint=sb://contoso.servicebus.windows.net/;SharedAccessKeyName=manage;SharedAccessKey=a2V5";

    private static (ServiceBusManagementClient Client, FakeHttpHandler Http) Create(Func<HttpRequestMessage, HttpResponseMessage> respond) {
        var http = new FakeHttpHandler(respond);
        var options = new ServiceBusAdministrationClientOptions { Transport = new HttpClientTransport(new HttpClient(http)) };
        options.Retry.MaxRetries = 0;
        return (ServiceBusManagementClient.FromClient(new ServiceBusAdministrationClient(ConnectionString, options)), http);
    }

    private const string QueueEntry = """
        <entry xmlns="http://www.w3.org/2005/Atom"><title type="text">orders</title>
        <content type="application/xml"><QueueDescription xmlns="http://schemas.microsoft.com/netservices/2010/10/servicebus/connect" xmlns:i="http://www.w3.org/2001/XMLSchema-instance">
        <LockDuration>PT1M</LockDuration><MaxSizeInMegabytes>1024</MaxSizeInMegabytes><RequiresDuplicateDetection>false</RequiresDuplicateDetection>
        <RequiresSession>true</RequiresSession><DefaultMessageTimeToLive>P14D</DefaultMessageTimeToLive><DeadLetteringOnMessageExpiration>false</DeadLetteringOnMessageExpiration>
        <DuplicateDetectionHistoryTimeWindow>PT10M</DuplicateDetectionHistoryTimeWindow><MaxDeliveryCount>10</MaxDeliveryCount><EnableBatchedOperations>true</EnableBatchedOperations>
        <Status>Active</Status><AutoDeleteOnIdle>P10675199DT2H48M5.4775807S</AutoDeleteOnIdle><EnablePartitioning>false</EnablePartitioning><EnableExpress>false</EnableExpress>
        </QueueDescription></content></entry>
        """;

    [Fact]
    public async Task ACreatedQueueIsReturnedWithItsSettings() {
        var (client, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.Created, QueueEntry, ("Content-Type", "application/atom+xml")));

        var queue = await client.CreateQueueAsync(new CreateQueueOptions("orders") { RequiresSession = true, MaxDeliveryCount = 10 });

        Assert.Equal(("orders", true), (queue.Name, queue.RequiresSession));
        Assert.Equal(HttpMethod.Put, http.Last.Method);
        Assert.Equal("/orders", http.Last.Uri.AbsolutePath);
        Assert.Contains("<RequiresSession>true</RequiresSession>", http.Last.Body);
        Assert.Null(http.Last.Header("If-Match"));
    }

    [Fact]
    public async Task CreatingAQueueThatExistsReturnsFalse() {
        var (client, _) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.Conflict, "<Error><Code>409</Code><Detail>exists</Detail></Error>"));

        Assert.False(await client.CreateQueueIfNotExistsAsync(new CreateQueueOptions("orders")));
    }

    [Fact]
    public async Task DeletingAMissingQueueReturnsFalse() {
        var (client, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.NotFound, "<Error><Code>404</Code><Detail>none</Detail></Error>"));

        Assert.False(await client.DeleteQueueAsync("orders"));
        Assert.Equal(HttpMethod.Delete, http.Last.Method);
    }

    [Fact]
    public async Task AMissingQueueIsReportedWithItsCode() {
        var (client, _) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.NotFound, "<Error><Code>404</Code><Detail>none</Detail></Error>"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => client.GetQueueAsync("orders"));

        Assert.Equal("MessagingEntityNotFound", error.ErrorCode);
    }

    [Fact]
    public async Task AnUpdatedQueueIsSentWithTheWildcardEtag() {
        var (client, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, QueueEntry, ("Content-Type", "application/atom+xml")));
        var queue = await client.GetQueueAsync("orders");
        queue.MaxDeliveryCount = 5;

        await client.UpdateQueueAsync(queue);

        Assert.Equal(HttpMethod.Put, http.Last.Method);
        Assert.Equal("*", http.Last.Header("If-Match"));
        Assert.Contains("<MaxDeliveryCount>5</MaxDeliveryCount>", http.Last.Body);
    }

    [Fact]
    public async Task ASubscriptionIsCreatedUnderItsTopic() {
        var (client, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.Conflict, "<Error><Code>409</Code><Detail>exists</Detail></Error>"));

        Assert.False(await client.CreateSubscriptionIfNotExistsAsync(new CreateSubscriptionOptions("events", "billing")));
        Assert.Equal("/events/Subscriptions/billing", http.Last.Uri.AbsolutePath);
    }

    [Fact]
    public async Task ARuleIsCreatedUnderItsSubscription() {
        var (client, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.Conflict, "<Error><Code>409</Code><Detail>exists</Detail></Error>"));

        Assert.False(await client.CreateRuleIfNotExistsAsync("events", "billing", new CreateRuleOptions("eu", new SqlRuleFilter("region = 'eu'"))));
        Assert.Equal("/events/Subscriptions/billing/Rules/eu", http.Last.Uri.AbsolutePath);
        Assert.Contains("region = 'eu'", http.Last.Body);
    }

    [Fact]
    public async Task BlankNamesAreRejectedBeforeAnyRequest() {
        var (client, http) = Create(_ => new HttpResponseMessage(HttpStatusCode.OK));

        await Assert.ThrowsAsync<ArgumentException>(() => client.GetQueueAsync(" "));
        await Assert.ThrowsAsync<ArgumentException>(() => client.DeleteRuleAsync("events", "", "eu"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.CreateTopicAsync(null!));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task RegistrationNeedsAWayToConnect() {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddServiceBusManagement());

        services.AddVifaa().AddServiceBusManagement(options => options.ConnectionString = ConnectionString);
        await using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IServiceBusManagementClient>());
    }
}
