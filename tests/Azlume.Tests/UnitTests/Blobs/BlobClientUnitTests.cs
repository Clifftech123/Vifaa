using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Azlume.Tests.UnitTests;

/// <summary>
/// Comprehensive unit tests for Blob Client covering all IBlobClient interface methods.
/// These tests use mocking to verify behavior without requiring actual Azure Storage.
/// </summary>
[Trait("Category", "Unit")]
public partial class BlobClientUnitTests {
    private readonly Mock<IBlobClient> _mockBlobClient;

    public BlobClientUnitTests() {
        _mockBlobClient = new Mock<IBlobClient>();
    }
}
