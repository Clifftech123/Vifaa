using Azlume.Core.Domain.Models;
using Azlume.Queues;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

/// <summary>
/// Integration tests for Queue Client that connect to Azurite (Azure Storage Emulator).
///
/// Prerequisites to run these tests:
/// 1. Install Azurite: npm install -g azurite
/// 2. Start Azurite: azurite --silent --location c:\azurite --debug c:\azurite\debug.log
/// 3. Tests will use connection string: "UseDevelopmentStorage=true"
///
/// Azurite Queue service runs on: http://127.0.0.1:10001
/// </summary>
[Collection("Integration Tests")]
public partial class QueueClientIntegrationTests : IAsyncLifetime {
    private QueueClient? _queueClient;

    private const string TestQueueName = "test-queue-integration";

    private const string ConnectionString = "UseDevelopmentStorage=true";

    public async Task InitializeAsync() {
        var options = new StorageOptions { ConnectionString = ConnectionString };
        _queueClient = new QueueClient(options);

        // Create test queue
        await _queueClient.CreateQueueIfNotExistsAsync(TestQueueName);
    }

    public async Task DisposeAsync() {
        if (_queueClient != null) {
            try {
                // Clean up test queue
                await _queueClient.DeleteQueueAsync(TestQueueName);
            }
            catch {
                // Ignore cleanup errors
            }
        }
    }
}
