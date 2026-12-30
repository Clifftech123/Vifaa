using System.Runtime.Serialization;
using Azure.Messaging.EventHubs.Producer;

namespace Vifaa.EventHubs.Tests.Unit;

/// <summary>The real client against a stand-in for the SDK's producer. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class SendingTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly Mock<EventHubProducerClient> _sdk = new();
    private readonly List<string[]> _sent = [];
    private readonly List<string?> _partitionKeys = [];
    private int _eventsPerBatch = 100;

    public SendingTests() {
        var stores = new Dictionary<EventDataBatch, List<EventData>>();
        _sdk.Setup(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>()))
            .Returns<CreateBatchOptions, CancellationToken>((options, _) => {
                _partitionKeys.Add(options.PartitionKey);
                var store = new List<EventData>();
                var batch = EventHubsModelFactory.EventDataBatch(1024, store, options, eventData =>
                    eventData.Properties.Values.All(value => value is string)
                        ? store.Count < _eventsPerBatch && eventData.EventBody.ToString() != "huge"
                        : throw new SerializationException("unsupported"));
                stores[batch] = store;
                return new ValueTask<EventDataBatch>(batch);
            });
        _sdk.Setup(x => x.SendAsync(It.IsAny<EventDataBatch>(), It.IsAny<CancellationToken>()))
            .Callback<EventDataBatch, CancellationToken>((batch, _) => {
                Events.AddRange(stores[batch]);
                _sent.Add(stores[batch].Select(eventData => eventData.EventBody.ToString()).ToArray());
            })
            .Returns(Task.CompletedTask);
    }

    private List<EventData> Events { get; } = [];

    private EventHubsSendingClient Client() => EventHubsSendingClient.FromClient(_sdk.Object);

    private static EventHubsOutgoingEvent[] Outgoing(params string[] bodies) =>
        bodies.Select(body => new EventHubsOutgoingEvent(body)).ToArray();

    [Fact]
    public async Task AnEventKeepsItsContentAndDetails() {
        var text = _faker.Commerce.ProductName();
        var outgoing = new EventHubsOutgoingEvent(text) { MessageId = "1", ContentType = "text/plain", CorrelationId = "c" };
        outgoing.Properties["region"] = "gh";

        await Client().SendEventAsync(outgoing, "customer-7");

        var sent = Assert.Single(Events);
        Assert.Equal((text, "1", "text/plain", "c", "gh"),
            (sent.EventBody.ToString(), sent.MessageId, sent.ContentType, sent.CorrelationId, (string)sent.Properties["region"]));
        Assert.Equal(["customer-7"], _partitionKeys);
    }

    [Fact]
    public async Task EventsThatFitAreSentInOneRequest() {
        await Client().SendEventsAsync(Outgoing("a", "b", "c"));

        Assert.Equal([["a", "b", "c"]], _sent);
        Assert.Equal([null], _partitionKeys);
    }

    [Fact]
    public async Task EventsThatDoNotFitTogetherAreSplitInOrderWithTheSameKey() {
        _eventsPerBatch = 2;

        await Client().SendEventsAsync(Outgoing("a", "b", "c", "d", "e"), "key");

        Assert.Equal([["a", "b"], ["c", "d"], ["e"]], _sent);
        Assert.Equal(["key", "key", "key"], _partitionKeys);
    }

    [Theory]
    [InlineData("huge", "a", "b", 0)]
    [InlineData("a", "b", "huge", 2)]
    public async Task AnEventThatIsTooLargeStopsAllOfThem(string first, string second, string third, int index) {
        _eventsPerBatch = 1;

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendEventsAsync(Outgoing(first, second, third)));

        Assert.Equal("MessageSizeExceeded", error.ErrorCode);
        Assert.Contains($"index {index} ", error.Message);
        Assert.Empty(_sent);
    }

    [Fact]
    public async Task AFailurePartWaySaysHowManyWereAccepted() {
        _eventsPerBatch = 2;
        _sdk.SetupSequence(x => x.SendAsync(It.IsAny<EventDataBatch>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask)
            .ThrowsAsync(new EventHubsException(true, "orders", EventHubsException.FailureReason.ServiceTimeout));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendEventsAsync(Outgoing("a", "b", "c", "d", "e")));

        Assert.Equal("ServiceTimeout", error.ErrorCode);
        Assert.Contains("first 2 of 5", error.Message);
    }

    [Fact]
    public async Task NoEventsMeansNoRequest() {
        await Client().SendEventsAsync([]);

        _sdk.Verify(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AFailureCarriesTheReasonAndTheOriginalError() {
        var original = new EventHubsException(false, "orders", EventHubsException.FailureReason.ResourceNotFound);
        _sdk.Setup(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>())).ThrowsAsync(original);

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendEventAsync(new EventHubsOutgoingEvent("x")));

        Assert.Equal("ResourceNotFound", error.ErrorCode);
        Assert.Same(original, error.InnerException);
    }

    [Fact]
    public async Task AFailedSignInIsAnAzureServiceException() {
        _sdk.Setup(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Azure.Identity.AuthenticationFailedException("no identity"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendEventAsync(new EventHubsOutgoingEvent("x")));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }

    [Fact]
    public async Task AServiceThatCannotBeReachedHasStatusZero() {
        _sdk.Setup(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new System.Net.Sockets.SocketException());

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendEventAsync(new EventHubsOutgoingEvent("x")));

        Assert.Equal(0, error.StatusCode);
    }

    [Fact]
    public async Task ARefusedRequestIsAnAzureServiceException() {
        _sdk.Setup(x => x.SendAsync(It.IsAny<EventDataBatch>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("no role"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().SendEventAsync(new EventHubsOutgoingEvent("x")));

        Assert.Equal("Unauthorized", error.ErrorCode);
    }

    [Fact]
    public async Task CancellingStaysACancellation() {
        _sdk.Setup(x => x.SendAsync(It.IsAny<EventDataBatch>(), It.IsAny<CancellationToken>())).ThrowsAsync(new TaskCanceledException());

        await Assert.ThrowsAsync<TaskCanceledException>(
            () => Client().SendEventAsync(new EventHubsOutgoingEvent("x"), cancellationToken: new CancellationToken(true)));
    }

    [Fact]
    public async Task BadArgumentsAreRejected() {
        var client = Client();
        var unsupported = new EventHubsOutgoingEvent("x");
        unsupported.Properties["value"] = new object();

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendEventAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendEventsAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventsAsync([null!]));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventAsync(new EventHubsOutgoingEvent("x"), " "));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventAsync(new EventHubsOutgoingEvent { Body = null! }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEventAsync(unsupported));
        Assert.Throws<ArgumentNullException>(() => new EventHubsOutgoingEvent(null!));
        Assert.Throws<ArgumentNullException>(() => EventHubsSendingClient.FromClient(null!));
        Assert.Empty(_sent);
    }

    [Fact]
    public async Task ADisposedClientSendsNothingAndLeavesYourSdkClientOpen() {
        var client = Client();
        client.Dispose();
        await client.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.SendEventAsync(new EventHubsOutgoingEvent("x")));
        _sdk.Verify(x => x.DisposeAsync(), Times.Never);
        _sdk.Verify(x => x.CloseAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AClientMadeFromSettingsCanBeDisposed() {
        var client = new EventHubsSendingClient(new EventHubsSendingOptions {
            FullyQualifiedNamespace = "contoso.servicebus.windows.net",
            EventHubName = "orders"
        });

        await client.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.SendEventAsync(new EventHubsOutgoingEvent("x")));
    }
}
