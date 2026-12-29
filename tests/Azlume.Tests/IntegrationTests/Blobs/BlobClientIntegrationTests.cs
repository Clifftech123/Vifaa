using Azlume.Blobs;
using Azlume.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

/// <summary>
/// Integration tests for Blob Client that connect to Azurite (Azure Storage Emulator).
///
/// Prerequisites to run these tests:
/// 1. Install Azurite: npm install -g azurite
/// 2. Start Azurite: azurite --silent --location c:\azurite --debug c:\azurite\debug.log
/// 3. Tests will use connection string: "UseDevelopmentStorage=true"
///
/// These tests verify actual Azure Blob Storage operations against a local emulator.
/// </summary>
[Collection("Integration Tests")]
public partial class BlobClientIntegrationTests : IAsyncLifetime {
    private AzureBlobClient? _blobClient;

    private const string TestContainerName = "test-container-integration";

    // Azurite connection string (local emulator)
    private const string ConnectionString = "UseDevelopmentStorage=true";

    public async Task InitializeAsync() {
        // Skip tests if Azurite is not running
        if (string.IsNullOrEmpty(ConnectionString)) {
            return;
        }

        var options = new StorageOptions {
            ConnectionString = ConnectionString
        };

        _blobClient = new AzureBlobClient(options);

        // Create test container
        await _blobClient.CreateContainerIfNotExistsAsync(TestContainerName);
    }

    public async Task DisposeAsync() {
        if (_blobClient != null) {
            // Clean up test container
            try {
                await _blobClient.DeleteContainerAsync(TestContainerName);
            }
            catch {
                // Ignore cleanup errors
            }
            _blobClient.Dispose();
        }
    }
}
