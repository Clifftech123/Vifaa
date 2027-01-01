<p align="center">
  <img src="assets/brand/banner.png" width="100%" alt="Vifaa: the .NET toolkit for Azure">
</p>

<p align="center">
  <a href="https://github.com/Clifftech123/Vifaa/actions/workflows/ci.yml"><img alt="Build status" src="https://img.shields.io/github/actions/workflow/status/Clifftech123/Vifaa/ci.yml?branch=main&label=build&labelColor=2B3037"></a>
  <img alt=".NET 8, 9, 10 and 11" src="https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-D9742D?labelColor=2B3037">
  <img alt=".NET Standard 2.1" src="https://img.shields.io/badge/.NET_Standard-2.1-D9742D?labelColor=2B3037">
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-12726B?labelColor=2B3037"></a>
</p>

<p align="center">
  <a href="#install">Install</a> ·
  <a href="#quick-start">Quick start</a> ·
  <a href="#packages">Packages</a> ·
  <a href="https://clifftech123.github.io/Vifaa/">Documentation</a> ·
  <a href="#contributing">Contributing</a>
</p>

**Vifaa** is the .NET toolkit for Azure. Stop writing the same Azure code in every project: Vifaa gives you one ready client for each service, with the methods you need already written, and sign-in, retries and errors handled for you. Start with `Vifaa.Core`, then add the services you use.

## Install

**1. Install the core package.** Every service is built on it.

```sh
dotnet add package Vifaa.Core
```

**2. Add the services you need.** For example:

```sh
dotnet add package Vifaa.Blobs
dotnet add package Vifaa.Queues
dotnet add package Vifaa.KeyVault
```

