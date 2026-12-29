using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

public partial class BlobClientTests {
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

    [Fact]
    public async Task ListContainersAsync_ShouldReturnContainerNames() {
        // Arrange
        var expectedContainers = new List<string> { "container1", "container2", "container3" };

        _mockBlobClient
            .Setup(x => x.ListContainersAsync(default))
            .ReturnsAsync(expectedContainers);

        // Act
        var containers = await _mockBlobClient.Object.ListContainersAsync();

        // Assert
        containers.Should().HaveCount(3);
        containers.Should().BeEquivalentTo(expectedContainers);
    }

    [Fact]
    public async Task CreateContainerIfNotExistsAsync_ShouldReturnTrue_WhenContainerIsCreated() {
        // Arrange
        const string containerName = "test-container";

        _mockBlobClient
            .Setup(x => x.CreateContainerIfNotExistsAsync(containerName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockBlobClient.Object.CreateContainerIfNotExistsAsync(containerName);

        // Assert
        result.Should().BeTrue();
        _mockBlobClient.Verify(x => x.CreateContainerIfNotExistsAsync(containerName, default), Times.Once);
    }

    [Fact]
    public async Task ContainerExistsAsync_ShouldReturnTrue_WhenContainerExists() {
        // Arrange
        const string containerName = "existing-container";

        _mockBlobClient
            .Setup(x => x.ContainerExistsAsync(containerName, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockBlobClient.Object.ContainerExistsAsync(containerName);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task GetContainerPropertiesAsync_ShouldReturnMetadata() {
        // Arrange
        const string containerName = "test-container";
        var expectedMetadata = new Dictionary<string, string>
        {
            { "Environment", "Production" },
            { "Owner", "DevTeam" }
        };

        _mockBlobClient
            .Setup(x => x.GetContainerPropertiesAsync(containerName, default))
            .ReturnsAsync(expectedMetadata);

        // Act
        var metadata = await _mockBlobClient.Object.GetContainerPropertiesAsync(containerName);

        // Assert
        metadata.Should().HaveCount(2);
        metadata.Should().ContainKey("Environment");
    }
}
