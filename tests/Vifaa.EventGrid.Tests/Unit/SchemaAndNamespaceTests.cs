using System.Net;
using System.Text.Json;
using Azure;
using Azure.Core.Pipeline;
using Azure.Messaging.EventGrid;
using Azure.Messaging.EventGrid.Namespaces;
using Vifaa.EventGrid.Models;
using Vifaa.Tests;

namespace Vifaa.EventGrid.Tests.Unit;

/// <summary>The Event Grid format, pre-encoded events and namespace topics, against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class SchemaAndNamespaceTests {
    private const string Topic = "https://contoso.westeurope-1.eventgrid.azure.net/api/events";
    private const string Namespace = "https://contoso.westeurope-1.eventgrid.azure.net";

    private static (EventGridPublishingClient Client, FakeHttpHandler Http) Publisher(EventGridEventSchema schema) {
        var http = new FakeHttpHandler(_ => FakeHttpHandler.Answer(HttpStatusCode.OK));
        var options = new EventGridPublisherClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        return (EventGridPublishingClient.FromClient(new EventGridPublisherClient(new Uri(Topic), new AzureKeyCredential("key"), options), schema), http);
    }

    private static (EventGridNamespaceClient Client, FakeHttpHandler Http) Namespaced(Func<HttpRequestMessage, HttpResponseMessage> respond) {
        var http = new FakeHttpHandler(respond);
        var transport = new HttpClientTransport(new HttpClient(http));
        var sender = new EventGridSenderClient(new Uri(Namespace), "orders", new AzureKeyCredential("key"),
            new EventGridSenderClientOptions { Transport = transport, Retry = { MaxRetries = 0 } });
        return (EventGridNamespaceClient.FromClients(sender, subscription => new EventGridReceiverClient(new Uri(Namespace), "orders", subscription,
            new AzureKeyCredential("key"), new EventGridReceiverClientOptions { Transport = transport, Retry = { MaxRetries = 0 } })), http);
    }

    [Fact]
    public async Task AnEventGridSchemaTopicGetsSubjectTypeAndVersion() {
        var (client, http) = Publisher(EventGridEventSchema.EventGrid);

        await client.SendEventAsync(EventGridOutgoingEvent.FromJson("/orders", "Contoso.Orders.Created", new { id = 7 }));

        var sent = JsonDocument.Parse(http.Last.Body!).RootElement[0];
        Assert.Equal(("/orders", "Contoso.Orders.Created", "1.0"),
            (sent.GetProperty("subject").GetString(), sent.GetProperty("eventType").GetString(), sent.GetProperty("dataVersion").GetString()));
        Assert.Equal(7, sent.GetProperty("data").GetProperty("id").GetInt32());
    }

    [Fact]
    public async Task AnEventGridSchemaTopicTakesJsonDataOnly() {
        var (client, http) = Publisher(EventGridEventSchema.EventGrid);

        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventAsync(EventGridOutgoingEvent.FromBytes("/orders", "t", new byte[] { 1 })));

        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task EncodedEventsAreSentAsTheyAre() {
        var (client, http) = Publisher(EventGridEventSchema.CloudEvents);
        var json = """[{"specversion":"1.0","id":"1","source":"/orders","type":"t"}]"""u8.ToArray();

        await client.SendEncodedEventsAsync(json);

        Assert.Equal("1", JsonDocument.Parse(http.Last.Body!).RootElement[0].GetProperty("id").GetString());
        Assert.Contains("cloudevents-batch+json", http.Last.Header("Content-Type"));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEncodedEventsAsync("""{"id":"1"}"""u8.ToArray()));
    }

    [Fact]
    public async Task ReceivedEventsCarryTheirLockToken() {
        const string json = """{"value":[{"brokerProperties":{"lockToken":"lt-1","deliveryCount":2},"event":{"specversion":"1.0","id":"e1","source":"/orders","type":"Contoso.Orders.Created","datacontenttype":"application/json","data":{"id":7}}}]}""";
        var (client, http) = Namespaced(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, json, ("Content-Type", "application/json")));

        var events = await client.ReceiveEventsAsync("billing", maxEvents: 10, maxWaitTime: TimeSpan.FromSeconds(30));

        var received = Assert.Single(events);
        Assert.Equal(("e1", "lt-1", 2), (received.Id, received.LockToken, received.DeliveryCount));
        Assert.Equal(7, received.GetData<JsonElement>().GetProperty("id").GetInt32());
        Assert.Contains("/topics/orders/eventsubscriptions/billing:receive", http.Last.Uri.AbsolutePath);
        Assert.Equal(("10", "30"), (http.Last.Query("maxEvents"), http.Last.Query("maxWaitTime")));
    }

    [Fact]
    public async Task ASettlementSaysWhichTokensFailed() {
        const string json = """{"succeededLockTokens":["a"],"failedLockTokens":[{"lockToken":"b","error":{"code":"TokenLost","message":"expired"}}]}""";
        var (client, _) = Namespaced(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, json, ("Content-Type", "application/json")));

        var result = await client.AcknowledgeEventsAsync("billing", ["a", "b"]);

        Assert.Equal(["a"], result.SucceededLockTokens);
        Assert.Equal([("b", "TokenLost", "expired")], result.FailedLockTokens);
    }

    [Fact]
    public async Task LimitsAreCheckedBeforeAnyRequest() {
        var (client, http) = Namespaced(_ => FakeHttpHandler.Answer(HttpStatusCode.OK));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.ReceiveEventsAsync("billing", maxEvents: 101));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.ReceiveEventsAsync("billing", maxWaitTime: TimeSpan.FromSeconds(5)));
        await Assert.ThrowsAsync<ArgumentException>(() => client.RejectEventsAsync("billing", []));
        await Assert.ThrowsAsync<ArgumentException>(() => client.ReleaseEventsAsync(" ", ["a"]));
        Assert.Empty(http.Requests);
    }
}
