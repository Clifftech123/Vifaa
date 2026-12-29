using Azlume.Core.Domain.Models;
using Azlume.Queues;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class QueueClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateQueueIfNotExistsAsync_ShouldCreateQueue_WhenQueueDoesNotExist() {
        // Arrange
        const string queueName = "test-queue-create";

        try {
            // Act
            var result = await _queueClient!.CreateQueueIfNotExistsAsync(queueName);

            // Assert
            result.Should().BeTrue();

            var exists = await _queueClient.QueueExistsAsync(queueName);
            exists.Should().BeTrue();
        }
        finally {
            // Cleanup
            await _queueClient!.DeleteQueueAsync(queueName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateQueueIfNotExistsAsync_ShouldReturnFalse_WhenQueueAlreadyExists() {
        // Act
        var result = await _queueClient!.CreateQueueIfNotExistsAsync(TestQueueName);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task QueueExistsAsync_ShouldReturnTrue_WhenQueueExists() {
        // Act
        var exists = await _queueClient!.QueueExistsAsync(TestQueueName);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task QueueExistsAsync_ShouldReturnFalse_WhenQueueDoesNotExist() {
        // Act
        var exists = await _queueClient!.QueueExistsAsync("non-existent-queue");

        // Assert
        exists.Should().BeFalse();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteQueueAsync_ShouldDeleteQueue_WhenQueueExists() {
        // Arrange
        const string queueName = "test-queue-delete";
        await _queueClient!.CreateQueueIfNotExistsAsync(queueName);

        // Act
        var result = await _queueClient.DeleteQueueAsync(queueName);

        // Assert
        result.Should().BeTrue();

        var exists = await _queueClient.QueueExistsAsync(queueName);
        exists.Should().BeFalse();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetMessageCountAsync_ShouldReturnCorrectCount() {
        // Arrange
        const string queueName = "test-queue-count";
        await _queueClient!.CreateQueueIfNotExistsAsync(queueName);

        try {
            // Clear queue first
            await _queueClient.ClearMessagesAsync(queueName);

            // Add known number of messages
            await _queueClient.SendMessageAsync(queueName, "Message 1");
            await _queueClient.SendMessageAsync(queueName, "Message 2");
            await _queueClient.SendMessageAsync(queueName, "Message 3");

            // Act
            var count = await _queueClient.GetMessageCountAsync(queueName);

            // Assert
            count.Should().Be(3);
        }
        finally {
            await _queueClient!.DeleteQueueAsync(queueName);
        }
    }
}
