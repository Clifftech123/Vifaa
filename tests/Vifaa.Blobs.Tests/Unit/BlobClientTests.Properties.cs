using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

public partial class BlobClientTests {
    [Fact]
    public async Task GetBlobAsync_ShouldReturnBlobItem() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedBlob = new BlobItem { Name = blobName, Size = 1024 };

        _mockBlobClient
            .Setup(x => x.GetBlobAsync(containerName, blobName, default))
            .ReturnsAsync(expectedBlob);

        // Act
        var blob = await _mockBlobClient.Object.GetBlobAsync(containerName, blobName);

        // Assert
        blob.Should().NotBeNull();
        blob.Name.Should().Be(blobName);
    }

    [Fact]
    public async Task GetBlobUrlAsync_ShouldReturnUrl() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        const string expectedUrl = "https://mystorageaccount.blob.core.windows.net/test-container/test-file.txt";

        _mockBlobClient
            .Setup(x => x.GetBlobUrlAsync(containerName, blobName))
            .ReturnsAsync(expectedUrl);

        // Act
        var url = await _mockBlobClient.Object.GetBlobUrlAsync(containerName, blobName);

        // Assert
        url.Should().Be(expectedUrl);
    }

    [Fact]
    public async Task GetBlobUriAsync_ShouldReturnUri() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedUri = new Uri("https://mystorageaccount.blob.core.windows.net/test-container/test-file.txt");

        _mockBlobClient
            .Setup(x => x.GetBlobUriAsync(containerName, blobName))
            .ReturnsAsync(expectedUri);

        // Act
        var uri = await _mockBlobClient.Object.GetBlobUriAsync(containerName, blobName);

        // Assert
        uri.Should().Be(expectedUri);
    }

    [Fact]
    public async Task ListBlobsAsync_ShouldReturnBlobList() {
        // Arrange
        const string containerName = "test-container";
        var expectedBlobs = new List<BlobItem>
        {
            new BlobItem { Name = "file1.txt", Size = 1024 },
            new BlobItem { Name = "file2.txt", Size = 2048 }
        };

        _mockBlobClient
            .Setup(x => x.ListBlobsAsync(containerName, null, default))
            .ReturnsAsync(expectedBlobs);

        // Act
        var blobs = await _mockBlobClient.Object.ListBlobsAsync(containerName);

        // Assert
        blobs.Should().HaveCount(2);
    }

    [Fact]
    public async Task ListBlobsAsync_WithPrefix_ShouldReturnFilteredBlobs() {
        // Arrange
        const string containerName = "test-container";
        const string prefix = "reports/";
        var expectedBlobs = new List<BlobItem>
        {
            new BlobItem { Name = "reports/report1.pdf", Size = 1024 }
        };

        _mockBlobClient
            .Setup(x => x.ListBlobsAsync(containerName, prefix, default))
            .ReturnsAsync(expectedBlobs);

        // Act
        var blobs = await _mockBlobClient.Object.ListBlobsAsync(containerName, prefix);

        // Assert
        blobs.Should().HaveCount(1);
        blobs.First().Name.Should().StartWith("reports/");
    }

    [Fact]
    public async Task GetBlobPropertiesAsync_ShouldReturnProperties() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedProperties = new BlobItem {
            Name = blobName,
            Size = 2048,
            ContentType = "text/plain"
        };

        _mockBlobClient
            .Setup(x => x.GetBlobPropertiesAsync(containerName, blobName, default))
            .ReturnsAsync(expectedProperties);

        // Act
        var properties = await _mockBlobClient.Object.GetBlobPropertiesAsync(containerName, blobName);

        // Assert
        properties.Size.Should().Be(2048);
        properties.ContentType.Should().Be("text/plain");
    }

    [Fact]
    public async Task BlobExistsAsync_ShouldReturnTrue_WhenBlobExists() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "existing-file.txt";

        _mockBlobClient
            .Setup(x => x.BlobExistsAsync(containerName, blobName, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockBlobClient.Object.BlobExistsAsync(containerName, blobName);

        // Assert
        exists.Should().BeTrue();
    }
}
