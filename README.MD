<p align="center">
  <img src="assets/brand/banner.png" width="100%" alt="Azlume — The .NET community toolkit for Azure">
</p>

<p align="center">
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-0E7490"></a>
  <img alt="In development" src="https://img.shields.io/badge/status-in_development-5145CD">
  <img alt=".NET 8, 9 and 10" src="https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010-512BD4">
  <img alt=".NET Standard 2.1" src="https://img.shields.io/badge/.NET_Standard-2.1-2563EB">
</p>

<p align="center">
  <a href="#quick-start">Quick start</a> ·
  <a href="#packages">Packages</a> ·
  <a href="#dependency-injection">Dependency injection</a> ·
  <a href="#roadmap">Roadmap</a> ·
  <a href="#contributing">Contributing</a>
</p>

# Azlume

Azlume is an independent, open-source .NET toolkit for Azure services. It gives your application small, injectable clients for everyday operations while keeping the official Azure SDK available when you need more control.

The first four integrations cover **Blob Storage, Queue Storage, Table Storage and Azure Files**. Choose the packages your application needs. A worker that reads queues can use Azlume.Queues without pulling in the Blob, Table or Files clients.

> **Development status** · The Azlume packages have not yet been published to NuGet.org. You can run the local example or reference individual modules from source.

## Quick start

Upload a small text file, read it back and verify its contents locally. The sample creates a uniquely named container and removes it when the run finishes. You do not need an Azure account.

### 1. Start local storage

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Node.js. Run [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) in a separate terminal. This command keeps test data in memory.

```sh
npx --yes azurite@3.35.0 --silent --inMemoryPersistence --skipApiVersionCheck --disableTelemetry
```

### 2. Run the example

From the repository root, run the following commands.

```sh
dotnet restore Azlume.sln
dotnet run --project samples/Azlume.Sample
```

A successful run prints **Hello from Azlume**. If the connection fails, check that Azurite is listening on the default Blob port, 10000.

### 3. Read the code

Here is the upload and download portion of the [complete sample](samples/Azlume.Sample/Program.cs). The sample creates the container before this step.

```csharp
const string key = "hello.txt";
var bytes = "Hello from Azlume"u8.ToArray();

await blobs.UploadBlobAsync(container, key, bytes, overwrite: false);
var downloaded = await blobs.DownloadBlobAsBytesAsync(container, key);
```

With `overwrite: false`, the Blob client asks the storage service to create the object only if the key is free. If another writer created it first, the operation fails and the existing content stays intact.

## Packages

| Package | Use it to | Inject |
| --- | --- | --- |
| [Azlume.Blobs](src/Azlume.Blobs/) | Upload and stream objects, manage containers, metadata and snapshots | `IBlobClient` |
| [Azlume.Queues](src/Azlume.Queues/) | Send, receive and peek at messages, update visibility and delete processed messages | `IQueueClient` |
| [Azlume.Tables](src/Azlume.Tables/) | Query entities, apply conditional updates and submit table transactions | `ITableClient` |
| [Azlume.Files](src/Azlume.Files/) | Manage file shares, directories, file transfers and metadata | `IFileShareClient` |
| [Azlume.Core](src/Azlume.Core/) | Share contracts, configuration, registration and error types | Included by each service package |

### Use a module before publication

From the repository root, add a project reference to your application. Replace the application path with your own.

```sh
dotnet add path/to/MyApp.csproj reference src/Azlume.Queues/Azlume.Queues.csproj
```

To build the individual NuGet packages for a local feed, run `dotnet pack Azlume.sln -c Release -o artifacts`. Choose the version shown in the generated package filename.

## Dependency injection

Register only the modules you use. This example assumes an ASP.NET Core application referencing Azlume.Blobs and Azlume.Queues. Both clients connect to the local emulator.

```csharp
using Azlume;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;

var builder = WebApplication.CreateBuilder(args);
const string localStorage = "UseDevelopmentStorage=true";

builder.Services.AddAzlume()
    .AddBlobs(_ => new BlobServiceClient(localStorage))
    .AddQueues(_ => new QueueServiceClient(localStorage));
```

An application service can now depend on the queue interface and pass cancellation through to the SDK.

```csharp
using Azlume.Queues;

public sealed class OrderPublisher(IQueueClient queues)
{
    public Task PublishAsync(string queueName, string orderId, CancellationToken token) =>
        queues.SendMessageAsync(queueName, orderId, cancellationToken: token);
}
```

Supply the queue name from application configuration and create the queue before publishing. The native `QueueServiceClient` is also available through dependency injection.

Already registering Azure clients in your host? Call `AddBlobs()`, `AddQueues()`, `AddTables()` or `AddFiles()` without a factory to reuse the matching registered SDK service client. Each adapter also exposes `FromClient(...)` for applications that construct their own dependencies.