See [all packages](#packages).

All packages support .NET 8, 9, 10 and 11, and .NET Standard 2.1.

## Quick start

**1. Register the service.**

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddBlobStorage();
```

**2. Inject the client and use it.**

```csharp
using Vifaa.Blobs;

public sealed class ReportStore(IBlobStorageClient blobs)
{
    public async Task SaveAsync(string name, byte[] report, CancellationToken cancellationToken)
    {
        await blobs.CreateContainerIfNotExistsAsync("reports", cancellationToken);
        await blobs.UploadBlobAsync("reports", name, report, overwrite: false, cancellationToken: cancellationToken);
    }

    public Task<byte[]?> ReadAsync(string name, CancellationToken cancellationToken) =>
        blobs.DownloadBlobAsBytesAsync("reports", name, cancellationToken);
}
```

With `overwrite: false`, the upload fails if the name is already taken, so nothing is replaced by accident.

## Packages

| Package | What it does | Use |
| --- | --- | --- |
| [Vifaa.Core](src/Vifaa.Core/) | The main package: setup, shared settings, retries and errors | Installed with every service |
| [Vifaa.Blobs](src/Vifaa.Blobs/) | Blobs, containers, tags, versions, leases, immutability, block, append and page blobs, policies and links ([guide](https://clifftech123.github.io/Vifaa/docs/blobs/)) | `IBlobStorageClient` |
| [Vifaa.Queues](src/Vifaa.Queues/) | Send, receive, peek at, update and delete messages; queue and service settings ([guide](https://clifftech123.github.io/Vifaa/docs/queues/)) | `IQueueStorageClient` |
| [Vifaa.Tables](src/Vifaa.Tables/) | Query entities, apply conditional updates and submit transactions; table and service settings ([guide](https://clifftech123.github.io/Vifaa/docs/tables/)) | `ITableStorageClient` |
| [Vifaa.Files](src/Vifaa.Files/) | Shares, directories, files, ranges, snapshots, leases, handles and NFS links ([guide](https://clifftech123.github.io/Vifaa/docs/files/)) | `IFileStorageClient` |
| [Vifaa.DataLake](src/Vifaa.DataLake/) | File systems, directories and files with one-step renames, access control lists, leases and links ([guide](https://clifftech123.github.io/Vifaa/docs/datalake/)) | `IDataLakeStorageClient` |
| [Vifaa.Identity](src/Vifaa.Identity/) | One managed identity or developer sign-in for every client that signs in with an identity ([guide](https://clifftech123.github.io/Vifaa/docs/identity.html)) | `AddManagedIdentity()` |
| [Vifaa.ServiceBus](src/Vifaa.ServiceBus/) | Send, schedule, receive and settle messages, sessions and processing; manage queues, topics and rules ([guide](https://clifftech123.github.io/Vifaa/docs/servicebus/)) | `IServiceBusMessagingClient`, `IServiceBusManagementClient` |
| [Vifaa.EventGrid](src/Vifaa.EventGrid/) | Publish to topics and domains; send to and pull from namespace topics ([guide](https://clifftech123.github.io/Vifaa/docs/eventgrid/)) | `IEventGridPublishingClient`, `IEventGridNamespaceClient` |
| [Vifaa.EventHubs](src/Vifaa.EventHubs/) | Send events, process them with checkpoints, or read them without ([guide](https://clifftech123.github.io/Vifaa/docs/eventhubs/)) | `IEventHubsSendingClient`, `IEventHubsProcessingClient`, `IEventHubsReadingClient` |
| [Vifaa.KeyVault](src/Vifaa.KeyVault/) | Secrets, keys with cryptography, and certificates ([guide](https://clifftech123.github.io/Vifaa/docs/keyvault/)) | `IKeyVaultSecretClient`, `IKeyVaultKeyClient`, `IKeyVaultCertificateClient` |
| [Vifaa.CosmosDB](src/Vifaa.CosmosDB/) | Read, write, patch and batch items, follow the change feed; manage databases and containers ([guide](https://clifftech123.github.io/Vifaa/docs/cosmosdb/)) | `ICosmosItemClient`, `ICosmosManagementClient` |
| [Vifaa.ManagedRedis](src/Vifaa.ManagedRedis/) | Cache values, counters, hashes, lists, sets and sorted sets with expiration; locks ([guide](https://clifftech123.github.io/Vifaa/docs/managedredis/)) | `IManagedRedisCacheClient` |
| [Vifaa.SignalR](src/Vifaa.SignalR/) | Send to users, groups and connections, and manage them ([guide](https://clifftech123.github.io/Vifaa/docs/signalr/)) | `ISignalRMessagingClient` |
| [Vifaa.WebPubSub](src/Vifaa.WebPubSub/) | Send with filters to the hub, groups, users and connections; manage connections and permissions ([guide](https://clifftech123.github.io/Vifaa/docs/webpubsub/)) | `IWebPubSubMessagingClient` |
| [Vifaa.NotificationHubs](src/Vifaa.NotificationHubs/) | Send, schedule and track push notifications; register devices ([guide](https://clifftech123.github.io/Vifaa/docs/notificationhubs/)) | `INotificationHubsPushClient`, `INotificationHubsInstallationClient` |

## Documentation

The [documentation site](https://clifftech123.github.io/Vifaa/) has everything else:

- [Get started](https://clifftech123.github.io/Vifaa/docs/get-started.html): from an empty app to your first upload
- [Authentication](https://clifftech123.github.io/Vifaa/docs/identity.html): sign in with a managed identity, with no keys to store
- [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html): settings, retries, your own SDK clients and error handling
- A guide for each service, and the full [API reference](https://clifftech123.github.io/Vifaa/api/index.html)

Coming from `AzureStorage.Standard`? Follow the [migration guide](https://clifftech123.github.io/Vifaa/docs/migration.html). What changed is in the [changelog](CHANGELOG.md), and a complete program is in the [sample application](samples/Vifaa.Sample/Program.cs).

## Contributing

Bug reports, fixes and new services are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) to build and test the project, and [SECURITY.md](SECURITY.md) before reporting a security problem.

## License

Vifaa is released under the [MIT license](LICENSE) and maintained by [Isaiah Clifford Opoku](https://github.com/Clifftech123). It is an independent community project, not affiliated with Microsoft.
