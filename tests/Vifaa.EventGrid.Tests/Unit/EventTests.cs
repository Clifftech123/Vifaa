using System.Net;
using System.Text.Json;
using Azure.Core;

namespace Vifaa.EventGrid.Tests.Unit;

[Trait("Category", "Unit")]
public class EventTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly FakeEventGrid _service = new();

    private sealed record Order(string OrderId, int Quantity);

    private EventGridOutgoingEvent Event(string text = "hi") => EventGridOutgoingEvent.FromText("/orders", "Contoso.OrderPlaced", text);

    [Fact]
    public async Task OneEventIsSentAsABatchOfOneCloudEvent() {
        var orderId = _faker.Random.AlphaNumeric(10);
        var before = DateTimeOffset.UtcNow;
        var placed = EventGridOutgoingEvent.FromJson("/orders", "Contoso.OrderPlaced", new Order(orderId, 2));

        await _service.Client().SendEventAsync(placed);

        var request = _service.Requests.Single();
        Assert.Equal(("POST", "/api/events", "application/cloudevents-batch+json"), (request.Method, request.Address.AbsolutePath, request.ContentType));
        Assert.Equal(FakeEventGrid.Key, request.Headers["aeg-sas-key"]);
        var sent = request.Events.Single();
        Assert.Equal("1.0", sent.GetProperty("specversion").GetString());
        Assert.Equal("/orders", sent.GetProperty("source").GetString());
        Assert.Equal("Contoso.OrderPlaced", sent.GetProperty("type").GetString());
        Assert.Equal("application/json", sent.GetProperty("datacontenttype").GetString());
        Assert.Equal($$"""{"orderId":"{{orderId}}","quantity":2}""", sent.GetProperty("data").GetRawText());
        Assert.True(Guid.TryParse(sent.GetProperty("id").GetString(), out _));
        Assert.InRange(sent.GetProperty("time").GetDateTimeOffset(), before, DateTimeOffset.UtcNow);
        Assert.False(sent.TryGetProperty("subject", out _));
        Assert.False(sent.TryGetProperty("dataschema", out _));
    }

    [Fact]
    public async Task EveryPropertyThatIsSetIsSent() {
        var time = new DateTimeOffset(2026, 12, 29, 8, 30, 0, TimeSpan.FromHours(1));
        var outgoing = Event();
        outgoing.Id = _faker.Random.AlphaNumeric(12);
        outgoing.Time = time;
        outgoing.Subject = "orders/42";
        outgoing.DataSchema = "https://contoso.com/order.json";
        outgoing.ExtensionAttributes["tenant"] = "north";
        outgoing.ExtensionAttributes["priority"] = 3;

        await _service.Client().SendEventAsync(outgoing);

        var sent = _service.Requests.Single().Events.Single();
        Assert.Equal(outgoing.Id, sent.GetProperty("id").GetString());
        Assert.Equal(time, sent.GetProperty("time").GetDateTimeOffset());
        Assert.Equal("orders/42", sent.GetProperty("subject").GetString());
        Assert.Equal("https://contoso.com/order.json", sent.GetProperty("dataschema").GetString());
        Assert.Equal("north", sent.GetProperty("tenant").GetString());
        Assert.Equal(3, sent.GetProperty("priority").GetInt32());
    }

    [Fact]
    public async Task TextAndBytesArriveAsTheyWere() {
        var text = "\"quoted\"\n{not json} é😀";
        var bytes = _faker.Random.Bytes(64);
        var source = bytes.ToArray();
        var binary = EventGridOutgoingEvent.FromBytes("/files", "Contoso.FileAdded", source, "image/png");
        source[0]++;

        await _service.Client().SendEventsAsync([
            Event(text), binary, EventGridOutgoingEvent.FromBytes("/files", "Contoso.FileAdded", bytes)
        ]);

        var sent = _service.Requests.Single().Events;
        Assert.Equal(("text/plain", text), (sent[0].GetProperty("datacontenttype").GetString(), sent[0].GetProperty("data").GetString()));
        Assert.Equal("image/png", sent[1].GetProperty("datacontenttype").GetString());
        Assert.Equal(bytes, sent[1].GetProperty("data_base64").GetBytesFromBase64());
        Assert.False(sent[1].TryGetProperty("data", out _));
        Assert.Equal("application/octet-stream", sent[2].GetProperty("datacontenttype").GetString());
    }

    [Fact]
    public async Task YourOwnSerializerSettingsAreUsedAndNullIsJsonNull() {
        await _service.Client().SendEventsAsync([
            EventGridOutgoingEvent.FromJson("/orders", "t", new Order("a", 1), new JsonSerializerOptions()),
            EventGridOutgoingEvent.FromJson<Order?>("/orders", "t", null)
        ]);

        var sent = _service.Requests.Single().Events;
        Assert.Equal("""{"OrderId":"a","Quantity":1}""", sent[0].GetProperty("data").GetRawText());
        Assert.Equal(JsonValueKind.Null, sent[1].GetProperty("data").ValueKind);
    }

    [Fact]
    public async Task ManyEventsGoInOneRequestInOrder() {
        var events = Enumerable.Range(0, 5000).Select(number => Event(number.ToString())).ToList();

        await _service.Client().SendEventsAsync(events);

        var sent = _service.Requests.Single().Events;
        Assert.Equal(events.Select(item => item.Id), sent.Select(item => item.GetProperty("id").GetString()));
        Assert.Equal(5000, events.Select(item => item.Id).Distinct().Count());
    }

    [Fact]
    public async Task AnEmptyBatchSendsNothing() {
        await _service.Client().SendEventsAsync([]);

        Assert.Empty(_service.Requests);
    }

    [Fact]
    public async Task ARetryAndASecondSendKeepTheIdAndTime() {
        var answers = 0;
        _service.Respond = (_, _) => Task.FromResult(FakeEventGrid.Response(
            answers++ == 0 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK));
        var client = _service.Client(retries: 1);
        var outgoing = Event();

        await client.SendEventAsync(outgoing);
        await client.SendEventAsync(outgoing);

        Assert.Equal(3, _service.Requests.Count);
        Assert.Single(_service.Requests.Select(request => request.Events.Single().GetRawText()).Distinct());
    }

    [Fact]
    public async Task WithAnIdentityTheRequestCarriesItsToken() {
        var credential = new Mock<TokenCredential>();
        TokenRequestContext asked = default;
        credential.Setup(x => x.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .Callback((TokenRequestContext context, CancellationToken _) => asked = context)
            .Returns(new ValueTask<AccessToken>(new AccessToken("entra-token", DateTimeOffset.UtcNow.AddHours(1))));

        await _service.Client(credential: credential.Object).SendEventAsync(Event());

        Assert.Equal(["https://eventgrid.azure.net/.default"], asked.Scopes);
        var headers = _service.Requests.Single().Headers;
        Assert.Equal("Bearer entra-token", headers["Authorization"]);
        Assert.False(headers.ContainsKey("aeg-sas-key"));
    }

    [Fact]
    public async Task ABadBatchIsRefusedBeforeAnythingIsSent() {
        var client = _service.Client();

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendEventAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendEventsAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventsAsync([Event(), null!]));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventsAsync(Enumerable.Repeat(Event(), 5001)));
        Assert.Empty(_service.Requests);
    }

    [Theory]
    [InlineData("Tenant", "x")]
    [InlineData("my-name", "x")]
    [InlineData("", "x")]
    [InlineData("source", "x")]
    [InlineData("tenant", 1.5)]
    [InlineData("tenant", null)]
    public async Task ABadExtensionAttributeIsRefusedBeforeAnythingIsSent(string name, object? value) {
        var bad = Event();
        bad.ExtensionAttributes[name] = value!;

        await Assert.ThrowsAnyAsync<ArgumentException>(() => _service.Client().SendEventsAsync([Event(), bad]));
        Assert.Empty(_service.Requests);
    }

    [Fact]
    public void AnEventNeedsASourceATypeAndAnId() {
        foreach (var blank in new[] { "", " " }) {
            Assert.Throws<ArgumentException>(() => EventGridOutgoingEvent.FromText(blank, "t", "x"));
            Assert.Throws<ArgumentException>(() => EventGridOutgoingEvent.FromJson("/s", blank, 1));
            Assert.Throws<ArgumentException>(() => EventGridOutgoingEvent.FromBytes("/s", "t", new byte[1], blank));
            Assert.Throws<ArgumentException>(() => Event().Id = blank);
        }

        Assert.Throws<ArgumentNullException>(() => EventGridOutgoingEvent.FromText(null!, "t", "x"));
        Assert.Throws<ArgumentNullException>(() => EventGridOutgoingEvent.FromText("/s", null!, "x"));
        Assert.Throws<ArgumentNullException>(() => EventGridOutgoingEvent.FromText("/s", "t", null!));
        Assert.Throws<ArgumentNullException>(() => Event().Id = null!);
    }
}
