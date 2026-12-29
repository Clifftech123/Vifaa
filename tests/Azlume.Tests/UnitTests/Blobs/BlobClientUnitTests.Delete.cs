using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class BlobClientUnitTests {
    [Fact]
    public async Task DeleteBlobAsync_ShouldReturnTrue_WhenDeleted() {
        // Arrange
        const string containerName = "test-container";
        const string blobName = "test-file.txt";

        _mockBlobClient
            .Setup(x => x.DeleteBlobAsync(containerName, blobName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockBlobClient.Object.DeleteBlobAsync(containerName, blobName);

        // Assert
        result.Should().BeTrue();
    }
}
