using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using Azlume.Tables;
using FluentAssertions;
using Xunit;

namespace Azlume.Tests.IntegrationTests;

/// <summary>
/// Integration tests for Table Client that connect to Azurite (Azure Storage Emulator).
///
/// Prerequisites to run these tests:
/// 1. Install Azurite: npm install -g azurite
/// 2. Start Azurite: azurite --silent --location c:\azurite --debug c:\azurite\debug.log
/// 3. Tests will use connection string: "UseDevelopmentStorage=true"
///
/// Azurite Table service runs on: http://127.0.0.1:10002
/// </summary>
[Collection("Integration Tests")]
public partial class TableClientIntegrationTests : IAsyncLifetime {
    private TableClient? _tableClient;

    private const string TestTableName = "TestCustomersIntegration";

    private const string ConnectionString = "UseDevelopmentStorage=true";

    public async Task InitializeAsync() {
        var options = new StorageOptions { ConnectionString = ConnectionString };
        _tableClient = new TableClient(options);

        // Create test table
        await _tableClient.CreateTableIfNotExistsAsync(TestTableName);
    }

    public async Task DisposeAsync() {
        if (_tableClient != null) {
            try {
                // Clean up test table
                await _tableClient.DeleteTableAsync(TestTableName);
            }
            catch {
                // Ignore cleanup errors
            }
        }
    }
}

/// <summary>
/// Test entity for integration tests
/// </summary>
public class TestCustomerEntity : ITableEntity {
    public string PartitionKey { get; set; } = string.Empty;
    public string RowKey { get; set; } = string.Empty;
    public DateTimeOffset? Timestamp { get; set; }
    public string ETag { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}
