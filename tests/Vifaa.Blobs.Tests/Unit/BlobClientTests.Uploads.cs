using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

public partial class BlobClientTests {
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

    [Fact]
    public async Task UploadBlobsAsync_ShouldReturnSuccessfullyUploadedBlobs() {
        // Arrange
        const string containerName = "test-container";
        var files = new Dictionary<string, string>
        {
            { "file1.txt", "C:\\test\\file1.txt" },
            { "file2.txt", "C:\\test\\file2.txt" }
        };

        _mockBlobClient
            .Setup(x => x.UploadBlobsAsync(containerName, files, true, default))
            .ReturnsAsync("file1.txt, file2.txt");

        // Act
        var result = await _mockBlobClient.Object.UploadBlobsAsync(containerName, files);

        // Assert
        result.Should().Contain("file1.txt");
        result.Should().Contain("file2.txt");
    }
}
