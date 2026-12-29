using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetBlobUrlAsync_ShouldReturnValidUrl() {
        // Arrange
        const string blobName = "url-test.txt";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Content"));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

        try {
            // Act
            var url = await _blobClient.GetBlobUrlAsync(TestContainerName, blobName);

            // Assert
            url.Should().NotBeNullOrEmpty();
            url.Should().Contain(TestContainerName);
            url.Should().Contain(blobName);
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetBlobUriAsync_ShouldReturnValidUri() {
        // Arrange
        const string blobName = "uri-test.txt";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Content"));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

        try {
            // Act
            var uri = await _blobClient.GetBlobUriAsync(TestContainerName, blobName);

            // Assert
            uri.Should().NotBeNull();
            uri.ToString().Should().Contain(TestContainerName);
            uri.ToString().Should().Contain(blobName);
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }
}
