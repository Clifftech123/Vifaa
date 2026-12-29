using Vifaa.Blobs.Models;
using FluentAssertions;
using Xunit;

namespace Vifaa.Blobs.Tests.Integration;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task DownloadBlobAsync_ShouldDownloadCorrectContent() {
        // Arrange
        const string blobName = "test-download.txt";
        const string content = "Test content for download";
        using var uploadStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, uploadStream);

        try {
            // Act
            var downloadStream = await _blobClient.DownloadBlobAsync(TestContainerName, blobName);

            // Assert
            using var reader = new StreamReader(downloadStream);
            var downloadedContent = await reader.ReadToEndAsync();
            downloadedContent.Should().Be(content);
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task LocalDownloadPreservesExistingFileUnlessReplacing() {
        var folder = Directory.CreateTempSubdirectory();
        try {
            var path = Path.Combine(folder.FullName, "doc.txt");
            await File.WriteAllTextAsync(path, "original");
            await _blobClient!.UploadBlobAsync(TestContainerName, "doc", "new"u8.ToArray());
            await Assert.ThrowsAsync<IOException>(() => _blobClient.DownloadBlobToFileAsync(TestContainerName, "doc", path, false));
            Assert.Equal("original", await File.ReadAllTextAsync(path));
            await _blobClient.DownloadBlobToFileAsync(TestContainerName, "doc", path, true);
            Assert.Equal("new", await File.ReadAllTextAsync(path));
            Assert.Single(folder.GetFiles());
        }
        finally {
            folder.Delete(true);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DownloadBlobAsBytesAsync_ShouldDownloadCorrectBytes() {
        // Arrange
        const string blobName = "test-download-bytes.txt";
        var content = System.Text.Encoding.UTF8.GetBytes("Test content");
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, content);

        try {
            // Act
            var downloadedBytes = await _blobClient.DownloadBlobAsBytesAsync(TestContainerName, blobName);

            // Assert
            downloadedBytes.Should().BeEquivalentTo(content);
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }
}
