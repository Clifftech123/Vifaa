using Vifaa.Blobs.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vifaa.Blobs.Tests.Unit;

/// <summary>
/// Comprehensive unit tests for Blob Client covering all IBlobClient interface methods.
/// These tests use mocking to verify behavior without requiring actual Azure Storage.
/// </summary>
[Trait("Category", "Unit")]
public partial class BlobClientTests {
    private readonly Mock<IBlobClient> _mockBlobClient;

    public BlobClientTests() {
        _mockBlobClient = new Mock<IBlobClient>();
    }
}
