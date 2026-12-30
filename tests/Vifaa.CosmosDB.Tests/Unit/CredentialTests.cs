using Azure.Core;
using Vifaa.Tests;

namespace Vifaa.CosmosDB.Tests.Unit;

/// <summary>Which credential the client signs in with when it is given an address and no secret.</summary>
[Trait("Category", "Unit")]
public class CredentialTests {
    private static List<TokenCredential> CredentialsOf(Action<IServiceCollection> register) {
        var services = new ServiceCollection();
        services.AddVifaa().AddCosmosItems(options => {
            options.AccountEndpoint = new Uri("https://contoso.documents.azure.com");
            options.DatabaseName = "shop";
        });
        register(services);
        // Not disposed: the client is still looked at after this returns.
        return HeldCredentials.Of(services.BuildServiceProvider().GetRequiredService<ICosmosItemClient>());
    }

    [Fact]
    public void TheCredentialOfVifaaIdentityIsUsed() {
        var credential = new FakeCredential();

        // The key is the contract with Vifaa.Identity, so it is spelled out.
        Assert.Contains(credential, CredentialsOf(services => services.AddKeyedSingleton<TokenCredential>("Vifaa.Identity", credential)));
    }
}
