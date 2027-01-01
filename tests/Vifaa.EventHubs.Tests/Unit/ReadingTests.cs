using System.Runtime.CompilerServices;
using Azure.Messaging.EventHubs.Consumer;
using Azure.Messaging.EventHubs.Producer;

namespace Vifaa.EventHubs.Tests.Unit;

/// <summary>Reading partitions, partition sends and properties, against stand-ins for the SDK's clients.</summary>
[Trait("Category", "Unit")]
public class ReadingTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20270101) };
    private readonly Mock<EventHubConsumerClient> _consumer = new();

    private static async IAsyncEnumerable<PartitionEvent> Stream(string partitionId, IEnumerable<string> bodies,
        Exception? failAtEnd = null, [EnumeratorCancellation] CancellationToken cancellationToken = default) {
        var partition = EventHubsModelFactory.PartitionContext("ns", "hub", "$Default", partitionId);
        var sequence = 0L;
        foreach (var body in bodies) {
            await Task.Yield();
            yield return new PartitionEvent(partition, EventHubsModelFactory.EventData(new BinaryData(body), sequenceNumber: sequence++, offsetString: null));
        }
        if (failAtEnd != null) throw failAtEnd;
    }

    [Fact]
    public async Task APartitionIsReadFromTheGivenPosition() {
        var bodies = new[] { _faker.Lorem.Word(), _faker.Lorem.Word() };
        EventPosition? position = null;
        _consumer.Setup(x => x.ReadEventsFromPartitionAsync("2", It.IsAny<EventPosition>(), It.IsAny<CancellationToken>()))
            .Callback<string, EventPosition, CancellationToken>((_, start, _) => position = start)
            .Returns<string, EventPosition, CancellationToken>((id, _, token) => Stream(id, bodies, cancellationToken: token));

        var read = new List<EventHubsReceivedEvent>();
        await foreach (var received in EventHubsReadingClient.FromClient(_consumer.Object)
                           .ReadEventsFromPartitionAsync("2", EventHubsStartPosition.FromSequenceNumber(5)))
            read.Add(received);

        Assert.Equal(bodies, read.Select(received => received.Body.ToString()));
        Assert.All(read, received => Assert.Equal("2", received.PartitionId));
        Assert.Equal(EventPosition.FromSequenceNumber(5), position);
    }

    [Fact]
    public async Task AReadEventHasNoCheckpoint() {
        _consumer.Setup(x => x.ReadEventsAsync(true, It.IsAny<ReadEventOptions>(), It.IsAny<CancellationToken>()))
            .Returns<bool, ReadEventOptions, CancellationToken>((_, _, token) => Stream("0", ["a"], cancellationToken: token));

        await foreach (var received in EventHubsReadingClient.FromClient(_consumer.Object).ReadEventsAsync(startReadingAtEarliestEvent: true))
            await Assert.ThrowsAsync<InvalidOperationException>(() => received.CheckpointAsync());
    }

    [Fact]
    public async Task AFailureWhileReadingIsAnAzureServiceException() {
        _consumer.Setup(x => x.ReadEventsFromPartitionAsync("0", It.IsAny<EventPosition>(), It.IsAny<CancellationToken>()))
            .Returns<string, EventPosition, CancellationToken>((id, _, token) => Stream(id, ["a"],
                new EventHubsException(false, "hub", EventHubsException.FailureReason.ResourceNotFound), token));

        var read = 0;
        var error = await Assert.ThrowsAsync<AzureServiceException>(async () => {
            await foreach (var _ in EventHubsReadingClient.FromClient(_consumer.Object).ReadEventsFromPartitionAsync("0", EventHubsStartPosition.Earliest))
                read++;
        });

        Assert.Equal(1, read);
        Assert.Equal("ResourceNotFound", error.ErrorCode);
    }

    [Fact]
    public async Task PropertiesAreMapped() {
        var created = _faker.Date.PastOffset();
        _consumer.Setup(x => x.GetEventHubPropertiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(EventHubsModelFactory.EventHubProperties("orders", created, ["0", "1"]));
        _consumer.Setup(x => x.GetPartitionPropertiesAsync("1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(EventHubsModelFactory.PartitionProperties("orders", "1", false, 3, 9, "42", created));
        var client = EventHubsReadingClient.FromClient(_consumer.Object);

        var hub = await client.GetEventHubDetailsAsync();
        var partition = await client.GetPartitionDetailsAsync("1");

        Assert.Equal(("orders", created), (hub.Name, hub.CreatedOn));
        Assert.Equal(["0", "1"], hub.PartitionIds);
        Assert.Equal(("1", false, 3L, 9L, "42"), (partition.Id, partition.IsEmpty, partition.BeginningSequenceNumber,
            partition.LastEnqueuedSequenceNumber, partition.LastEnqueuedOffset));
    }

    [Fact]
    public async Task EventsCanGoToOnePartition() {
        var producer = new Mock<EventHubProducerClient>();
        CreateBatchOptions? used = null;
        producer.Setup(x => x.CreateBatchAsync(It.IsAny<CreateBatchOptions>(), It.IsAny<CancellationToken>()))
            .Returns<CreateBatchOptions, CancellationToken>((options, _) => {
                used = options;
                return new ValueTask<EventDataBatch>(EventHubsModelFactory.EventDataBatch(1024, new List<EventData>(), options, _ => true));
            });
        producer.Setup(x => x.SendAsync(It.IsAny<EventDataBatch>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await EventHubsSendingClient.FromClient(producer.Object).SendEventsToPartitionAsync("3", [new EventHubsOutgoingEvent("a")]);

        Assert.Equal(("3", (string?)null), (used!.PartitionId, used.PartitionKey));
        await Assert.ThrowsAsync<ArgumentException>(() => EventHubsSendingClient.FromClient(producer.Object).SendEventsToPartitionAsync(" ", []));
    }

    [Fact]
    public void ReadingNeedsAConsumerGroup() {
        var options = new EventHubsReadingOptions { FullyQualifiedNamespace = "contoso.servicebus.windows.net", EventHubName = "orders", ConsumerGroup = " " };

        Assert.Throws<ArgumentException>(options.Validate);
    }
}
