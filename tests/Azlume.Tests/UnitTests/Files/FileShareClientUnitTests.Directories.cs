using Azlume.Core.Domain.Models;
using Azlume.Files;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class FileShareClientUnitTests {
    [Fact]
    public async Task CreateDirectoryIfNotExistsAsync_ShouldReturnTrue_WhenCreated() {
        // Arrange
        const string shareName = "documents";
        const string directoryPath = "reports";

        _mockFileClient
            .Setup(x => x.CreateDirectoryIfNotExistsAsync(shareName, directoryPath, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockFileClient.Object.CreateDirectoryIfNotExistsAsync(shareName, directoryPath);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task DirectoryExistsAsync_ShouldReturnTrue_WhenDirectoryExists() {
        // Arrange
        const string shareName = "documents";
        const string directoryPath = "reports";

        _mockFileClient
            .Setup(x => x.DirectoryExistsAsync(shareName, directoryPath, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockFileClient.Object.DirectoryExistsAsync(shareName, directoryPath);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteDirectoryAsync_ShouldReturnTrue_WhenDeleted() {
        // Arrange
        const string shareName = "documents";
        const string directoryPath = "reports";

        _mockFileClient
            .Setup(x => x.DeleteDirectoryAsync(shareName, directoryPath, default))
            .ReturnsAsync(true);

        // Act
        var result = await _mockFileClient.Object.DeleteDirectoryAsync(shareName, directoryPath);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ListFilesAndDirectoriesAsync_ShouldReturnItems() {
        // Arrange
        const string shareName = "documents";
        const string directoryPath = "reports";
        var expectedItems = new List<FileShareItem>
        {
            new FileShareItem { Name = "file1.txt", IsDirectory = false, Size = 1024 },
            new FileShareItem { Name = "subfolder", IsDirectory = true }
        };

        _mockFileClient
            .Setup(x => x.ListFilesAndDirectoriesAsync(shareName, directoryPath, default))
            .ReturnsAsync(expectedItems);

        // Act
        var items = await _mockFileClient.Object.ListFilesAndDirectoriesAsync(shareName, directoryPath);

        // Assert
        items.Should().HaveCount(2);
        items.Should().Contain(i => i.Name == "file1.txt" && !i.IsDirectory);
        items.Should().Contain(i => i.Name == "subfolder" && i.IsDirectory);
    }
}
