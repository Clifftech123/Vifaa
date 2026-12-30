using System.Text;

namespace Vifaa.WebPubSub.Tests.Unit;

[Trait("Category", "Unit")]
public class MessageTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly FakeWebPubSub _service = new();

    private sealed record Order(string OrderId, int Quantity);

    [Fact]
    public async Task ABroadcastCarriesTheTextAndCanBeSentAgain() {
        var text = _faker.Lorem.Sentence();
        var message = WebPubSubOutgoingMessage.FromText(text);
        var client = _service.Client();

        await client.SendToAllAsync(message);
        await client.SendToAllAsync(message);

        Assert.Equal(2, _service.Requests.Count);
        Assert.All(_service.Requests, request => {
            Assert.Equal(("POST", "/api/hubs/chat/:send", "text/plain"), (request.Method, request.Path, request.ContentType));
            Assert.Equal(text, Encoding.UTF8.GetString(request.Body));
        });
    }

    [Fact]
    public async Task JsonAndBytesKeepTheirContentType() {
        var bytes = _faker.Random.Bytes(64);
        var client = _service.Client();

        await client.SendToGroupAsync("room", WebPubSubOutgoingMessage.FromJson(new Order("a1", 2)));
        await client.SendToGroupAsync("room", WebPubSubOutgoingMessage.FromBytes(bytes));

        var (json, binary) = (_service.Requests[0], _service.Requests[1]);
        Assert.Equal(("/api/hubs/chat/groups/room/:send", "application/json"), (json.Path, json.ContentType));
        Assert.Equal("""{"orderId":"a1","quantity":2}""", Encoding.UTF8.GetString(json.Body));
        Assert.Equal("application/octet-stream", binary.ContentType);
        Assert.Equal(bytes, binary.Body);
    }

    [Fact]
    public async Task ExcludedConnectionsAreNamedInTheRequest() {
        var client = _service.Client();
        var message = WebPubSubOutgoingMessage.FromText("hi");

        await client.SendToAllAsync(message, ["one", "two"]);
        await client.SendToGroupAsync("room", message, ["three"]);

        Assert.Contains("excluded=one&excluded=two", _service.Requests[0].Query);
        Assert.Contains("excluded=three", _service.Requests[1].Query);
    }

    [Fact]
    public async Task BadArgumentsSendNothing() {
        var client = _service.Client();

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendToAllAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendToGroupAsync("room", null!));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToAllAsync(WebPubSubOutgoingMessage.FromText("x"), [" "]));
        Assert.Throws<ArgumentNullException>(() => WebPubSubOutgoingMessage.FromText(null!));
        Assert.Empty(_service.Requests);
    }
}