## Connecting to Azure

- Prefer a managed identity for deployed workloads where supported. Configure the native SDK client with the appropriate credential for that service, then pass the client to Azlume. A service URI by itself does not authenticate the application.
- Grant only the permissions needed for the operation. Keep account keys, connection strings and SAS URLs out of source control, logs and issue reports.
- Set retry limits on the SDK client you supply. Azlume uses the SDK retry pipeline. Check whether a write already took effect before repeating it after a timeout.
- Azurite covers Blobs, Queues and Tables. Validate Azure Files separately, especially permissions and concurrent writes. The Blob create-only guarantee described above is specific to Blob uploads.

See Microsoft’s [Azure SDK dependency injection guide](https://learn.microsoft.com/dotnet/azure/sdk/dependency-injection) for host configuration.

## Roadmap

The [four storage integrations](#packages) are available in source. Next steps include live Azure Files tests and end-to-end storage examples.

Each planned integration has its own project. These projects contain no service implementation yet and are excluded from NuGet packaging. The order below reflects proposed priorities.

### First priorities

- [ ] **Service Bus** · [Azlume.ServiceBus](src/Azlume.ServiceBus/) — Send messages and settle deliveries from queues and subscriptions.
- [ ] **Key Vault** · [Azlume.KeyVault](src/Azlume.KeyVault/) — Read versioned secrets without logging values.
- [ ] **App Configuration** · [Azlume.AppConfiguration](src/Azlume.AppConfiguration/) — Load settings by key prefix and label.
- [ ] **Cosmos DB** · [Azlume.CosmosDB](src/Azlume.CosmosDB/) — Read items by partition key and page through queries.

### Identity, events and data

- [ ] **Microsoft Entra ID** · [Azlume.Identity](src/Azlume.Identity/) — Configure managed identity credentials for SDK clients.
- [ ] **Event Grid** · [Azlume.EventGrid](src/Azlume.EventGrid/) — Publish batches of CloudEvents.
- [ ] **Event Hubs** · [Azlume.EventHubs](src/Azlume.EventHubs/) — Stream events and checkpoint consumer progress.
- [ ] **Azure Managed Redis** · [Azlume.ManagedRedis](src/Azlume.ManagedRedis/) — Cache values with explicit expiration.
- [ ] **Data Lake Storage Gen2** · [Azlume.DataLake](src/Azlume.DataLake/) — List directories and stream files.

### Communication and hosting

- [ ] **Azure SignalR Service** · [Azlume.SignalR](src/Azlume.SignalR/) — Send updates to users and groups.
- [ ] **Web PubSub** · [Azlume.WebPubSub](src/Azlume.WebPubSub/) — Manage group membership and broadcast messages.
- [ ] **Communication Services** · [Azlume.CommunicationServices](src/Azlume.CommunicationServices/) — Send email and SMS and track delivery.
- [ ] **Notification Hubs** · [Azlume.NotificationHubs](src/Azlume.NotificationHubs/) — Target push notifications by tag.
- [ ] **Azure Functions** · [Azlume.Functions](src/Azlume.Functions/) — Register service clients in isolated workers.

### Observability, search and AI

- [ ] **Azure Monitor** · [Azlume.Monitor](src/Azlume.Monitor/) — Export application traces and metrics to Application Insights.
- [ ] **Azure AI Search** · [Azlume.Search](src/Azlume.Search/) — Index documents and page through search results.
- [ ] **Azure OpenAI** · [Azlume.OpenAI](src/Azlume.OpenAI/) — Stream responses from configured deployments.
- [ ] **Document Intelligence** · [Azlume.DocumentIntelligence](src/Azlume.DocumentIntelligence/) — Extract fields from invoices.
- [ ] **Speech** · [Azlume.Speech](src/Azlume.Speech/) — Transcribe audio streams.
- [ ] **Vision** · [Azlume.Vision](src/Azlume.Vision/) — Extract text from images.

## Contributing

Start with a use case, a failing test or a documentation correction. For a new service, describe the Azure SDK operation, the repeated work Azlume could remove and how contributors can test it safely.

With Azurite running, execute the checks from the repository root.

```sh
dotnet build Azlume.sln -c Release
dotnet test Azlume.sln -c Release --no-build --filter Category=Unit
dotnet test Azlume.sln -c Release --no-build --filter Category=Integration
```

Use a disposable emulator for integration tests. They create and delete test resources. For ordinary bugs, [open an issue](https://github.com/Clifftech123/Azlume/issues) with the affected module, runtime and a minimal reproduction. Keep security-sensitive details private.

## License

Azlume is maintained by [Isaiah Clifford Opoku](https://github.com/Clifftech123) and released under the [MIT license](LICENSE). It is an independent community project, unaffiliated with Microsoft.
