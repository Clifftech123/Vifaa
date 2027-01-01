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
  <a href="#configuration">Configuration</a> ·
  <a href="#documentation">Documentation</a> ·
  <a href="#contributing">Contributing</a>
</p>

**Vifaa** is a .NET toolkit for working with Azure. It has everything you need to connect to Azure services and start using them.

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
| [Vifaa.Blobs](src/Vifaa.Blobs/) | Blobs, containers, tags, versions, leases, immutability, block, append and page blobs, policies and links ([guide](docs/blobs.md)) | `IBlobStorageClient` |
| [Vifaa.Queues](src/Vifaa.Queues/) | Send, receive, peek at, update and delete messages; queue and service settings ([guide](docs/queues.md)) | `IQueueStorageClient` |
| [Vifaa.Tables](src/Vifaa.Tables/) | Query entities, apply conditional updates and submit transactions; table and service settings ([guide](docs/tables.md)) | `ITableStorageClient` |
| [Vifaa.Files](src/Vifaa.Files/) | Shares, directories, files, ranges, snapshots, leases, handles and NFS links ([guide](docs/files.md)) | `IFileStorageClient` |
| [Vifaa.DataLake](src/Vifaa.DataLake/) | File systems, directories and files with one-step renames, access control lists, leases and links ([guide](docs/datalake.md)) | `IDataLakeStorageClient` |
| [Vifaa.Identity](src/Vifaa.Identity/) | One managed identity or developer sign-in for every client that signs in with an identity ([guide](docs/identity.md)) | `AddManagedIdentity()` |
| [Vifaa.ServiceBus](src/Vifaa.ServiceBus/) | Send, schedule, receive and settle messages, sessions and processing; manage queues, topics and rules ([guide](docs/servicebus.md)) | `IServiceBusMessagingClient`, `IServiceBusManagementClient` |
| [Vifaa.EventGrid](src/Vifaa.EventGrid/) | Publish to topics and domains; send to and pull from namespace topics ([guide](docs/eventgrid.md)) | `IEventGridPublishingClient`, `IEventGridNamespaceClient` |
| [Vifaa.EventHubs](src/Vifaa.EventHubs/) | Send events, process them with checkpoints, or read them without ([guide](docs/eventhubs.md)) | `IEventHubsSendingClient`, `IEventHubsProcessingClient`, `IEventHubsReadingClient` |
| [Vifaa.KeyVault](src/Vifaa.KeyVault/) | Secrets, keys with cryptography, and certificates ([guide](docs/keyvault.md)) | `IKeyVaultSecretClient`, `IKeyVaultKeyClient`, `IKeyVaultCertificateClient` |
| [Vifaa.CosmosDB](src/Vifaa.CosmosDB/) | Read, write, patch and batch items, follow the change feed; manage databases and containers ([guide](docs/cosmosdb.md)) | `ICosmosItemClient`, `ICosmosManagementClient` |
| [Vifaa.ManagedRedis](src/Vifaa.ManagedRedis/) | Cache values, counters, hashes, lists, sets and sorted sets with expiration; locks ([guide](docs/managedredis.md)) | `IManagedRedisCacheClient` |
| [Vifaa.SignalR](src/Vifaa.SignalR/) | Send to users, groups and connections, and manage them ([guide](docs/signalr.md)) | `ISignalRMessagingClient` |
| [Vifaa.WebPubSub](src/Vifaa.WebPubSub/) | Send with filters to the hub, groups, users and connections; manage connections and permissions ([guide](docs/webpubsub.md)) | `IWebPubSubMessagingClient` |
| [Vifaa.NotificationHubs](src/Vifaa.NotificationHubs/) | Send, schedule and track push notifications; register devices ([guide](docs/notificationhubs.md)) | `INotificationHubsPushClient`, `INotificationHubsInstallationClient` |

## Configuration

Set the connection once, then add the services you use. Settings can come from your app's configuration:

```csharp
builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddBlobStorage()
    .AddQueueStorage();
```

```json
{
  "Vifaa": {
    "Storage": { "ConnectionString": "<your-connection-string>" },
    "Retry": { "MaxRetryAttempts": 5 }
  }
}
```

Keep connection strings and keys in user secrets, environment variables or Key Vault, not in source control. Missing or invalid settings stop the app at startup.

### Managed identity

In Azure, sign in with a managed identity, so there are no keys to store. Install `Vifaa.Identity`, then:

```csharp
builder.Services.AddVifaa(options => options.Storage.AccountName = "contoso")
    .AddManagedIdentity()
    .AddBlobStorage()
    .AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

The [identity guide](docs/identity.md) shows the role each service needs. Azure Files and Notification Hubs connect with a connection string or key.

### Your own Azure SDK client

If your app already registers Azure SDK clients, call the `Add...()` method with no settings and Vifaa uses them.

## Documentation

- A guide for each service is linked in the [packages table](#packages).
- The [sample application](samples/Vifaa.Sample/Program.cs) is a complete program.
- Coming from `AzureStorage.Standard`? Follow the [migration guide](docs/migration.md).
- What changed is in the [changelog](CHANGELOG.md).

## Contributing

Bug reports, fixes and new services are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) to build and test the project, and [SECURITY.md](SECURITY.md) before reporting a security problem.

## License

Vifaa is released under the [MIT license](LICENSE) and maintained by [Isaiah Clifford Opoku](https://github.com/Clifftech123). It is an independent community project, not affiliated with Microsoft.
