namespace Vifaa.Queues.Tests.Integration;

[Trait("Category", "Integration")]
public class MessageTests : QueueIntegrationTest {
    [Fact]
    public async Task SentMessagesAreReceivedInOrderWithTheirDetails() {
        var texts = Data.Texts(3);

        await Queues.SendMessagesAsync(Queue, texts);
        var messages = await Queues.ReceiveMessagesAsync(Queue, maxMessages: 10);

        Assert.Equal(texts, messages.Select(message => message.MessageText));
        Assert.All(messages, message => {
            Assert.NotNull(message.PopReceipt);
            Assert.Equal(1, message.DequeueCount);
            Assert.NotNull(message.InsertedOn);
        });
    }

    [Fact]
    public async Task BytesAreReadBackAsTheSameBytes() {
        var content = Data.Content();

        await Queues.SendMessageAsync(Queue, content);
        var message = Assert.Single(await Queues.ReceiveMessagesAsync(Queue));

        Assert.Equal(content, message.GetBytes());
    }

    [Fact]
    public async Task PeekingLeavesTheMessageInTheQueue() {
        var text = Data.Text();
        await Queues.SendMessageAsync(Queue, text);

        var peeked = Assert.Single(await Queues.PeekMessagesAsync(Queue));

        Assert.Equal(text, peeked.MessageText);
        Assert.Null(peeked.PopReceipt);
        Assert.Equal(text, Assert.Single(await Queues.ReceiveMessagesAsync(Queue)).MessageText);
    }

    [Fact]
    public async Task ADelayedMessageCannotBeReceivedYet() {
        await Queues.SendMessageAsync(Queue, Data.Text(), visibilityTimeout: TimeSpan.FromMinutes(5));

        Assert.Empty(await Queues.ReceiveMessagesAsync(Queue));
    }

    [Fact]
    public async Task UpdatingGivesANewReceiptThatDeletesTheMessage() {
        await Queues.SendMessageAsync(Queue, Data.Text());
        var received = Assert.Single(await Queues.ReceiveMessagesAsync(Queue));
        var text = Data.Text();

        var updated = await Queues.UpdateMessageAsync(Queue, received.MessageId, received.PopReceipt!, text, TimeSpan.Zero);

        Assert.Equal(text, Assert.Single(await Queues.PeekMessagesAsync(Queue)).MessageText);
        await Assert.ThrowsAsync<AzureStorageException>(
            () => Queues.DeleteMessageAsync(Queue, received.MessageId, received.PopReceipt!));
        await Queues.DeleteMessageAsync(Queue, received.MessageId, updated.PopReceipt);
        Assert.Empty(await Queues.PeekMessagesAsync(Queue));
    }

    [Fact]
    public async Task SendingToAMissingQueueSaysHowManyWereSent() {
        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => Queues.SendMessagesAsync($"{Queue}-missing", Data.Texts(2)));

        Assert.Equal(404, error.StatusCode);
        Assert.Equal("QueueNotFound", error.ErrorCode);
        Assert.StartsWith("Sent 0 messages", error.Message);
    }

    [Fact]
    public async Task ADelayedMessageCanBeCancelledWithTheReceiptFromSending() {
        var sent = await Queues.SendMessageAsync(Queue, Data.Text(), visibilityTimeout: TimeSpan.FromMinutes(5));

        await Queues.DeleteMessageAsync(Queue, sent.MessageId, sent.PopReceipt);

        Assert.Equal(0, await Queues.GetApproximateMessageCountAsync(Queue));
    }

    [Fact]
    public async Task AMessageIsGoneAfterItsTimeToLive() {
        await Queues.SendMessageAsync(Queue, Data.Text(), timeToLive: TimeSpan.FromSeconds(1));

        await Task.Delay(TimeSpan.FromSeconds(2));

        Assert.Empty(await Queues.PeekMessagesAsync(Queue));
    }
}
