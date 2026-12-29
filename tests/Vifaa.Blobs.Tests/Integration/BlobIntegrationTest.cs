using Vifaa.Blobs.Tests.TestData;

namespace Vifaa.Blobs.Tests.Integration;

/// <summary>
/// Base class for tests that run against Azurite, the local storage emulator
/// (<c>npx azurite --skipApiVersionCheck</c>). Each test gets its own container, so no test sees another's blobs.
/// </summary>
public abstract class BlobIntegrationTest : IAsyncLifetime {
    private protected const string ConnectionString = "UseDevelopmentStorage=true";

    private protected BlobStorageClient Blobs { get; } = new(StorageOptions.CreateFromConnectionString(ConnectionString));

    private protected BlobTestData Data { get; } = new();

    private protected string Container { get; } = $"test-{Guid.NewGuid():N}";

    public Task InitializeAsync() => Blobs.CreateContainerIfNotExistsAsync(Container);

    public Task DisposeAsync() => Blobs.DeleteContainerAsync(Container);

    /// <summary>Uploads a blob with generated content and returns its name and content.</summary>
    private protected async Task<(string Name, byte[] Content)> UploadAsync(string? name = null) {
        name ??= Data.BlobName();
        var content = Data.Content();
        await Blobs.UploadBlobAsync(Container, name, content);
        return (name, content);
    }
}
