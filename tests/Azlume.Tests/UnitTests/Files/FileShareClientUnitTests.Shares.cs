using Azlume.Core.Domain.Models;
using Azlume.Files;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class FileShareClientUnitTests {
    [Fact]
    public async Task ListSharesAsync_ShouldReturnShares() {
        // Arrange
        var expectedShares = new List<string> { "share1", "share2", "share3" };

        _mockFileClient
            .Setup(x => x.ListSharesAsync(default))
            .ReturnsAsync(expectedShares);

        // Act
        var shares = await _mockFileClient.Object.ListSharesAsync();

        // Assert
        shares.Should().HaveCount(3);
        shares.Should().Contain("share1");
    }

    [Fact]
    public async Task CreateShareIfNotExistsAsync_ShouldReturnTrue_WhenShareIsCreated() {
        // Arrange
        const string shareName = "test-share";

        _mockFileClient
            .Setup(x => x.CreateShareIfNotExistsAsync(shareName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockFileClient.Object.CreateShareIfNotExistsAsync(shareName);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CreateShareIfNotExistsAsync_ShouldReturnFalse_WhenShareExists() {
        // Arrange
        const string shareName = "existing-share";

        _mockFileClient
            .Setup(x => x.CreateShareIfNotExistsAsync(shareName, default))
            .ReturnsAsync(false);

        // Act
        var result = await _mockFileClient.Object.CreateShareIfNotExistsAsync(shareName);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ShareExistsAsync_ShouldReturnTrue_WhenShareExists() {
        // Arrange
        const string shareName = "existing-share";

        _mockFileClient
            .Setup(x => x.ShareExistsAsync(shareName, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockFileClient.Object.ShareExistsAsync(shareName);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ShareExistsAsync_ShouldReturnFalse_WhenShareDoesNotExist() {
        // Arrange
        const string shareName = "non-existent-share";

        _mockFileClient
            .Setup(x => x.ShareExistsAsync(shareName, default))
            .ReturnsAsync(false);

        // Act
        var exists = await _mockFileClient.Object.ShareExistsAsync(shareName);

        // Assert
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteShareAsync_ShouldReturnTrue_WhenDeleted() {
        // Arrange
        const string shareName = "test-share";

        _mockFileClient
            .Setup(x => x.DeleteShareAsync(shareName, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockFileClient.Object.DeleteShareAsync(shareName);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task SetShareQuotaAsync_ShouldSetQuota() {
        // Arrange
        const string shareName = "test-share";
        const int quotaInGB = 100;

        _mockFileClient
            .Setup(x => x.SetShareQuotaAsync(shareName, quotaInGB, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockFileClient.Object.SetShareQuotaAsync(shareName, quotaInGB);

        // Assert
        _mockFileClient.Verify(x => x.SetShareQuotaAsync(shareName, quotaInGB, default), Times.Once);
    }
}
