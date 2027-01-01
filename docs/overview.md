# What is Vifaa?

Vifaa is a set of .NET packages for using Azure services from your applications. Each package covers one Azure service and gives you one client to register and inject. You don't install the Azure SDK package of that service beside it: Vifaa maps everything an application can do with the service.

Whether you upload files to Blob Storage, read secrets from Key Vault or process events from Event Hubs, every client works the same way:

- You register it with one `Add...()` method at startup.
- It checks its settings at startup, so a missing setting stops the application before it takes any traffic.
- It throws one exception type, `AzureServiceException`, with the HTTP status and the error code of the service.
- It never writes secrets, keys or SAS tokens into messages or logs.

## Use Vifaa in your application

1. **Install the packages.** Install `Vifaa.Core` and the package of each service you use. See [Get started](get-started.md).
2. **Set up sign-in.** In Azure, sign in with a managed identity, so there are no keys to store. See [Authentication](identity.md).
3. **Register and inject the clients.** Call `AddVifaa()`, then the `Add...()` method of each service, and inject its interface. See [Configuration](configuration.md).

## Packages

| Service | Package | Client |
| --- | --- | --- |
| [Azure Blob Storage](blobs/index.md) | `Vifaa.Blobs` | `IBlobStorageClient` |
| [Azure Cosmos DB](cosmosdb/index.md) | `Vifaa.CosmosDB` | `ICosmosItemClient`, `ICosmosManagementClient` |
| [Azure Data Lake Storage](datalake/index.md) | `Vifaa.DataLake` | `IDataLakeStorageClient` |
| [Azure Event Grid](eventgrid/index.md) | `Vifaa.EventGrid` | `IEventGridPublishingClient`, `IEventGridNamespaceClient` |
| [Azure Event Hubs](eventhubs/index.md) | `Vifaa.EventHubs` | `IEventHubsSendingClient`, `IEventHubsProcessingClient`, `IEventHubsReadingClient` |
| [Azure Files](files/index.md) | `Vifaa.Files` | `IFileStorageClient` |
| [Azure Key Vault](keyvault/index.md) | `Vifaa.KeyVault` | `IKeyVaultSecretClient`, `IKeyVaultKeyClient`, `IKeyVaultCertificateClient` |
| [Azure Managed Redis](managedredis/index.md) | `Vifaa.ManagedRedis` | `IManagedRedisCacheClient` |
| [Azure Notification Hubs](notificationhubs/index.md) | `Vifaa.NotificationHubs` | `INotificationHubsPushClient`, `INotificationHubsInstallationClient` |
| [Azure Queue Storage](queues/index.md) | `Vifaa.Queues` | `IQueueStorageClient` |
| [Azure Service Bus](servicebus/index.md) | `Vifaa.ServiceBus` | `IServiceBusMessagingClient`, `IServiceBusManagementClient` |
| [Azure SignalR Service](signalr/index.md) | `Vifaa.SignalR` | `ISignalRMessagingClient` |
| [Azure Table Storage](tables/index.md) | `Vifaa.Tables` | `ITableStorageClient` |
| [Azure Web PubSub](webpubsub/index.md) | `Vifaa.WebPubSub` | `IWebPubSubMessagingClient` |

`Vifaa.Identity` has no client. It sets up the sign-in that all the clients share.

All packages support .NET 8, 9, 10 and 11, and .NET Standard 2.1.

## Next steps

- [Get started](get-started.md)
- The **API reference**, in the top bar, lists every client, model and option.
