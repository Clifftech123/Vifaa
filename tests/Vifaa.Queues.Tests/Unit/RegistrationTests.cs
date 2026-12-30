using Microsoft.Extensions.DependencyInjection;

namespace Vifaa.Queues.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    [Fact]
    public void TheQueueClientIsASingletonBuiltFromTheSharedSettings() {
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.ConnectionString = "UseDevelopmentStorage=true").AddQueueStorage();
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IQueueStorageClient>();

        Assert.Same(client, provider.GetRequiredService<IQueueStorageClient>());
    }
}
