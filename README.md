<p align="center">
  <img src="assets/brand/banner.png" width="100%" alt="Vifaa: the .NET toolkit for Azure">
</p>

<p align="center">
  <a href="https://github.com/Clifftech123/Vifaa/actions/workflows/ci.yml"><img alt="Build status" src="https://img.shields.io/github/actions/workflow/status/Clifftech123/Vifaa/ci.yml?branch=main&label=build&labelColor=2B3037"></a>
  <img alt=".NET 8, 9, 10 and 11" src="https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-D9742D?labelColor=2B3037">
  <img alt=".NET Standard 2.1" src="https://img.shields.io/badge/.NET_Standard-2.1-D9742D?labelColor=2B3037">
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-12726B?labelColor=2B3037"></a>
  <img alt="Status: in development" src="https://img.shields.io/badge/status-in_development-12726B?labelColor=2B3037">
</p>

<p align="center">
  <a href="#quick-start">Quick start</a> ·
  <a href="#packages">Packages</a> ·
  <a href="#dependency-injection">Dependency injection</a> ·
  <a href="#connecting-to-azure">Connecting to Azure</a> ·
  <a href="#contributing">Contributing</a>
</p>

**Vifaa** is an open-source .NET toolkit for Azure. It gives your application small, injectable clients for everyday work with Azure services, and leaves the official Azure SDK within reach when you need more control. *Vifaa* is Swahili for equipment.

- **Take only what you need.** Each Azure service is its own package. A queue worker never pulls in the Blob, Table or Files clients.
- **Made for dependency injection.** Every client has an interface you can register, inject and mock.
- **Built on the official SDK.** Vifaa wraps the Azure SDK clients and uses their retry pipeline. Bring your own configured client whenever you like.
- **Try it locally.** Blobs, Queues and Tables run against the Azurite emulator, with no Azure account.

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddBlobStorage()
    .AddQueueStorage();
```

> [!NOTE]
> Vifaa is in development and is not on NuGet.org yet. Until the first release, run the sample or [reference a package from source](#use-vifaa-from-source).

## Quick start

The sample uploads a small text file, reads it back, checks the contents and cleans up after itself.

**1. Start local storage.** You need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and Node.js. Run [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) in its own terminal. This command keeps the data in memory.

```sh
npx --yes azurite@3.35.0 --silent --inMemoryPersistence --skipApiVersionCheck --disableTelemetry
```

**2. Run the sample** from a second terminal.

```sh
git clone https://github.com/Clifftech123/Vifaa.git
cd Vifaa
dotnet run --project samples/Vifaa.Sample
```

It prints `Hello from Vifaa`. If the connection fails, check that Azurite is listening on port 10000.

**Run the tests.** This starts Azurite for you and stops it afterwards. On Windows, run it from Git Bash.

```sh
./scripts/test.sh
```

**3. Read the code.** This is the core of the [full sample](samples/Vifaa.Sample/Program.cs).

```csharp
const string key = "hello.txt";
var bytes = "Hello from Vifaa"u8.ToArray();

