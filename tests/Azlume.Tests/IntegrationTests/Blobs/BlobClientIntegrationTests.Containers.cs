using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
    [Fact]
    [Trait("Category", "Integration")]
    public async Task SetAndGetContainerMetadata_ShouldWorkCorrectly() {
        // Arrange
        var metadata = new Dictionary<string, string>
        {
            { "Environment", "Testing" },
            { "Owner", "IntegrationTests" }
        };

        // Act
        await _blobClient!.SetContainerMetadataAsync(TestContainerName, metadata);
        var retrievedMetadata = await _blobClient.GetContainerMetadataAsync(TestContainerName);

        // Assert
        retrievedMetadata.Should().ContainKey("environment"); // Note: Azure lowercases metadata keys
        retrievedMetadata.Should().ContainKey("owner");
    }
}
