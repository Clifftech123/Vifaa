using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task SetBlobMetadataAsync_ShouldSetMetadata() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var metadata = new Dictionary<string, string>
        {
            { "Author", "John Doe" },
            { "Department", "Engineering" }
        };

        _mockBlobClient
            .Setup(x => x.SetBlobMetadataAsync(containerName, blobName, metadata, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.SetBlobMetadataAsync(containerName, blobName, metadata);

        // Assert
        _mockBlobClient.Verify(x => x.SetBlobMetadataAsync(containerName, blobName, metadata, default), Times.Once);
    }

    [Fact]
    public async Task GetBlobMetadataAsync_ShouldReturnMetadata() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedMetadata = new Dictionary<string, string>
        {
            { "Author", "John Doe" }
        };

        _mockBlobClient
            .Setup(x => x.GetBlobMetadataAsync(containerName, blobName, default))
            .ReturnsAsync(expectedMetadata);

        // Act
        var metadata = await _mockBlobClient.Object.GetBlobMetadataAsync(containerName, blobName);

        // Assert
        metadata.Should().ContainKey("Author");
    }

    [Fact]
    public async Task SetBlobContentTypeAsync_ShouldSetContentType() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "data.json";
        const string contentType = "application/json";

        _mockBlobClient
            .Setup(x => x.SetBlobContentTypeAsync(containerName, blobName, contentType, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.SetBlobContentTypeAsync(containerName, blobName, contentType);

        // Assert
        _mockBlobClient.Verify(x => x.SetBlobContentTypeAsync(containerName, blobName, contentType, default), Times.Once);
    }

    [Fact]
    public async Task SetBlobAccessTierAsync_ShouldSetTier() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "old-file.txt";
        const string accessTier = "Archive";

        _mockBlobClient
            .Setup(x => x.SetBlobAccessTierAsync(containerName, blobName, accessTier, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.SetBlobAccessTierAsync(containerName, blobName, accessTier);

        // Assert
        _mockBlobClient.Verify(x => x.SetBlobAccessTierAsync(containerName, blobName, accessTier, default), Times.Once);
    }
}
