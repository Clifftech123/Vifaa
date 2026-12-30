using Azure.Core;
using Azure.Identity;
using Vifaa.Tests;

namespace Vifaa.EventHubs.Tests.Unit;

/// <summary>Which credential the clients sign in with when they are given addresses and no secret.</summary>
[Trait("Category", "Unit")]
public class CredentialTests {
    private static ServiceProvider Provider(Action<IServiceCollection> register) {
        var services = new ServiceCollection();
        services.AddVifaa()
            .AddEventHubsSending(options => {
                options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
                options.EventHubName = "orders";
            })
            .AddEventHubsProcessing(options => {
                options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
                options.EventHubName = "orders";
                options.CheckpointContainerUri = new Uri("https://contoso.blob.core.windows.net/order-checkpoints");
            });
        register(services);
        return services.BuildServiceProvider();
    }

    private static List<TokenCredential> CredentialsOf<T>(ServiceProvider provider) where T : notnull =>
        HeldCredentials.Of(provider.GetRequiredService<T>());

    [Fact]
    public async Task TheCredentialOfVifaaIdentityIsUsed() {
        var credential = new FakeCredential();

        // The key is the contract with Vifaa.Identity, so it is spelled out.
        await using var provider = Provider(services => services.AddKeyedSingleton<TokenCredential>("Vifaa.Identity", credential));

        Assert.Contains(credential, CredentialsOf<IEventHubsSendingClient>(provider));
        Assert.Contains(credential, CredentialsOf<IEventHubsProcessingClient>(provider));
    }

    [Fact]
    public async Task ACredentialOfTheApplicationIsNotPickedUp() {
        var own = new FakeCredential();

        await using var provider = Provider(services => services.AddSingleton<TokenCredential>(own)
            .AddKeyedSingleton<TokenCredential>(KeyedService.AnyKey, own));

        foreach (var held in new[] { CredentialsOf<IEventHubsSendingClient>(provider), CredentialsOf<IEventHubsProcessingClient>(provider) }) {
            Assert.DoesNotContain(own, held);
            Assert.Contains(held, credential => credential is DefaultAzureCredential);
        }
    }
}
