using Azure.Messaging.ServiceBus;

namespace Vifaa.ServiceBus.Tests.Unit;

/// <summary>Scheduling, peeking, deferral, dead letters, sessions and processors, against stand-ins for the SDK.</summary>
[Trait("Category", "Unit")]
public class AdvancedMessagingTests {
    private readonly Mock<ServiceBusClient> _sdk = new();
    private readonly Mock<ServiceBusSender> _sender = new();
    private readonly Mock<ServiceBusReceiver> _receiver = new();

    public AdvancedMessagingTests() {
        _sdk.Setup(x => x.CreateSender("orders")).Returns(_sender.Object);
        _sdk.Setup(x => x.CreateReceiver("orders")).Returns(_receiver.Object);
    }

    private ServiceBusMessagingClient Client() => ServiceBusMessagingClient.FromClient(_sdk.Object);

    [Fact]
    public async Task AScheduledMessageReturnsItsSequenceNumberToCancelIt() {
        var at = DateTimeOffset.UtcNow.AddHours(1);
        _sender.Setup(x => x.ScheduleMessageAsync(It.Is<ServiceBusMessage>(m => m.SessionId == "s1"), at, default)).ReturnsAsync(42);
        var client = Client();

        var sequenceNumber = await client.ScheduleMessageAsync("orders", new ServiceBusOutgoingMessage("x") { SessionId = "s1" }, at);
        await client.CancelScheduledMessageAsync("orders", sequenceNumber);

        Assert.Equal(42, sequenceNumber);
        _sender.Verify(x => x.CancelScheduledMessageAsync(42, default), Times.Once);
    }

    [Fact]
    public async Task SeveralScheduledMessagesKeepTheirOrder() {
        var at = DateTimeOffset.UtcNow.AddHours(1);
        _sender.Setup(x => x.ScheduleMessagesAsync(It.IsAny<IEnumerable<ServiceBusMessage>>(), at, default)).ReturnsAsync([7L, 8L]);
        var client = Client();

        var numbers = await client.ScheduleMessagesAsync("orders", [new ServiceBusOutgoingMessage("a"), new ServiceBusOutgoingMessage("b")], at);
        await client.CancelScheduledMessagesAsync("orders", numbers);

        Assert.Equal([7L, 8L], numbers);
        _sender.Verify(x => x.CancelScheduledMessagesAsync(It.Is<IEnumerable<long>>(n => n.SequenceEqual(new[] { 7L, 8L })), default), Times.Once);
    }

    [Fact]
    public async Task APeekedMessageCannotBeSettled() {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: "1", sequenceNumber: 5);
        _receiver.Setup(x => x.PeekMessagesAsync(10, 3L, default)).ReturnsAsync([message]);
        var client = Client();

        var peeked = Assert.Single(await client.PeekMessagesAsync("orders", 10, 3));

