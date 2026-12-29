using Azlume.Core.Domain.Models;
using Azlume.Files;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

/// <summary>
/// Comprehensive unit tests for File Share Client using mocking.
/// These tests cover all IFileShareClient interface methods without requiring actual Azure Storage.
/// </summary>
[Trait("Category", "Unit")]
public partial class FileShareClientUnitTests {
    private readonly Mock<IFileShareClient> _mockFileClient;

    public FileShareClientUnitTests() {
        _mockFileClient = new Mock<IFileShareClient>();
    }
}