await blobs.UploadBlobAsync(container, key, bytes, overwrite: false);
var downloaded = await blobs.DownloadBlobAsBytesAsync(container, key);
```

With `overwrite: false`, the storage service creates the blob only if the name is free. If another writer got there first, the upload fails and the existing content is untouched.

## Packages

| Package | What it does | Inject |
| --- | --- | --- |
| [Vifaa.Blobs](src/Vifaa.Blobs/) | Upload and stream blobs, manage containers, metadata, snapshots and SAS links ([guide](docs/blobs.md)) | `IBlobStorageClient` |
| [Vifaa.Queues](src/Vifaa.Queues/) | Send, receive, peek at, update and delete messages ([guide](docs/queues.md)) | `IQueueStorageClient` |
| [Vifaa.Tables](src/Vifaa.Tables/) | Query entities, apply conditional updates and submit transactions ([guide](docs/tables.md)) | `ITableStorageClient` |
| [Vifaa.Files](src/Vifaa.Files/) | Manage file shares, directories, transfers and metadata ([guide](docs/files.md)) | `IFileStorageClient` |
| [Vifaa.DataLake](src/Vifaa.DataLake/) | List directories, stream files and rename folders in Data Lake Storage Gen2 ([guide](docs/datalake.md)) | `IDataLakeStorageClient` |
| [Vifaa.Identity](src/Vifaa.Identity/) | One managed identity or developer sign-in for every client that signs in with an identity ([guide](docs/identity.md)) | |
| [Vifaa.ServiceBus](src/Vifaa.ServiceBus/) | Send messages and settle deliveries from queues and subscriptions ([guide](docs/servicebus.md)) | `IServiceBusMessagingClient` |
| [Vifaa.EventGrid](src/Vifaa.EventGrid/) | Publish CloudEvents to topics and domains, one at a time or in batches ([guide](docs/eventgrid.md)) | `IEventGridPublishingClient` |
| [Vifaa.EventHubs](src/Vifaa.EventHubs/) | Send events, and read them with checkpoints that survive a restart ([guide](docs/eventhubs.md)) | `IEventHubsSendingClient`, `IEventHubsProcessingClient` |
| [Vifaa.KeyVault](src/Vifaa.KeyVault/) | Read versioned secrets without logging values ([guide](docs/keyvault.md)) | `IKeyVaultSecretClient` |
| [Vifaa.CosmosDB](src/Vifaa.CosmosDB/) | Read items by partition key and page through queries ([guide](docs/cosmosdb.md)) | `ICosmosItemClient` |
| [Vifaa.ManagedRedis](src/Vifaa.ManagedRedis/) | Cache values with an explicit expiration ([guide](docs/managedredis.md)) | `IManagedRedisCacheClient` |
| [Vifaa.SignalR](src/Vifaa.SignalR/) | Send updates to users and groups ([guide](docs/signalr.md)) | `ISignalRMessagingClient` |
| [Vifaa.WebPubSub](src/Vifaa.WebPubSub/) | Manage group membership and broadcast messages ([guide](docs/webpubsub.md)) | `IWebPubSubMessagingClient` |
| [Vifaa.NotificationHubs](src/Vifaa.NotificationHubs/) | Target push notifications by tag ([guide](docs/notificationhubs.md)) | `INotificationHubsPushClient` |
| [Vifaa.Core](src/Vifaa.Core/) | Shared contracts, options, registration and errors | Installed with every package |

All packages target .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1.

### Use Vifaa from source

Add a project reference from your application:

```sh
dotnet add path/to/MyApp.csproj reference src/Vifaa.Queues/Vifaa.Queues.csproj
```

Or build the packages for a local NuGet feed:

```sh
dotnet pack Vifaa.sln -c Release -o artifacts
```

## Dependency injection

Configure the connection once, then add only the services you use:

```csharp
using Vifaa;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddBlobStorage()
    .AddQueueStorage();
```

`Retry` applies to every client Vifaa connects. `Storage` is the account shared by Blobs, Queues, Tables, Files and Data Lake. The settings come from your app's configuration. This `appsettings.Development.json` uses the local emulator:

```json
{
  "Vifaa": {
    "Storage": { "ConnectionString": "UseDevelopmentStorage=true" },
    "Retry": { "MaxRetryAttempts": 5 }
  }
}
```

Missing or invalid settings stop the app at startup. Keep real keys and connection strings in user secrets or environment variables, not in this file.

Then depend on the interface:

```csharp
using Vifaa.Queues;

public sealed class OrderPublisher(IQueueStorageClient queues)
{
    public Task PublishAsync(string queueName, string orderId, CancellationToken token) =>
        queues.SendMessageAsync(queueName, orderId, cancellationToken: token);
}
```

Create the queue before you publish to it.

Already registering Azure SDK clients in your host? Call `AddBlobStorage()`, `AddQueueStorage()`, `AddTableStorage()`, `AddFileStorage()` or `AddDataLakeStorage()` with no arguments and Vifaa reuses them, ahead of the shared settings. Without a container, wrap an SDK client directly with `FromClient(...)`.

## Service Bus, Key Vault and Cosmos DB

```csharp
builder.Services.AddVifaa()
    .AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net")
    .AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"))
    .AddCosmosItems(options =>
    {
        options.AccountEndpoint = new Uri("https://contoso.documents.azure.com");
        options.DatabaseName = "shop";
    });
```

## Connecting to Azure

- **Prefer managed identity.** Add [Vifaa.Identity](docs/identity.md) and call `AddManagedIdentity()` once. Storage then needs only the account name, and the other services only their address. Without it, storage needs a key or a token, and the other services sign in with `DefaultAzureCredential`. Azure Files and Notification Hubs [do not use it](docs/identity.md#what-each-package-needs).
- **Grant the least access that works.** Keep account keys, connection strings and SAS URLs out of source control, logs and issue reports.
- **Set retry limits on the SDK client you supply.** After a timeout, check whether a write took effect before you repeat it.
- **Test Azure Files and Data Lake against a real account.** Azurite covers Blobs, Queues and Tables only.

Microsoft's [Azure SDK dependency injection guide](https://learn.microsoft.com/dotnet/azure/sdk/dependency-injection) covers host configuration.

## Moving from AzureStorage.Standard

Vifaa is the new name and home of the `AzureStorage.Standard` packages. The [migration guide](docs/migration.md) lists the new package names and namespaces.

## Contributing

Bug reports, fixes and new services are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) to build and test the project, and [SECURITY.md](SECURITY.md) before reporting a security problem.

## License

Vifaa is released under the [MIT license](LICENSE) and maintained by [Isaiah Clifford Opoku](https://github.com/Clifftech123). It is an independent community project, not affiliated with Microsoft.
