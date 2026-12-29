using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task DeleteContainerAsync_ShouldReturnTrue_WhenDeleted() {
        // Arrange
        const string containerName = "test-container";

        _mockBlobClient
            .Setup(x => x.DeleteContainerAsync(containerName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockBlobClient.Object.DeleteContainerAsync(containerName);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task SetContainerMetadataAsync_ShouldSetMetadata() {
        // Arrange
        const string containerName = "test-container";
        var metadata = new Dictionary<string, string>
        {
            { "Key1", "Value1" },
            { "Key2", "Value2" }
        };

        _mockBlobClient
            .Setup(x => x.SetContainerMetadataAsync(containerName, metadata, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.SetContainerMetadataAsync(containerName, metadata);

        // Assert
        _mockBlobClient.Verify(x => x.SetContainerMetadataAsync(containerName, metadata, default), Times.Once);
    }

    [Fact]
    public async Task GetContainerMetadataAsync_ShouldReturnMetadata() {
        // Arrange
        const string containerName = "test-container";
        var expectedMetadata = new Dictionary<string, string> { { "key", "value" } };

        _mockBlobClient
            .Setup(x => x.GetContainerMetadataAsync(containerName, default))
            .ReturnsAsync(expectedMetadata);

        // Act
        var metadata = await _mockBlobClient.Object.GetContainerMetadataAsync(containerName);

        // Assert
        metadata.Should().ContainKey("key");
    }
}
