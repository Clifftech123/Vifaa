using Vifaa.Files.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Files.Tests.Unit;

public partial class FileShareClientTests {
    [Fact]
    public async Task DownloadFileAsync_ShouldReturnStream() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";
        var expectedStream = new MemoryStream(new byte[] { 1, 2, 3 });

        _mockFileClient
            .Setup(x => x.DownloadFileAsync(shareName, filePath, default))
            .ReturnsAsync(expectedStream);

        // Act
        var stream = await _mockFileClient.Object.DownloadFileAsync(shareName, filePath);

        // Assert
        stream.Should().NotBeNull();
        stream.Length.Should().Be(3);
    }

    [Fact]
    public async Task DownloadFileAsBytesAsync_ShouldReturnBytes() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";
        var expectedBytes = new byte[] { 1, 2, 3 };

        _mockFileClient
            .Setup(x => x.DownloadFileAsBytesAsync(shareName, filePath, default))
            .ReturnsAsync(expectedBytes);

        // Act
        var bytes = await _mockFileClient.Object.DownloadFileAsBytesAsync(shareName, filePath);

        // Assert
        bytes.Should().HaveCount(3);
        bytes.Should().BeEquivalentTo(expectedBytes);
    }
}
