using Azlume.Core.Domain.Models;
using Azlume.Queues;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class QueueClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteMessageAsync_ShouldDeleteMessage_Successfully() {
        // Arrange
        const string message = "Message to delete";
        await _queueClient!.SendMessageAsync(TestQueueName, message);
        var messages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 1);
        var messageToDelete = messages.First();

        // Act
        await _queueClient.DeleteMessageAsync(TestQueueName, messageToDelete.MessageId, messageToDelete.PopReceipt);

        // Assert - Try to receive again, should not get the same message ID
        var remainingMessages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 10);
        remainingMessages.Should().NotContain(m => m.MessageId == messageToDelete.MessageId);

        // Cleanup
        foreach (var msg in remainingMessages) {
            await _queueClient.DeleteMessageAsync(TestQueueName, msg.MessageId, msg.PopReceipt);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ClearMessagesAsync_ShouldDeleteAllMessages() {
        // Arrange
        await _queueClient!.SendMessageAsync(TestQueueName, "Message 1");
        await _queueClient.SendMessageAsync(TestQueueName, "Message 2");
        await _queueClient.SendMessageAsync(TestQueueName, "Message 3");

        // Act
        await _queueClient.ClearMessagesAsync(TestQueueName);

        // Assert - Queue should be empty
        var messages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 10);
        messages.Should().BeEmpty();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateMessageAsync_ShouldUpdateMessageContent() {
        // Arrange
        const string originalMessage = "Original message";
        const string updatedMessage = "Updated message";

        await _queueClient!.SendMessageAsync(TestQueueName, originalMessage);
        var messages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 1);
        var message = messages.First();

        // Act
        await _queueClient.UpdateMessageAsync(
            TestQueueName,
            message.MessageId,
            message.PopReceipt,
            updatedMessage,
            TimeSpan.FromSeconds(1),
            System.Threading.CancellationToken.None);

        // Assert - Peek to see updated content (after visibility timeout)
        await Task.Delay(1000); // Wait for visibility timeout
        var peekedMessages = await _queueClient.PeekMessagesAsync(TestQueueName, 10);
        peekedMessages.Should().Contain(m => m.MessageText == updatedMessage);

        // Cleanup
        var receivedMessages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 10);
        foreach (var msg in receivedMessages) {
            await _queueClient.DeleteMessageAsync(TestQueueName, msg.MessageId, msg.PopReceipt);
        }
    }
}
