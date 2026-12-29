using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task UploadBlobAsync_WithContentType_ShouldSetContentType() {
        // Arrange
        const string blobName = "test-content-type.json";
        const string content = "{\"test\": \"data\"}";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));

        try {
            // Act
            await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream, "application/json");

            // Assert
            var properties = await _blobClient.GetBlobPropertiesAsync(TestContainerName, blobName);
            properties.ContentType.Should().Be("application/json");
        }
        finally {
            // Cleanup
            await _blobClient!.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task SetAndGetBlobMetadata_ShouldWorkCorrectly() {
        // Arrange
        const string blobName = "metadata-test.txt";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Content with metadata"));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

        var metadata = new Dictionary<string, string>
        {
            { "Author", "John Doe" },
            { "Department", "IT" },
            { "Version", "1.0" }
        };

        try {
            // Act
            await _blobClient.SetBlobMetadataAsync(TestContainerName, blobName, metadata);
            var retrievedMetadata = await _blobClient.GetBlobMetadataAsync(TestContainerName, blobName);

            // Assert
            retrievedMetadata.Should().ContainKey("author"); // Azure lowercases keys
            retrievedMetadata.Should().ContainKey("department");
            retrievedMetadata.Should().ContainKey("version");
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task SetBlobContentTypeAsync_ShouldUpdateContentType() {
        // Arrange
        const string blobName = "content-type-test.txt";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("{}"));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

        try {
            // Act
            await _blobClient.SetBlobContentTypeAsync(TestContainerName, blobName, "application/json");

            // Assert
            var properties = await _blobClient.GetBlobPropertiesAsync(TestContainerName, blobName);
            properties.ContentType.Should().Be("application/json");
        }
        finally {
            // Cleanup
            await _blobClient.DeleteBlobAsync(TestContainerName, blobName);
        }
    }
}
