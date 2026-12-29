using Vifaa.Files.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Files.Tests.Unit;

/// <summary>
/// Comprehensive unit tests for File Share Client using mocking.
/// These tests cover all IFileShareClient interface methods without requiring actual Azure Storage.
/// </summary>
[Trait("Category", "Unit")]
public partial class FileShareClientTests {
    private readonly Mock<IFileShareClient> _mockFileClient;

    public FileShareClientTests() {
        _mockFileClient = new Mock<IFileShareClient>();
    }
}
