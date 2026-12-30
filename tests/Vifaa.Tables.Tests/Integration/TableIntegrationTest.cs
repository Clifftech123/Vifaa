using Vifaa.Tables.Tests.TestData;

namespace Vifaa.Tables.Tests.Integration;

/// <summary>Base class for tests that run against Azurite. Each test gets its own table.</summary>
public abstract class TableIntegrationTest : IAsyncLifetime {
    private protected TableStorageClient Tables { get; } =
        new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    private protected CustomerTestData Data { get; } = new();

    private protected string Table { get; } = $"test{Guid.NewGuid():N}";

    public Task InitializeAsync() => Tables.CreateTableIfNotExistsAsync(Table);

    public Task DisposeAsync() => Tables.DeleteTableAsync(Table);
}
