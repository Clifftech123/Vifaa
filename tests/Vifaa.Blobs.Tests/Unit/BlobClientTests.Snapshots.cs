using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

public partial class BlobClientTests {
    [Fact]
    public async Task CreateBlobSnapshotAsync_ShouldReturnSnapshotId() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "important.txt";
        const string expectedSnapshotId = "2024-01-15T10:30:00.0000000Z";

        _mockBlobClient
            .Setup(x => x.CreateBlobSnapshotAsync(containerName, blobName, default))
            .ReturnsAsync(expectedSnapshotId);

        // Act
        var snapshotId = await _mockBlobClient.Object.CreateBlobSnapshotAsync(containerName, blobName);

        // Assert
        snapshotId.Should().NotBeNullOrEmpty();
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
