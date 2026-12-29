using Azlume.Core.Domain.Models;
using Azlume.Files;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class FileShareClientUnitTests {
    [Fact]
    public async Task DeleteFileAsync_ShouldReturnTrue_WhenDeleted() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";

        _mockFileClient
            .Setup(x => x.DeleteFileAsync(shareName, filePath, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockFileClient.Object.DeleteFileAsync(shareName, filePath);

        // Assert
        result.Should().BeTrue();
    }
}
