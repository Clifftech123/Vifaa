using Azlume.Core.Domain.Models;
using Azlume.Queues;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class QueueClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task SendMessageAsync_ShouldSendMessage_Successfully() {
        // Arrange
        const string message = "Test message for integration test";

        // Act
        await _queueClient!.SendMessageAsync(TestQueueName, message);

        // Assert - Message should be retrievable
        var messages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 1);
        messages.Should().ContainSingle();
        messages.First().MessageText.Should().Be(message);

        // Cleanup
        await _queueClient.DeleteMessageAsync(TestQueueName, messages.First().MessageId, messages.First().PopReceipt);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task SendMessageAsync_WithVisibilityTimeout_ShouldDelayMessageVisibility() {
        // Arrange
        const string message = "Delayed message";
        var visibilityTimeout = TimeSpan.FromSeconds(5);

        // Act
        await _queueClient!.SendMessageAsync(TestQueueName, message, visibilityTimeout);

        // Assert - Message should not be immediately visible
        var messages = await _queueClient.ReceiveMessagesAsync(TestQueueName, 1);
        messages.Should().BeEmpty();
    }
}
