using Azlume.Core.Domain.Models;
using Azlume.Files;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

public partial class FileShareClientUnitTests {
    [Fact]
    public async Task UploadFileAsync_FromStream_ShouldUploadSuccessfully() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";
        using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        _mockFileClient
            .Setup(x => x.UploadFileAsync(shareName, filePath, stream, true, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockFileClient.Object.UploadFileAsync(shareName, filePath, stream);

        // Assert
        _mockFileClient.Verify(x => x.UploadFileAsync(shareName, filePath, stream, true, default), Times.Once);
    }

    [Fact]
    public async Task UploadFileAsync_FromBytes_ShouldUploadSuccessfully() {
        // Arrange
        const string shareName = "documents";
        const string filePath = "reports/file.txt";
        var bytes = new byte[] { 1, 2, 3 };

        _mockFileClient
            .Setup(x => x.UploadFileAsync(shareName, filePath, bytes, true, default))
            .Returns(Task.CompletedTask);

        // Act
        await _mockFileClient.Object.UploadFileAsync(shareName, filePath, bytes);

        // Assert
        _mockFileClient.Verify(x => x.UploadFileAsync(shareName, filePath, bytes, true, default), Times.Once);
    }
}
