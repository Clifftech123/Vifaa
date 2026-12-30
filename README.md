<p align="center">
  <img src="assets/brand/banner.png" width="100%" alt="Vifaa: the .NET toolkit for Azure">
</p>

<p align="center">
  <a href="https://github.com/Clifftech123/Vifaa/actions/workflows/ci-cd.yml"><img alt="Build status" src="https://img.shields.io/github/actions/workflow/status/Clifftech123/Vifaa/ci-cd.yml?branch=main&label=build&labelColor=2B3037"></a>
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
  <a href="#roadmap">Roadmap</a> ·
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
| [Vifaa.Blobs](src/Vifaa.Blobs/) | Upload and stream blobs, manage containers, metadata, snapshots and SAS links | `IBlobStorageClient` |
| [Vifaa.Queues](src/Vifaa.Queues/) | Send, receive, peek at, update and delete messages | `IQueueStorageClient` |
| [Vifaa.Tables](src/Vifaa.Tables/) | Query entities, apply conditional updates and submit transactions | `ITableStorageClient` |
| [Vifaa.Files](src/Vifaa.Files/) | Manage file shares, directories, transfers and metadata | `IFileStorageClient` |
| [Vifaa.ServiceBus](src/Vifaa.ServiceBus/) | Send messages and settle deliveries from queues and subscriptions | `IServiceBusMessagingClient` |
| [Vifaa.KeyVault](src/Vifaa.KeyVault/) | Read versioned secrets without logging values | `IKeyVaultSecretClient` |
| [Vifaa.CosmosDB](src/Vifaa.CosmosDB/) | Read items by partition key and page through queries | `ICosmosItemClient` |
| [Vifaa.SignalR](src/Vifaa.SignalR/) | Send updates to users and groups ([guide](docs/signalr.md)) | `ISignalRMessagingClient` |
| [Vifaa.WebPubSub](src/Vifaa.WebPubSub/) | Manage group membership and broadcast messages ([guide](docs/webpubsub.md)) | `IWebPubSubMessagingClient` |
| [Vifaa.CommunicationServices](src/Vifaa.CommunicationServices/) | Send email and SMS and read delivery reports. Azure retires both on 30 September 2028 ([guide](docs/communicationservices.md)) | `ICommunicationEmailClient`, `ICommunicationSmsClient` |
| [Vifaa.NotificationHubs](src/Vifaa.NotificationHubs/) | Target push notifications by tag ([guide](docs/notificationhubs.md)) | `INotificationHubsPushClient` |
| [Vifaa.Functions](src/Vifaa.Functions/) | Connect with Functions connection settings, including managed identity ([guide](docs/functions.md)) | |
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

`Retry` applies to every client Vifaa connects. `Storage` is the account shared by Blobs, Queues, Tables and Files. The settings come from your app's configuration. This `appsettings.Development.json` uses the local emulator:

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

Already registering Azure SDK clients in your host? Call `AddBlobStorage()`, `AddQueueStorage()`, `AddTableStorage()` or `AddFileStorage()` with no arguments and Vifaa reuses them, ahead of the shared settings. Without a container, wrap an SDK client directly with `FromClient(...)`.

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

| Package | Inject | Guide |
| --- | --- | --- |
| [Vifaa.ServiceBus](src/Vifaa.ServiceBus/) | `IServiceBusMessagingClient` | [Service Bus](docs/servicebus.md) |
| [Vifaa.KeyVault](src/Vifaa.KeyVault/) | `IKeyVaultSecretClient` | [Key Vault](docs/keyvault.md) |
| [Vifaa.CosmosDB](src/Vifaa.CosmosDB/) | `ICosmosItemClient` | [Cosmos DB](docs/cosmosdb.md) |

## Connecting to Azure

- **Prefer managed identity.** For storage, configure the SDK client with a credential and hand it to Vifaa; a storage service URI on its own does not sign you in. Service Bus, Key Vault and Cosmos DB sign in with `DefaultAzureCredential` when you set the namespace, vault or account address.
- **Grant the least access that works.** Keep account keys, connection strings and SAS URLs out of source control, logs and issue reports.
- **Set retry limits on the SDK client you supply.** After a timeout, check whether a write took effect before you repeat it.
- **Test Azure Files against a real share.** Azurite covers Blobs, Queues and Tables only.

Microsoft's [Azure SDK dependency injection guide](https://learn.microsoft.com/dotnet/azure/sdk/dependency-injection) covers host configuration.

## Roadmap

The packages in the table above work today from source. Live Azure Files tests and more end-to-end samples come next.

The services below are planned. Their projects are placeholders with no public API, and they are left out of NuGet packaging.

### Identity, events and data

| Service | Package | First use case |
| --- | --- | --- |
| Microsoft Entra ID | [Vifaa.Identity](src/Vifaa.Identity/) | Configure managed identity credentials for SDK clients |
| Event Grid | [Vifaa.EventGrid](src/Vifaa.EventGrid/) | Publish batches of CloudEvents |
| Event Hubs | [Vifaa.EventHubs](src/Vifaa.EventHubs/) | Stream events and checkpoint consumer progress |
| Azure Managed Redis | [Vifaa.ManagedRedis](src/Vifaa.ManagedRedis/) | Cache values with explicit expiration |
| Data Lake Storage Gen2 | [Vifaa.DataLake](src/Vifaa.DataLake/) | List directories and stream files |

### Observability, search and AI

| Service | Package | First use case |
| --- | --- | --- |
| Azure Monitor | [Vifaa.Monitor](src/Vifaa.Monitor/) | Export traces and metrics to Application Insights |
| Azure AI Search | [Vifaa.Search](src/Vifaa.Search/) | Index documents and page through search results |
| Azure OpenAI | [Vifaa.OpenAI](src/Vifaa.OpenAI/) | Stream responses from configured deployments |
| Document Intelligence | [Vifaa.DocumentIntelligence](src/Vifaa.DocumentIntelligence/) | Extract fields from invoices |
| Speech | [Vifaa.Speech](src/Vifaa.Speech/) | Transcribe audio streams |
| Vision | [Vifaa.Vision](src/Vifaa.Vision/) | Extract text from images |

## Moving from AzureStorage.Standard

Vifaa is the new name and home of the `AzureStorage.Standard` packages. The [migration guide](docs/migration.md) lists the new package names and namespaces.

## Contributing

Bug reports, fixes and new services are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) to build and test the project, and [SECURITY.md](SECURITY.md) before reporting a security problem.

## License

Vifaa is released under the [MIT license](LICENSE) and maintained by [Isaiah Clifford Opoku](https://github.com/Clifftech123). It is an independent community project, not affiliated with Microsoft.
