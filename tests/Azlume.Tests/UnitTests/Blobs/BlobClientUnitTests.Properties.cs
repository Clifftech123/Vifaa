using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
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
}
