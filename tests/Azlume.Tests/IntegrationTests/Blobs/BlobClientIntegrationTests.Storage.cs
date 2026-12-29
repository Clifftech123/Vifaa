using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

public partial class BlobClientIntegrationTests {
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
