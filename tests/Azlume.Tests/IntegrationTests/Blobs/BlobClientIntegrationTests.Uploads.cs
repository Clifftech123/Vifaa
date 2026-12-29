using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task UploadBlobAsync_FromStream_ShouldUploadSuccessfully() {
        // Arrange
        const string blobName = "test-upload-stream.txt";
        const string content = "Test content for integration test from stream";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));

        try {
            // Act
            await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

            // Assert
            var exists = await _blobClient.BlobExistsAsync(TestContainerName, blobName);
            exists.Should().BeTrue();
        }
        finally {
            // Cleanup
            await _blobClient!.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UploadBlobAsync_FromByteArray_ShouldUploadSuccessfully() {
        // Arrange
        const string blobName = "test-upload-bytes.txt";
        var content = System.Text.Encoding.UTF8.GetBytes("Test content from byte array");

        try {
            // Act
            await _blobClient!.UploadBlobAsync(TestContainerName, blobName, content);

            // Assert
            var exists = await _blobClient.BlobExistsAsync(TestContainerName, blobName);
            exists.Should().BeTrue();
        }
        finally {
            // Cleanup
            await _blobClient!.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateOnlyUploadPreservesExistingContent() {
        var name = $"create-only-{Guid.NewGuid():N}";
        byte[] first = [1, 2];
        byte[] second = [3, 4];
        await _blobClient!.UploadBlobAsync(TestContainerName, name, first, overwrite: false);
        var error = await Assert.ThrowsAsync<Azlume.Core.AzureStorageException>(() =>
            _blobClient.UploadBlobAsync(TestContainerName, name, second, "text/plain", overwrite: false));
        Assert.True(error.StatusCode is 409 or 412);
        Assert.Equal(first, await _blobClient.DownloadBlobAsBytesAsync(TestContainerName, name));
        await _blobClient.UploadBlobAsync(TestContainerName, name, second, overwrite: true);
        Assert.Equal(second, await _blobClient.DownloadBlobAsBytesAsync(TestContainerName, name));
    }
}
