using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteBlobAsync_ShouldRemoveBlob() {
        // Arrange
        const string blobName = "test-delete.txt";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Content to delete"));
        await _blobClient!.UploadBlobAsync(TestContainerName, blobName, stream);

        // Act
        var result = await _blobClient.DeleteBlobAsync(TestContainerName, blobName);

        // Assert
        result.Should().BeTrue();
        var exists = await _blobClient.BlobExistsAsync(TestContainerName, blobName);
        exists.Should().BeFalse();
    }
}
