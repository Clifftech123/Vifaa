using Vifaa.Blobs.Models;
using FluentAssertions;
using Xunit;

namespace Vifaa.Blobs.Tests.Integration;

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

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateContainerIfNotExistsAsync_ShouldCreateNewContainer() {
        // Arrange
        const string containerName = "test-create-container";

        try {
            // Act
            var result = await _blobClient!.CreateContainerIfNotExistsAsync(containerName);

            // Assert
            result.Should().BeTrue();

            var exists = await _blobClient.ContainerExistsAsync(containerName);
            exists.Should().BeTrue();
        }
        finally {
            // Cleanup
            await _blobClient!.DeleteContainerAsync(containerName);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ListContainersAsync_ShouldReturnContainers() {
        // Act
        var containers = await _blobClient!.ListContainersAsync();

        // Assert
        containers.Should().Contain(TestContainerName);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ContainerExistsAsync_ShouldReturnTrue_WhenContainerExists() {
        // Act
        var exists = await _blobClient!.ContainerExistsAsync(TestContainerName);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ContainerExistsAsync_ShouldReturnFalse_WhenContainerDoesNotExist() {
        // Act
        var exists = await _blobClient!.ContainerExistsAsync("non-existent-container-12345");

        // Assert
        exists.Should().BeFalse();
    }
}
