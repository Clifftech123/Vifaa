using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task DownloadBlobAsync_ShouldReturnStream() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedStream = new MemoryStream();

        _mockBlobClient
            .Setup(x => x.DownloadBlobAsync(containerName, blobName, default))
            .ReturnsAsync(expectedStream);

        // Act
        var stream = await _mockBlobClient.Object.DownloadBlobAsync(containerName, blobName);

        // Assert
        stream.Should().NotBeNull();
    }

    [Fact]
    public async Task DownloadBlobToFileAsync_ShouldCallBlobClient() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        const string filePath = "C:\\downloads\\file.txt";

        _mockBlobClient
            .Setup(x => x.DownloadBlobToFileAsync(containerName, blobName, filePath, true, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.DownloadBlobToFileAsync(containerName, blobName, filePath);

        // Assert
        _mockBlobClient.Verify(x => x.DownloadBlobToFileAsync(containerName, blobName, filePath, true, default), Times.Once);
    }
}
