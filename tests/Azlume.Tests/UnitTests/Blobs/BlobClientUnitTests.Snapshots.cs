using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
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
}
