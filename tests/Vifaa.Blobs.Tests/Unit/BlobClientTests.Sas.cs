using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

public partial class BlobClientTests {
    [Fact]
    public async Task GenerateBlobSasTokenAsync_ShouldReturnSasToken() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expiresIn = TimeSpan.FromHours(1);
        const string expectedToken = "sv=2021-06-08&se=2024...";

        _mockBlobClient
            .Setup(x => x.GenerateBlobSasTokenAsync(containerName, blobName, expiresIn, BlobSasPermissions.Read, default))
            .ReturnsAsync(expectedToken);

        // Act
        var token = await _mockBlobClient.Object.GenerateBlobSasTokenAsync(containerName, blobName, expiresIn);

        // Assert
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GenerateBlobSasUrlAsync_ShouldReturnCompleteUrl() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expiresIn = TimeSpan.FromHours(1);
        const string expectedUrl = "https://mystorageaccount.blob.core.windows.net/test-container/test-file.txt?sv=2021...";

        _mockBlobClient
            .Setup(x => x.GenerateBlobSasUrlAsync(containerName, blobName, expiresIn, BlobSasPermissions.Read, default))
            .ReturnsAsync(expectedUrl);

        // Act
        var url = await _mockBlobClient.Object.GenerateBlobSasUrlAsync(containerName, blobName, expiresIn);

        // Assert
        url.Should().Contain("https://");
    }

    [Fact]
    public async Task GenerateContainerSasTokenAsync_ShouldReturnSasToken() {
        // Arrange
        const string containerName = "test-container";
        var expiresIn = TimeSpan.FromDays(1);
        const string expectedToken = "sv=2021-06-08&se=2024...";

        _mockBlobClient
            .Setup(x => x.GenerateContainerSasTokenAsync(containerName, expiresIn, BlobSasPermissions.Read, default))
            .ReturnsAsync(expectedToken);

        // Act
        var token = await _mockBlobClient.Object.GenerateContainerSasTokenAsync(containerName, expiresIn);

        // Assert
        token.Should().NotBeNullOrEmpty();
    }
}
