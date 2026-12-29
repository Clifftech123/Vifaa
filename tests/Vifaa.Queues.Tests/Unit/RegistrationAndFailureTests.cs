using Microsoft.Extensions.DependencyInjection;

namespace Vifaa.Queues.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationAndFailureTests {
    [Fact]
    public void TheQueueClientIsASingletonBuiltFromTheSharedSettings() {
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.ConnectionString = "UseDevelopmentStorage=true").AddQueueStorage();
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IQueueStorageClient>();

        Assert.Same(client, provider.GetRequiredService<IQueueStorageClient>());
    }

    [Fact]
    public async Task AnUnreachableServiceThrowsTheStorageException() {
        // Nothing listens on port 1, so every attempt fails before reaching a service.
        var queues = new QueueStorageClient(
            StorageOptions.CreateFromConnectionString(
                "DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=a2V5;QueueEndpoint=http://127.0.0.1:1/devstoreaccount1;"),
            new RetryOptions { MaxRetryAttempts = 1, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.Zero });

        await Assert.ThrowsAsync<AzureStorageException>(() => queues.QueueExistsAsync("orders"));
    }
}
