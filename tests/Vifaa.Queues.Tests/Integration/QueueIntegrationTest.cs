using Vifaa.Queues.Tests.TestData;

namespace Vifaa.Queues.Tests.Integration;

/// <summary>
/// Base class for tests that run against Azurite, the local storage emulator. Each test gets its own queue,
/// so no test sees another's messages.
/// </summary>
public abstract class QueueIntegrationTest : IAsyncLifetime {
    private protected QueueStorageClient Queues { get; } =
        new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    private protected QueueTestData Data { get; } = new();

    private protected string Queue { get; } = $"test-{Guid.NewGuid():N}";

    public Task InitializeAsync() => Queues.CreateQueueIfNotExistsAsync(Queue);

    public Task DisposeAsync() => Queues.DeleteQueueAsync(Queue);
}
