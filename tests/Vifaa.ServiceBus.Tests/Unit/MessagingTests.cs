using Azure.Messaging.ServiceBus;
using Bogus;

namespace Vifaa.ServiceBus.Tests.Unit;

/// <summary>The real client against stand-ins for the SDK's sender and receiver. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class MessagingTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly Mock<ServiceBusClient> _sdk = new();
    private readonly Mock<ServiceBusSender> _sender = new();
    private readonly Mock<ServiceBusReceiver> _receiver = new();

    public MessagingTests() {
        _sdk.Setup(x => x.CreateSender("orders")).Returns(_sender.Object);
        _sdk.Setup(x => x.CreateReceiver("orders")).Returns(_receiver.Object);
        _sdk.Setup(x => x.CreateReceiver("events", "billing")).Returns(_receiver.Object);
    }

    private ServiceBusMessagingClient Client() => ServiceBusMessagingClient.FromClient(_sdk.Object);

    [Fact]
    public async Task AMessageKeepsItsContentAndDetails() {
        ServiceBusMessage? sent = null;
        _sender.Setup(x => x.SendMessageAsync(It.IsAny<ServiceBusMessage>(), default))
            .Callback<ServiceBusMessage, CancellationToken>((message, _) => sent = message);
        var text = _faker.Commerce.ProductName();
        var outgoing = new ServiceBusOutgoingMessage(text) { MessageId = "1", Subject = "created" };
        outgoing.Properties["region"] = "gh";

        await Client().SendMessageAsync("orders", outgoing);

        Assert.Equal((text, "1", "created", "gh"),
            (sent!.Body.ToString(), sent.MessageId, sent.Subject, (string)sent.ApplicationProperties["region"]));
    }

    [Fact]
    public async Task ADeliveryIsSettledOnTheConnectionThatReceivedIt() {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(BinaryData.FromString("order"), messageId: "1", deliveryCount: 2);
        _receiver.Setup(x => x.ReceiveMessagesAsync(1, null, default)).ReturnsAsync([message]);
        var client = Client();

        var delivery = Assert.Single(await client.ReceiveMessagesAsync("orders"));
        await client.CompleteMessageAsync(delivery);

        Assert.Equal(("1", 2), (delivery.MessageId, delivery.DeliveryCount));
        _receiver.Verify(x => x.CompleteMessageAsync(message, default), Times.Once);
    }

    [Fact]
    public async Task ConnectionsAreOpenedOnceForEachName() {
        _receiver.Setup(x => x.ReceiveMessagesAsync(1, null, default)).ReturnsAsync([]);
        var client = Client();

        await client.ReceiveSubscriptionMessagesAsync("events", "billing");
        await client.ReceiveSubscriptionMessagesAsync("events", "billing");

        _sdk.Verify(x => x.CreateReceiver("events", "billing"), Times.Once);
    }

    [Fact]
    public async Task AFailureCarriesTheReason() {
        _sender.Setup(x => x.SendMessageAsync(It.IsAny<ServiceBusMessage>(), default))
            .ThrowsAsync(new ServiceBusException("gone", ServiceBusFailureReason.MessagingEntityNotFound));

        var error = await Assert.ThrowsAsync<AzureServiceException>(
            () => Client().SendMessageAsync("orders", new ServiceBusOutgoingMessage("x")));

        Assert.Equal("MessagingEntityNotFound", error.ErrorCode);
    }

    [Fact]
    public async Task BadArgumentsAreRejected() {
        var client = Client();

        await Assert.ThrowsAsync<ArgumentException>(() => client.ReceiveMessagesAsync(" "));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.ReceiveMessagesAsync("orders", 0));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendMessagesAsync("orders", [null!]));
    }

    [Fact]
    public async Task RegistrationNeedsAWayToConnect() {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddServiceBusMessaging());

        services.AddVifaa().AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
        await using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IServiceBusMessagingClient>());
    }

    [Fact]
    public async Task AFailureToOpenAConnectionIsNotKept() {
        _sdk.SetupSequence(x => x.CreateSender("flaky"))
            .Throws(new InvalidOperationException("no"))
            .Returns(_sender.Object);
        var client = Client();
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.SendMessageAsync("flaky", new ServiceBusOutgoingMessage("x")));

        await client.SendMessageAsync("flaky", new ServiceBusOutgoingMessage("x"));
        await client.DisposeAsync();
    }

    [Fact]
    public async Task ADisposedClientOpensNothingNew() {
        var client = Client();
        client.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.SendMessageAsync("orders", new ServiceBusOutgoingMessage("x")));
        _sdk.Verify(x => x.CreateSender(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ARefusedRequestIsAnAzureServiceException() {
        _sender.Setup(x => x.SendMessageAsync(It.IsAny<ServiceBusMessage>(), default))
            .ThrowsAsync(new UnauthorizedAccessException("no role"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(
            () => Client().SendMessageAsync("orders", new ServiceBusOutgoingMessage("x")));

        Assert.Equal("Unauthorized", error.ErrorCode);
    }

    [Fact]
    public async Task MessagesThatFitOneBatchAreSentTogether() {
        var stores = SetupBatches(capacity: 10);

        await Client().SendMessagesAsync("orders", [new ServiceBusOutgoingMessage("a"), new ServiceBusOutgoingMessage("b")]);

        Assert.Equal([["a", "b"]], stores.Select(store => store.Select(m => m.Body.ToString()).ToArray()));
    }

    [Fact]
    public async Task MoreMessagesThanABatchHoldsGoOutInSeveralBatchesInOrder() {
        var stores = SetupBatches(capacity: 2);

        await Client().SendMessagesAsync("orders", new[] { "a", "b", "c", "d", "e" }.Select(text => new ServiceBusOutgoingMessage(text)));

        Assert.Equal([["a", "b"], ["c", "d"], ["e"]], stores.Select(store => store.Select(m => m.Body.ToString()).ToArray()));
        _sender.Verify(x => x.SendMessagesAsync(It.IsAny<ServiceBusMessageBatch>(), default), Times.Exactly(3));
    }

    [Fact]
    public async Task AMessageTooLargeForAnyBatchIsRejected() {
        SetupBatches(capacity: 0);

        await Assert.ThrowsAsync<ArgumentException>(() => Client().SendMessagesAsync("orders", [new ServiceBusOutgoingMessage("big")]));
        _sender.Verify(x => x.SendMessagesAsync(It.IsAny<ServiceBusMessageBatch>(), default), Times.Never);
    }

    // Each batch created holds at most `capacity` messages; the returned list collects what each one carried.
    private List<List<ServiceBusMessage>> SetupBatches(int capacity) {
        var stores = new List<List<ServiceBusMessage>>();
        _sender.Setup(x => x.CreateMessageBatchAsync(default)).ReturnsAsync(() => {
            var store = new List<ServiceBusMessage>();
            stores.Add(store);
            return ServiceBusModelFactory.ServiceBusMessageBatch(1024, store, tryAddCallback: _ => store.Count < capacity);
        });
        return stores;
    }

    [Fact]
    public async Task ADeliveryCanBeAbandonedDeadLetteredOrRenewed() {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: "1");
        _receiver.Setup(x => x.ReceiveMessagesAsync(1, null, default)).ReturnsAsync([message]);
        var client = Client();
        var delivery = Assert.Single(await client.ReceiveMessagesAsync("orders"));

        await client.RenewMessageLockAsync(delivery);
        await client.AbandonMessageAsync(delivery);
        await client.DeadLetterMessageAsync(delivery, "invalid", "no customer");

        _receiver.Verify(x => x.RenewMessageLockAsync(message, default), Times.Once);
        _receiver.Verify(x => x.AbandonMessageAsync(message, null, default), Times.Once);
        _receiver.Verify(x => x.DeadLetterMessageAsync(message, "invalid", "no customer", default), Times.Once);
    }

    [Fact]
    public async Task CancellingStaysACancellation() {
        _sender.Setup(x => x.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException());

        await Assert.ThrowsAsync<TaskCanceledException>(
            () => Client().SendMessageAsync("orders", new ServiceBusOutgoingMessage("x"), new CancellationToken(true)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void UnusualRetrySettingsAreAccepted(int attempts) {
        var retry = new VifaaRetryOptions { MaxRetryAttempts = attempts, InitialDelay = TimeSpan.Zero };

        _ = new ServiceBusMessagingClient(
            new ServiceBusMessagingOptions { FullyQualifiedNamespace = "contoso.servicebus.windows.net" }, retry);
    }

    [Fact]
    public async Task ADeliveryMadeForATestCannotBeSettledOnAzure() {
        var delivery = ServiceBusDelivery.Create("1", BinaryData.FromString("order"), deliveryCount: 3);

        Assert.Equal(("1", "order", 3), (delivery.MessageId, delivery.Body.ToString(), delivery.DeliveryCount));
        await Assert.ThrowsAsync<ArgumentException>(() => Client().CompleteMessageAsync(delivery));
    }

    [Fact]
    public async Task AFailedSignInIsAnAzureServiceException() {
        _sender.Setup(x => x.SendMessageAsync(It.IsAny<ServiceBusMessage>(), default))
            .ThrowsAsync(new Azure.Identity.AuthenticationFailedException("no identity"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(
            () => Client().SendMessageAsync("orders", new ServiceBusOutgoingMessage("x")));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }
}
