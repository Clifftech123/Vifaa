using Azlume.Core.Domain.Models;
using Azlume.Queues;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class QueueClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ReceiveMessagesAsync_ShouldReturnMessages_WhenMessagesExist() {
        // Arrange
        const string message1 = "Message 1";
        const string message2 = "Message 2";
        await _queueClient!.SendMessageAsync(TestQueueName, message1);
        await _queueClient.SendMessageAsync(TestQueueName, message2);

        // Act
        var messages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 10);

        // Assert
        messages.Should().HaveCountGreaterOrEqualTo(2);
        messages.Should().Contain(m => m.MessageText == message1);
        messages.Should().Contain(m => m.MessageText == message2);

        // Cleanup
        foreach (var msg in messages) {
            await _queueClient.DeleteMessageAsync(TestQueueName, msg.MessageId, msg.PopReceipt);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ReceiveMessagesAsync_ShouldReturnEmpty_WhenNoMessages() {
        // Arrange
        const string emptyQueueName = "test-queue-empty";
        await _queueClient!.CreateQueueIfNotExistsAsync(emptyQueueName);

        try {
            // Act
            var messages = await _queueClient.ReceiveMessagesAsync(emptyQueueName, 10);

            // Assert
            messages.Should().BeEmpty();
        }
        finally {
            await _queueClient.DeleteQueueAsync(emptyQueueName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task PeekMessagesAsync_ShouldReturnMessages_WithoutDequeueing() {
        // Arrange
        const string message = "Peek test message";
        await _queueClient!.SendMessageAsync(TestQueueName, message);

        // Act
        var peekedMessages = await _queueClient.PeekMessagesAsync(TestQueueName, 10);

        // Assert
        peekedMessages.Should().ContainSingle(m => m.MessageText == message);

        // Verify message is still in queue
        var receivedMessages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 10);
        receivedMessages.Should().Contain(m => m.MessageText == message);

        // Cleanup
        foreach (var msg in receivedMessages) {
            await _queueClient.DeleteMessageAsync(TestQueueName, msg.MessageId, msg.PopReceipt);
        }
    }
}