        Assert.Equal(5, peeked.SequenceNumber);
        await Assert.ThrowsAsync<ArgumentException>(() => client.CompleteMessageAsync(peeked));
    }

    [Fact]
    public async Task ADeferredMessageIsReceivedAgainByItsSequenceNumber() {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: "1", sequenceNumber: 9);
        _receiver.Setup(x => x.ReceiveMessagesAsync(1, null, default)).ReturnsAsync([message]);
        _receiver.Setup(x => x.ReceiveDeferredMessagesAsync(It.Is<IEnumerable<long>>(n => n.Single() == 9), default)).ReturnsAsync([message]);
        var client = Client();
        var delivery = Assert.Single(await client.ReceiveMessagesAsync("orders"));

        await client.DeferMessageAsync(delivery);
        var again = Assert.Single(await client.ReceiveDeferredMessagesAsync("orders", [delivery.SequenceNumber]));
        await client.CompleteMessageAsync(again);

        _receiver.Verify(x => x.DeferMessageAsync(message, null, default), Times.Once);
        _receiver.Verify(x => x.CompleteMessageAsync(message, default), Times.Once);
    }

    [Fact]
    public async Task DeadLetteredMessagesAreReadFromTheDeadLetterQueue() {
        var deadLetters = new Mock<ServiceBusReceiver>();
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: "1",
            properties: new Dictionary<string, object> { ["DeadLetterReason"] = "invalid" });
        _sdk.Setup(x => x.CreateReceiver("orders", It.Is<ServiceBusReceiverOptions>(o => o.SubQueue == SubQueue.DeadLetter))).Returns(deadLetters.Object);
        deadLetters.Setup(x => x.ReceiveMessagesAsync(5, null, default)).ReturnsAsync([message]);
        var client = Client();

        var delivery = Assert.Single(await client.ReceiveDeadLetterMessagesAsync("orders", 5));
        await client.CompleteMessageAsync(delivery);

        Assert.Equal("invalid", delivery.DeadLetterReason);
        deadLetters.Verify(x => x.CompleteMessageAsync(message, default), Times.Once);
    }

    [Fact]
    public async Task ASessionReceivesSettlesAndKeepsState() {
        var session = new Mock<ServiceBusSessionReceiver>();
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: "1", sessionId: "order-7");
        session.SetupGet(x => x.SessionId).Returns("order-7");
        session.Setup(x => x.ReceiveMessagesAsync(1, null, default)).ReturnsAsync([message]);
        session.Setup(x => x.GetSessionStateAsync(default)).ReturnsAsync(BinaryData.FromString("step-2"));
        _sdk.Setup(x => x.AcceptNextSessionAsync("orders", It.IsAny<ServiceBusSessionReceiverOptions>(), default)).ReturnsAsync(session.Object);
        var client = Client();

        await using var taken = await client.AcceptSessionAsync("orders");
        var delivery = Assert.Single(await taken.ReceiveMessagesAsync());
        await client.CompleteMessageAsync(delivery);
        await taken.SetStateAsync(BinaryData.FromString("step-3"));

        Assert.Equal(("order-7", "order-7", "step-2"), (taken.SessionId, delivery.SessionId, (await taken.GetStateAsync())!.ToString()));
        session.Verify(x => x.CompleteMessageAsync(message, default), Times.Once);
        session.Verify(x => x.SetSessionStateAsync(It.Is<BinaryData>(d => d.ToString() == "step-3"), default), Times.Once);
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.RenewMessageLockAsync(delivery));
    }

    [Fact]
    public async Task ANamedSessionIsTaken() {
        var session = new Mock<ServiceBusSessionReceiver>();
        _sdk.Setup(x => x.AcceptSessionAsync("orders", "order-7", It.IsAny<ServiceBusSessionReceiverOptions>(), default)).ReturnsAsync(session.Object);

        await using var taken = await Client().AcceptSessionAsync("orders", "order-7");

        _sdk.Verify(x => x.AcceptSessionAsync("orders", "order-7", It.IsAny<ServiceBusSessionReceiverOptions>(), default), Times.Once);
    }

    [Fact]
    public async Task NoFreeSessionIsAnAzureServiceException() {
        _sdk.Setup(x => x.AcceptNextSessionAsync("orders", It.IsAny<ServiceBusSessionReceiverOptions>(), default))
            .ThrowsAsync(new ServiceBusException("none", ServiceBusFailureReason.ServiceTimeout));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().AcceptSessionAsync("orders"));

        Assert.Equal("ServiceTimeout", error.ErrorCode);
    }

    [Fact]
    public async Task ProcessingStartsWithTheOptionsAndStopsWhenCancelled() {
        var processor = new Mock<ServiceBusProcessor> { CallBase = false };
        ServiceBusProcessorOptions? used = null;
        _sdk.Setup(x => x.CreateProcessor("orders", It.IsAny<ServiceBusProcessorOptions>()))
            .Callback<string, ServiceBusProcessorOptions>((_, options) => used = options)
            .Returns(processor.Object);
        using var stop = new CancellationTokenSource();
        processor.Setup(x => x.StartProcessingAsync(It.IsAny<CancellationToken>())).Callback(() => stop.Cancel()).Returns(Task.CompletedTask);

        await Client().ProcessMessagesAsync("orders", (_, _) => Task.CompletedTask, _ => Task.CompletedTask,
            new ServiceBusProcessingOptions { MaxConcurrentCalls = 4, AutoCompleteMessages = false }, stop.Token);

        Assert.Equal((4, false), (used!.MaxConcurrentCalls, used.AutoCompleteMessages));
        processor.Verify(x => x.StopProcessingAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task ProcessingRejectsBadSettingsBeforeStarting() {
        var client = Client();

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.ProcessMessagesAsync("orders", null!, _ => Task.CompletedTask));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.ProcessMessagesAsync("orders", (_, _) => Task.CompletedTask,
            _ => Task.CompletedTask, new ServiceBusProcessingOptions { MaxConcurrentCalls = 0 }));
        _sdk.Verify(x => x.CreateProcessor(It.IsAny<string>(), It.IsAny<ServiceBusProcessorOptions>()), Times.Never);
    }

    [Fact]
    public async Task SessionProcessingUsesTheSessionSettings() {
        ServiceBusSessionProcessorOptions? used = null;
        // The SDK's session processor cannot run without a connection, so stop once it would be created.
        _sdk.Setup(x => x.CreateSessionProcessor("orders", It.IsAny<ServiceBusSessionProcessorOptions>()))
            .Callback<string, ServiceBusSessionProcessorOptions>((_, options) => used = options)
            .Throws(new InvalidOperationException("created"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => Client().ProcessSessionMessagesAsync("orders", (_, _) => Task.CompletedTask,
            _ => Task.CompletedTask, new ServiceBusProcessingOptions { MaxConcurrentSessions = 3, SessionIdleTimeout = TimeSpan.FromSeconds(5) }));

        Assert.Equal((3, 1, TimeSpan.FromSeconds(5)), (used!.MaxConcurrentSessions, used.MaxConcurrentCallsPerSession, used.SessionIdleTimeout));
    }
}
