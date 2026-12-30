using Azure.Core;
using Azure.Identity;
using Vifaa.Tests;

namespace Vifaa.EventGrid.Tests.Unit;

/// <summary>Which credential the client signs in with when it is given an address and no secret.</summary>
[Trait("Category", "Unit")]
public class CredentialTests {
    private static List<TokenCredential> CredentialsOf(Action<IServiceCollection> register) {
        var services = new ServiceCollection();
        services.AddVifaa().AddEventGridPublishing(options => options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net/api/events"));
        register(services);
        // Not disposed: the client is still looked at after this returns.
        return HeldCredentials.Of(services.BuildServiceProvider().GetRequiredService<IEventGridPublishingClient>());
    }

    [Fact]
    public void TheCredentialOfVifaaIdentityIsUsed() {
        var credential = new FakeCredential();

        // The key is the contract with Vifaa.Identity, so it is spelled out.
        Assert.Contains(credential, CredentialsOf(services => services.AddKeyedSingleton<TokenCredential>("Vifaa.Identity", credential)));
    }

    [Fact]
    public void ACredentialOfTheApplicationIsNotPickedUp() {
        var own = new FakeCredential();

        var held = CredentialsOf(services => services.AddSingleton<TokenCredential>(own)
            .AddKeyedSingleton<TokenCredential>(KeyedService.AnyKey, own));

        Assert.DoesNotContain(own, held);
        Assert.Contains(held, credential => credential is DefaultAzureCredential);
    }
}
