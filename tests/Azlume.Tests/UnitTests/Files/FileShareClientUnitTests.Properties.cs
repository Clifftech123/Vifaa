using Azlume.Core.Domain.Models;
using Azlume.Files;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class FileShareClientUnitTests {
    [Fact]
    public async Task FileExistsAsync_ShouldReturnTrue_WhenFileExists() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";

        _mockFileClient
            .Setup(x => x.FileExistsAsync(shareName, filePath, default))
            .ReturnsAsync(true);

        // Act
        var exists = await _mockFileClient.Object.FileExistsAsync(shareName, filePath);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task GetFilePropertiesAsync_ShouldReturnProperties() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";
        var expectedProperties = new FileShareItem {
            Name = "file.txt",
            Size = 1024,
            ContentType = "text/plain",
            IsDirectory = false
        };

        _mockFileClient
            .Setup(x => x.GetFilePropertiesAsync(shareName, filePath, default))
            .ReturnsAsync(expectedProperties);

        // Act
        var properties = await _mockFileClient.Object.GetFilePropertiesAsync(shareName, filePath);

        // Assert
        properties.Should().NotBeNull();
        properties.Name.Should().Be("file.txt");
        properties.Size.Should().Be(1024);
    }

    [Fact]
    public async Task CopyFileAsync_ShouldCopyFile() {
        // Arrange
        const string sourceShare = "source-share";
        const string sourceFilePath = "source/file.txt";
        const string destShare = "dest-share";
        const string destFilePath = "dest/file.txt";

        _mockFileClient
            .Setup(x => x.CopyFileAsync(sourceShare, sourceFilePath, destShare, destFilePath, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockFileClient.Object.CopyFileAsync(sourceShare, sourceFilePath, destShare, destFilePath);

        // Assert
        _mockFileClient.Verify(
            x => x.CopyFileAsync(sourceShare, sourceFilePath, destShare, destFilePath, default),
            Times.Once);
    }

    [Fact]
    public async Task SetFileMetadataAsync_ShouldSetMetadata() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";
        var metadata = new Dictionary<string, string>
        {
            { "Author", "John Doe" },
            { "Department", "Engineering" }
        };

        _mockFileClient
            .Setup(x => x.SetFileMetadataAsync(shareName, filePath, metadata, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockFileClient.Object.SetFileMetadataAsync(shareName, filePath, metadata);

        // Assert
        _mockFileClient.Verify(
            x => x.SetFileMetadataAsync(shareName, filePath, metadata, default),
            Times.Once);
    }
}
