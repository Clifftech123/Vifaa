using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task UploadBlobAsync_FromStream_ShouldCallBlobClient() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        using var stream = new MemoryStream();

        _mockBlobClient
            .Setup(x => x.UploadBlobAsync(containerName, blobName, stream, null, true, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.UploadBlobAsync(containerName, blobName, stream);

        // Assert
        _mockBlobClient.Verify(x => x.UploadBlobAsync(containerName, blobName, stream, null, true, default), Times.Once);
    }

    [Fact]
    public async Task UploadBlobAsync_FromByteArray_ShouldCallBlobClient() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var content = new byte[] { 1, 2, 3, 4, 5 };

        _mockBlobClient
            .Setup(x => x.UploadBlobAsync(containerName, blobName, content, null, true, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.UploadBlobAsync(containerName, blobName, content);

        // Assert
        _mockBlobClient.Verify(x => x.UploadBlobAsync(containerName, blobName, content, null, true, default), Times.Once);
    }

    [Fact]
    public async Task UploadBlobFromFileAsync_ShouldCallBlobClient() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        const string filePath = "C:\\test\\file.txt";

        _mockBlobClient
            .Setup(x => x.UploadBlobFromFileAsync(containerName, blobName, filePath, null, true, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockBlobClient.Object.UploadBlobFromFileAsync(containerName, blobName, filePath);

        // Assert
        _mockBlobClient.Verify(x => x.UploadBlobFromFileAsync(containerName, blobName, filePath, null, true, default), Times.Once);
    }
}
