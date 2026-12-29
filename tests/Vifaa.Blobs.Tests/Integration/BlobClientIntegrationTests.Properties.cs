using Vifaa.Blobs.Models;
using FluentAssertions;
using Xunit;

namespace Vifaa.Blobs.Tests.Integration;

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

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ListBlobsAsync_ShouldReturnUploadedBlobs() {
        // Arrange
        var blobNames = new[] { "blob1.txt", "blob2.txt", "blob3.txt" };
        foreach (var blobName in blobNames) {
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes($"Content of {blobName}"));
            await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);
        }

        try {
            // Act
            var blobs = await _blobClient!.ListBlobsAsync(TestContainerName);

            // Assert
            var blobList = blobs.ToList();
            blobList.Should().HaveCountGreaterOrEqualTo(3);
            blobList.Select(b => b.Name).Should().Contain(blobNames);
        }
        finally {
            // Cleanup
            foreach (var blobName in blobNames) {
                await _blobClient!.DeleteBlobAsync(TestContainerName, blobName);
            }
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ListBlobsAsync_WithPrefix_ShouldReturnFilteredBlobs() {
        // Arrange
        var blobNames = new[] { "reports/report1.pdf", "reports/report2.pdf", "data/data.csv" };
        foreach (var blobName in blobNames) {
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes($"Content of {blobName}"));
            await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);
        }

        try {
            // Act
            var blobs = await _blobClient!.ListBlobsAsync(TestContainerName, "reports/");

            // Assert
            var blobList = blobs.ToList();
            blobList.Should().HaveCountGreaterOrEqualTo(2);
            blobList.Should().OnlyContain(b => b.Name.StartsWith("reports/"));
        }
        finally {
            // Cleanup
            foreach (var blobName in blobNames) {
                await _blobClient!.DeleteBlobAsync(TestContainerName, blobName);
            }
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetBlobPropertiesAsync_ShouldReturnCorrectProperties() {
        // Arrange
        const string blobName = "properties-test.txt";
        const string content = "Content for properties test";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream, "text/plain");

        try {
            // Act
            var properties = await _blobClient.GetBlobPropertiesAsync(TestContainerName, blobName);

            // Assert
            properties.Should().NotBeNull();
            properties.Name.Should().Be(blobName);
            properties.Size.Should().Be(content.Length);
            properties.ContentType.Should().Be("text/plain");
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task BlobExistsAsync_ShouldReturnTrue_WhenBlobExists() {
        // Arrange
        const string blobName = "exists-test.txt";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Content"));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

        try {
            // Act
            var exists = await _blobClient.BlobExistsAsync(TestContainerName, blobName);

            // Assert
            exists.Should().BeTrue();
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }
}
