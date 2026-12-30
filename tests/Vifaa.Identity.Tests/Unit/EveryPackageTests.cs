using Azure.Security.KeyVault.Secrets;
using Vifaa.Blobs;
using Vifaa.CosmosDB;
using Vifaa.DataLake;
using Vifaa.EventGrid;
using Vifaa.EventGrid.Models;
using Vifaa.EventHubs;
using Vifaa.Files;
using Vifaa.KeyVault;
using Vifaa.ManagedRedis;
using Vifaa.Queues;
using Vifaa.ServiceBus;
using Vifaa.SignalR;
using Vifaa.Tables;
using Vifaa.WebPubSub;

namespace Vifaa.Identity.Tests.Unit;

/// <summary>One sign-in for every package, through the registration an application uses.</summary>
[Trait("Category", "Unit")]
public class EveryPackageTests {
    private static readonly Dictionary<string, (Action<VifaaBuilder> Add, Type Client)> Packages = new() {
        ["KeyVault"] = (vifaa => vifaa.AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net")), typeof(IKeyVaultSecretClient)),
        ["ServiceBus"] = (vifaa => vifaa.AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net"), typeof(IServiceBusMessagingClient)),
        ["CosmosDB"] = (vifaa => vifaa.AddCosmosItems(options => {
            options.AccountEndpoint = new Uri("https://contoso.documents.azure.com");
            options.DatabaseName = "shop";
        }), typeof(ICosmosItemClient)),
        ["WebPubSub"] = (vifaa => vifaa.AddWebPubSubMessaging(options => {
            options.Endpoint = new Uri("https://contoso.webpubsub.azure.com");
            options.HubName = "chat";
        }), typeof(IWebPubSubMessagingClient)),
        ["SignalR"] = (vifaa => vifaa.AddSignalRMessaging(options => {
            options.Endpoint = new Uri("https://contoso.service.signalr.net");
            options.HubName = "chat";
        }), typeof(ISignalRMessagingClient)),
        ["EventGrid"] = (vifaa => vifaa.AddEventGridPublishing(options =>
            options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net/api/events")), typeof(IEventGridPublishingClient)),
        ["EventHubs"] = (vifaa => vifaa.AddEventHubsSending(options => {
            options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
            options.EventHubName = "orders";
        }), typeof(IEventHubsSendingClient)),
        ["ManagedRedis"] = (vifaa => vifaa.AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net"), typeof(IManagedRedisCacheClient)),
        ["DataLake"] = (vifaa => vifaa.AddDataLakeStorage(), typeof(IDataLakeStorageClient)),
        ["Blobs"] = (vifaa => vifaa.AddBlobStorage(), typeof(IBlobStorageClient)),
        ["Queues"] = (vifaa => vifaa.AddQueueStorage(), typeof(IQueueStorageClient)),
        ["Tables"] = (vifaa => vifaa.AddTableStorage(), typeof(ITableStorageClient))
    };

    // Key Vault, Service Bus and Event Hubs are not here: they contact the service before they ask for a token.
    private static readonly Dictionary<string, Func<object, Task>> Requests = new() {
        ["CosmosDB"] = client => ((ICosmosItemClient)client).GetItemIfExistsAsync<Dictionary<string, object>>("orders", "1", "1"),
        ["WebPubSub"] = client => ((IWebPubSubMessagingClient)client).RemoveUserFromAllGroupsAsync("ann"),
        ["SignalR"] = client => ((ISignalRMessagingClient)client).SendToAllAsync("changed", 1),
        ["EventGrid"] = client => ((IEventGridPublishingClient)client).SendEventAsync(EventGridOutgoingEvent.FromText("/orders", "Order.Created", "42")),
        ["ManagedRedis"] = client => ((IManagedRedisCacheClient)client).ValueExistsAsync("orders"),
        ["DataLake"] = client => ((IDataLakeStorageClient)client).FileExistsAsync("sales", "a.csv"),
        ["Blobs"] = client => ((IBlobStorageClient)client).ContainerExistsAsync("reports"),
        ["Queues"] = client => ((IQueueStorageClient)client).QueueExistsAsync("orders"),
        ["Tables"] = client => ((ITableStorageClient)client).TableExistsAsync("orders")
    };

    public static TheoryData<string> AllPackages => [.. Packages.Keys];
    // The Cosmos DB client asks for a token as soon as it exists. With the default credential that would be the
    // account of whoever runs the tests, so that one is left out.
    public static TheoryData<string> PackagesThatWait => [.. Packages.Keys.Where(package => package != "CosmosDB")];
    public static TheoryData<string> PackagesWithARequest => [.. Requests.Keys];

    private static object Resolve(string package, Action<IServiceCollection> register, bool withSecretlessStorage = true) {
        var services = new ServiceCollection();
        register(services);
        var vifaa = services.AddVifaa(options => {
            options.Retry = VifaaRetryOptions.None;
            if (withSecretlessStorage) options.Storage.AccountName = "contoso";
            else options.Storage.ConnectionString = "UseDevelopmentStorage=true";
        });
        Packages[package].Add(vifaa);
        // Not disposed: a client is still used after this returns.
        return services.BuildServiceProvider().GetRequiredService(Packages[package].Client);
    }

    [Theory]
    [MemberData(nameof(AllPackages))]
    public void TheSignInReachesEveryPackage(string package) {
        var credential = new FakeCredential();
        var client = Resolve(package, services => services.AddKeyedSingleton<TokenCredential>("Vifaa.Identity", credential));

        var held = HeldCredentials.Of(client);

        Assert.Contains(credential, held);
        Assert.DoesNotContain(held, other => other is DefaultAzureCredential);
    }

    [Theory]
    [MemberData(nameof(PackagesWithARequest))]
    public async Task ARequestSignsInWithTheCredentialAndReportsAFailure(string package) {
        var credential = new FakeCredential();
        var client = Resolve(package, services => services.AddKeyedSingleton<TokenCredential>("Vifaa.Identity", credential));

        var error = await Assert.ThrowsAnyAsync<AzureServiceException>(() => Requests[package](client));

        Assert.NotEmpty(credential.Scopes);
        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }

    [Theory]
    [MemberData(nameof(PackagesThatWait))]
    public void WithoutVifaaIdentityNothingChanges(string package) {
        var own = new FakeCredential();
        // Neither a plain registration nor a catch-all key may be taken for the Vifaa sign-in.
        var client = Resolve(package, services => services.AddSingleton<TokenCredential>(own)
            .AddKeyedSingleton<TokenCredential>("orders", own)
            .AddKeyedSingleton<TokenCredential>(KeyedService.AnyKey, own), withSecretlessStorage: false);

        var held = HeldCredentials.Of(client);

        Assert.DoesNotContain(own, held);
        if (package is "DataLake" or "Blobs" or "Queues" or "Tables") Assert.Empty(held);
        else Assert.Contains(held, credential => credential is DefaultAzureCredential);
    }

    [Fact]
    public void AnSdkClientOrASecretWinsOverTheIdentity() {
        var own = new FakeCredential();
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.ConnectionString = "UseDevelopmentStorage=true").AddManagedIdentity()
            .AddKeyVaultSecrets(factory: _ => new SecretClient(new Uri("https://contoso.vault.azure.net"), own))
            .AddServiceBusMessaging(options => options.ConnectionString =
                "Endpoint=sb://contoso.servicebus.windows.net/;SharedAccessKeyName=app;SharedAccessKey=a2V5")
            .AddBlobStorage();
        using var provider = services.BuildServiceProvider();

        Assert.Equal([own], HeldCredentials.Of(provider.GetRequiredService<IKeyVaultSecretClient>()));
        Assert.DoesNotContain(HeldCredentials.Of(provider.GetRequiredService<IServiceBusMessagingClient>()),
            credential => credential is ManagedIdentityCredential);
        Assert.Empty(HeldCredentials.Of(provider.GetRequiredService<IBlobStorageClient>()));
    }

    [Fact]
    public void AllClientsShareOneCredentialInAnyOrder() {
        var services = new ServiceCollection();
        var vifaa = services.AddVifaa();
        Packages["KeyVault"].Add(vifaa);
        vifaa.AddManagedIdentity();
        Packages["WebPubSub"].Add(vifaa);
        using var provider = services.BuildServiceProvider();

        Assert.Same(HeldCredentials.Of(provider.GetRequiredService<IKeyVaultSecretClient>())[0],
            HeldCredentials.Of(provider.GetRequiredService<IWebPubSubMessagingClient>())[0]);
    }

    [Fact]
    public void AzureFilesStillNeedsAKey() {
        var vifaa = new ServiceCollection().AddVifaa(options => options.Storage.AccountName = "contoso").AddManagedIdentity();

        Assert.Throws<ArgumentException>(() => vifaa.AddFileStorage());
    }
}
