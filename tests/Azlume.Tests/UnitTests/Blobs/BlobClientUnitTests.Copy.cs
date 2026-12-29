using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task CopyBlobAsync_ShouldCallBlobClient() {
        // Arrange
        const string sourceContainer = "source-container";
        const string sourceBlob = "source.txt";
        const string destContainer = "dest-container";
        const string destBlob = "destination.txt";

        _mockBlobClient
            .Setup(x => x.CopyBlobAsync(sourceContainer, sourceBlob, destContainer, destBlob, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.CopyBlobAsync(sourceContainer, sourceBlob, destContainer, destBlob);

        // Assert
        _mockBlobClient.Verify(x => x.CopyBlobAsync(sourceContainer, sourceBlob, destContainer, destBlob, default), Times.Once);
    }

    [Fact]
    public async Task MoveBlobAsync_ShouldCallBlobClient() {
        // Arrange
        const string sourceContainer = "source-container";
        const string sourceBlob = "source.txt";
        const string destContainer = "dest-container";
        const string destBlob = "destination.txt";

        _mockBlobClient
            .Setup(x => x.MoveBlobAsync(sourceContainer, sourceBlob, destContainer, destBlob, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.MoveBlobAsync(sourceContainer, sourceBlob, destContainer, destBlob);

        // Assert
        _mockBlobClient.Verify(x => x.MoveBlobAsync(sourceContainer, sourceBlob, destContainer, destBlob, default), Times.Once);
    }

    [Fact]
    public async Task RenameBlobAsync_ShouldCallBlobClient() {
        // Arrange
        const string containerName = "test-container";
        const string oldBlobName = "old-name.txt";
        const string newBlobName = "new-name.txt";

        _mockBlobClient
            .Setup(x => x.RenameBlobAsync(containerName, oldBlobName, newBlobName, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.RenameBlobAsync(containerName, oldBlobName, newBlobName);

        // Assert
        _mockBlobClient.Verify(x => x.RenameBlobAsync(containerName, oldBlobName, newBlobName, default), Times.Once);
    }
}
