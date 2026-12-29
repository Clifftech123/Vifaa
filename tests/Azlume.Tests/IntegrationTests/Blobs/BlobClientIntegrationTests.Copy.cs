using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task CopyBlobAsync_ShouldCreateCopyOfBlob() {
        // Arrange
        const string sourceBlobName = "source-blob.txt";
        const string destBlobName = "dest-blob.txt";
        const string content = "Content to copy";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        await _blobClient!.UploadBlobAsync(TestContainerName, sourceBlobName, stream);

        try {
            // Act
            await _blobClient.CopyBlobAsync(TestContainerName, sourceBlobName, TestContainerName, destBlobName);

            // Assert
            var destExists = await _blobClient.BlobExistsAsync(TestContainerName, destBlobName);
            destExists.Should().BeTrue();

            var destStream = await _blobClient.DownloadBlobAsync(TestContainerName, destBlobName);
            using var reader = new StreamReader(destStream);
            var destContent = await reader.ReadToEndAsync();
            destContent.Should().Be(content);
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, sourceBlobName);
            await _blobClient.DeleteBlobAsync(TestContainerName, destBlobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task MoveBlobAsync_ShouldMoveBlob() {
        // Arrange
        const string sourceBlobName = "move-source.txt";
        const string destBlobName = "move-dest.txt";
        const string content = "Content to move";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        await _blobClient!.UploadBlobAsync(TestContainerName, sourceBlobName, stream);

        try {
            // Act
            await _blobClient.MoveBlobAsync(TestContainerName, sourceBlobName, TestContainerName, destBlobName);

            // Assert
            var sourceExists = await _blobClient.BlobExistsAsync(TestContainerName, sourceBlobName);
            sourceExists.Should().BeFalse(); // Source should be deleted

            var destExists = await _blobClient.BlobExistsAsync(TestContainerName, destBlobName);
            destExists.Should().BeTrue(); // Destination should exist
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, destBlobName);
        }
    }
}
