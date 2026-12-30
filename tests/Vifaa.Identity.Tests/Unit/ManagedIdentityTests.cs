using Vifaa.Blobs;
using Vifaa.WebPubSub;

namespace Vifaa.Identity.Tests.Unit;

/// <summary>These tests change environment variables of the process, so they run alone.</summary>
[CollectionDefinition(nameof(ManagedIdentityTests), DisableParallelization = true)]
public class ManagedIdentityCollection;

/// <summary>The real managed identity credential against a stand-in for the endpoint that hands out tokens.</summary>
[Collection(nameof(ManagedIdentityTests))]
[Trait("Category", "Unit")]
public class ManagedIdentityTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    private static async Task<string> QueryOf(Action<VifaaBuilder> signIn) {
        using var endpoint = new FakeIdentityEndpoint();
        var services = new ServiceCollection();
        signIn(services.AddVifaa());
        using var provider = services.BuildServiceProvider();
        var credential = provider.GetRequiredKeyedService<TokenCredential>("Vifaa.Identity");

        var token = await credential.GetTokenAsync(new TokenRequestContext(["https://vault.azure.net/.default"]), default);

        Assert.Equal("synthetic", token.Token);
        return Assert.Single(endpoint.Queries);
    }

    [Fact]
    public async Task TheSystemAssignedIdentityIsAskedForWithoutAName() {
        var query = await QueryOf(builder => builder.AddManagedIdentity());

        Assert.Contains("resource=https://vault.azure.net", query);
        Assert.DoesNotContain("client_id", query);
        Assert.DoesNotContain("mi_res_id", query);
    }

    [Fact]
    public async Task AUserAssignedIdentityIsAskedForByName() {
        var clientId = _faker.Random.Guid().ToString();
        var resourceId = $"/subscriptions/{_faker.Random.Guid()}/resourceGroups/app/providers/Microsoft.ManagedIdentity/userAssignedIdentities/orders";

        Assert.Contains($"client_id={clientId}", await QueryOf(builder => builder.AddManagedIdentity(options => options.ClientId = $" {clientId} ")));
        Assert.Contains($"mi_res_id={resourceId}", await QueryOf(builder => builder.AddManagedIdentity(options => options.ResourceId = resourceId)));
    }

    [Fact]
    public async Task AMissingIdentityIsAFailedSignInInEveryPackage() {
        var clientId = _faker.Random.Guid().ToString();
        using var endpoint = new FakeIdentityEndpoint { HasIdentity = false };
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.AccountName = "contoso")
            .AddManagedIdentity(options => options.ClientId = clientId)
            .AddBlobStorage()
            .AddWebPubSubMessaging(options => {
                options.Endpoint = new Uri("https://contoso.webpubsub.azure.com");
                options.HubName = "chat";
            });
        using var provider = services.BuildServiceProvider();

        var blobError = await Assert.ThrowsAsync<AzureStorageException>(
            () => provider.GetRequiredService<IBlobStorageClient>().ContainerExistsAsync("reports"));
        var webPubSubError = await Assert.ThrowsAsync<AzureServiceException>(
            () => provider.GetRequiredService<IWebPubSubMessagingClient>().RemoveUserFromAllGroupsAsync("ann"));

        Assert.Equal(("AuthenticationFailed", "AuthenticationFailed"), (blobError.ErrorCode, webPubSubError.ErrorCode));
        Assert.All(endpoint.Queries, query => Assert.Contains($"client_id={clientId}", query));
        Assert.Contains(endpoint.Queries, query => query.Contains("resource=https://storage.azure.com"));
        Assert.Contains(endpoint.Queries, query => query.Contains("resource=https://webpubsub.azure.com"));
    }
}
