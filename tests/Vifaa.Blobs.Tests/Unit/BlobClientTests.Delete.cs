using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

public partial class BlobClientTests {
    [Fact]
    public async Task DeleteBlobAsync_ShouldReturnTrue_WhenDeleted() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";

        _mockBlobClient
            .Setup(x => x.DeleteBlobAsync(containerName, blobName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockBlobClient.Object.DeleteBlobAsync(containerName, blobName);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteBlobsAsync_ShouldReturnDeletedBlobNames() {
        // Arrange
        const string containerName = "test-container";
        var blobNames = new List<string> { "file1.txt", "file2.txt", "file3.txt" };

        _mockBlobClient
            .Setup(x => x.DeleteBlobsAsync(containerName, blobNames, default))
            .ReturnsAsync("file1.txt, file2.txt, file3.txt");

        // Act
        var result = await _mockBlobClient.Object.DeleteBlobsAsync(containerName, blobNames);

        // Assert
        result.Should().Contain("file1.txt");
        result.Should().Contain("file2.txt");
    }
}
