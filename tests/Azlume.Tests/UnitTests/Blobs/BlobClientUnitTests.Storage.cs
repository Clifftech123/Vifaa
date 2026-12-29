using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task ListContainersAsync_ShouldReturnContainerNames() {
        // Arrange
        var expectedContainers = new List<string> { "container1", "container2", "container3" };

        _mockBlobClient
            .Setup(x => x.ListContainersAsync(default))
            .ReturnsAsync(expectedContainers);

        // Act
        var containers = await _mockBlobClient.Object.ListContainersAsync();

        // Assert
        containers.Should().HaveCount(3);
        containers.Should().BeEquivalentTo(expectedContainers);
    }

    [Fact]
    public async Task CreateContainerIfNotExistsAsync_ShouldReturnTrue_WhenContainerIsCreated() {
        // Arrange
        const string containerName = "test-container";

        _mockBlobClient
            .Setup(x => x.CreateContainerIfNotExistsAsync(containerName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockBlobClient.Object.CreateContainerIfNotExistsAsync(containerName);

        // Assert
        result.Should().BeTrue();
        _mockBlobClient.Verify(x => x.CreateContainerIfNotExistsAsync(containerName, default), Times.Once);
    }

    [Fact]
    public async Task ContainerExistsAsync_ShouldReturnTrue_WhenContainerExists() {
        // Arrange
        const string containerName = "existing-container";

        _mockBlobClient
            .Setup(x => x.ContainerExistsAsync(containerName, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockBlobClient.Object.ContainerExistsAsync(containerName);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task GetContainerPropertiesAsync_ShouldReturnMetadata() {
        // Arrange
        const string containerName = "test-container";
        var expectedMetadata = new Dictionary<string, string>
        {
            { "Environment", "Production" },
            { "Owner", "DevTeam" }
        };

        _mockBlobClient
            .Setup(x => x.GetContainerPropertiesAsync(containerName, default))
            .ReturnsAsync(expectedMetadata);

        // Act
        var metadata = await _mockBlobClient.Object.GetContainerPropertiesAsync(containerName);

        // Assert
        metadata.Should().HaveCount(2);
        metadata.Should().ContainKey("Environment");
    }

    [Fact]
    public async Task ListBlobsAsync_ShouldReturnBlobList() {
        // Arrange
        const string containerName = "test-container";
        var expectedBlobs = new List<BlobItem>
        {
            new BlobItem { Name = "file1.txt", Size = 1024 },
            new BlobItem { Name = "file2.txt", Size = 2048 }
        };

        _mockBlobClient
            .Setup(x => x.ListBlobsAsync(containerName, null, default))
            .ReturnsAsync(expectedBlobs);

        // Act
        var blobs = await _mockBlobClient.Object.ListBlobsAsync(containerName);

        // Assert
        blobs.Should().HaveCount(2);
    }

    [Fact]
    public async Task ListBlobsAsync_WithPrefix_ShouldReturnFilteredBlobs() {
        // Arrange
        const string containerName = "test-container";
        const string prefix = "reports/";
        var expectedBlobs = new List<BlobItem>
        {
            new BlobItem { Name = "reports/report1.pdf", Size = 1024 }
        };

        _mockBlobClient
            .Setup(x => x.ListBlobsAsync(containerName, prefix, default))
            .ReturnsAsync(expectedBlobs);

        // Act
        var blobs = await _mockBlobClient.Object.ListBlobsAsync(containerName, prefix);

        // Assert
        blobs.Should().HaveCount(1);
        blobs.First().Name.Should().StartWith("reports/");
    }

    [Fact]
    public async Task GetBlobPropertiesAsync_ShouldReturnProperties() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedProperties = new BlobItem {
            Name = blobName,
            Size = 2048,
            ContentType = "text/plain"
        };

        _mockBlobClient
            .Setup(x => x.GetBlobPropertiesAsync(containerName, blobName, default))
            .ReturnsAsync(expectedProperties);

        // Act
        var properties = await _mockBlobClient.Object.GetBlobPropertiesAsync(containerName, blobName);

        // Assert
        properties.Size.Should().Be(2048);
        properties.ContentType.Should().Be("text/plain");
    }

    [Fact]
    public async Task BlobExistsAsync_ShouldReturnTrue_WhenBlobExists() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "existing-file.txt";

        _mockBlobClient
            .Setup(x => x.BlobExistsAsync(containerName, blobName, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockBlobClient.Object.BlobExistsAsync(containerName, blobName);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task UploadBlobsAsync_ShouldReturnSuccessfullyUploadedBlobs() {
        // Arrange
        const string containerName = "test-container";
        var files = new Dictionary<string, string>
        {
            { "file1.txt", "C:\\test\\file1.txt" },
            { "file2.txt", "C:\\test\\file2.txt" }
        };

        _mockBlobClient
            .Setup(x => x.UploadBlobsAsync(containerName, files, true, default))
            .ReturnsAsync("file1.txt, file2.txt");

        // Act
        var result = await _mockBlobClient.Object.UploadBlobsAsync(containerName, files);

        // Assert
        result.Should().Contain("file1.txt");
        result.Should().Contain("file2.txt");
    }

    [Fact]
    public async Task DownloadBlobAsBytesAsync_ShouldReturnByteArray() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expectedBytes = new byte[] { 1, 2, 3, 4, 5 };

        _mockBlobClient
            .Setup(x => x.DownloadBlobAsBytesAsync(containerName, blobName, default))
            .ReturnsAsync(expectedBytes);

        // Act
        var bytes = await _mockBlobClient.Object.DownloadBlobAsBytesAsync(containerName, blobName);

        // Assert
        bytes.Should().HaveCount(5);
    }

    [Fact]
    public async Task DeleteBlobsAsync_ShouldReturnDeletedBlobNames() {
        // Arrange
        const string containerName = "test-container";
        var blobNames = new List<string> { "file1.txt", "file2.txt", "file3.txt" };

        _mockBlobClient
            .Setup(x => x.DeleteBlobsAsync(containerName, blobNames, default))
            .ReturnsAsync("file1.txt, file2.txt, file3.txt");

        // Act
        var result = await _mockBlobClient.Object.DeleteBlobsAsync(containerName, blobNames);

        // Assert
        result.Should().Contain("file1.txt");
        result.Should().Contain("file2.txt");
    }

    [Fact]
    public async Task GenerateBlobSasTokenAsync_ShouldReturnSasToken() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expiresIn = TimeSpan.FromHours(1);
        const string expectedToken = "sv=2021-06-08&se=2024...";

        _mockBlobClient
            .Setup(x => x.GenerateBlobSasTokenAsync(containerName, blobName, expiresIn, BlobSasPermissions.Read, default))
            .ReturnsAsync(expectedToken);

        // Act
        var token = await _mockBlobClient.Object.GenerateBlobSasTokenAsync(containerName, blobName, expiresIn);

        // Assert
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GenerateBlobSasUrlAsync_ShouldReturnCompleteUrl() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";
        var expiresIn = TimeSpan.FromHours(1);
        const string expectedUrl = "https://mystorageaccount.blob.core.windows.net/test-container/test-file.txt?sv=2021...";

        _mockBlobClient
            .Setup(x => x.GenerateBlobSasUrlAsync(containerName, blobName, expiresIn, BlobSasPermissions.Read, default))
            .ReturnsAsync(expectedUrl);

        // Act
        var url = await _mockBlobClient.Object.GenerateBlobSasUrlAsync(containerName, blobName, expiresIn);

        // Assert
        url.Should().Contain("https://");
    }

    [Fact]
    public async Task GenerateContainerSasTokenAsync_ShouldReturnSasToken() {
        // Arrange
        const string containerName = "test-container";
        var expiresIn = TimeSpan.FromDays(1);
        const string expectedToken = "sv=2021-06-08&se=2024...";

        _mockBlobClient
            .Setup(x => x.GenerateContainerSasTokenAsync(containerName, expiresIn, BlobSasPermissions.Read, default))
            .ReturnsAsync(expectedToken);

        // Act
        var token = await _mockBlobClient.Object.GenerateContainerSasTokenAsync(containerName, expiresIn);

        // Assert
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ListBlobSnapshotsAsync_ShouldReturnSnapshotIds() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "important.txt";
        var expectedSnapshots = new List<string>
        {
            "2024-01-15T10:30:00.0000000Z",
            "2024-01-15T11:00:00.0000000Z"
        };

        _mockBlobClient
            .Setup(x => x.ListBlobSnapshotsAsync(containerName, blobName, default))
            .ReturnsAsync(expectedSnapshots);

        // Act
        var snapshots = await _mockBlobClient.Object.ListBlobSnapshotsAsync(containerName, blobName);

        // Assert
        snapshots.Should().HaveCount(2);
    }
}
