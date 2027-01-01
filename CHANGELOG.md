# Changelog

Notable changes to Vifaa. Versions follow [Semantic Versioning](https://semver.org).

## 2.0.0

### Changed

- Renamed the project from AzureStorage.Standard to Vifaa, with new package names and namespaces. See the [migration guide](docs/migration.md).
- Moved each Azure service into its own package under `src/`.
- Moved contracts and models out of Core and into the package that owns them. Core types now live in the `Vifaa` namespace.
- Missing names are rejected the same way by every client.
- New logo, brand colours and documentation.
- Blobs, Files and DataLake: upload, delete and metadata methods take an optional `leaseId`; `DeleteShareAsync` takes `includeSnapshots`.
- Tables: `QueryEntitiesAsync` takes `select`, to read only some properties.
- SignalR: `SendToAllAsync` and `SendToGroupAsync` take `excludedConnectionIds` before the cancellation token.
- Web PubSub: `SendToAllAsync` and `SendToGroupAsync` take an OData `filter` before the cancellation token.
- Key Vault: updating the properties of a secret, key or certificate needs the version, as the service does.
- Event Grid: `EventGridPublishingClient.FromClient` takes the schema of the topic.

### Added

- `Vifaa.Identity`: set up a managed identity or a developer sign-in once, for every client that signs in with an identity. With it, storage needs only an account name.
- `Vifaa.EventGrid`: publish CloudEvents or Event Grid schema events to topics and domains, send encoded events, and send to and pull from namespace topics with `IEventGridNamespaceClient`.
- `Vifaa.EventHubs`: send events with a partition key or to a partition, process them with checkpoints, read them without checkpoints with `IEventHubsReadingClient`, and read event hub and partition details.
- `Vifaa.ManagedRedis`: cache typed values, text and bytes with a required expiration; counters, hashes, lists, sets, sorted sets, locks, expirations and published messages.
- `Vifaa.DataLake`: file systems, directories and files with renames and moves in one step, access control lists, tags, leases, appends, queries, soft delete and user delegation links.
- `Vifaa.SignalR`: send to users, groups, connections and everyone, manage connections and groups, and negotiate client connections.
- `Vifaa.WebPubSub`: send with OData filters to the hub, groups, users and connections, manage groups and connections, grant permissions and create client access addresses.
- `Vifaa.NotificationHubs`: send FCM v1, APNs, WNS, Baidu and template notifications to tags, everyone or device tokens, schedule them and read their outcome; register devices with `INotificationHubsInstallationClient`.
- `Vifaa.ServiceBus`: send, schedule, receive, peek, defer and settle messages, sessions and continuous processing; manage queues, topics, subscriptions and rules with `IServiceBusManagementClient`.
- `Vifaa.KeyVault`: secrets with full lifecycle, keys and cryptography with `IKeyVaultKeyClient`, and certificates, issuers and contacts with `IKeyVaultCertificateClient`.
- `Vifaa.CosmosDB`: read, write, patch and batch items, follow the change feed; manage databases, containers, throughput, users and permissions with `ICosmosManagementClient`.
- Blobs: tags, HTTP headers, versions, soft delete, immutability, block, append and page blobs, leases, access policies, service settings, user delegation links and queries.
- Files: share settings, access policies, snapshots, ranges, renames, leases, handles, Windows permissions and NFS links.
- Queues and Tables: metadata, access policies, service settings and statistics; user delegation links for queues.
- `AzureServiceException`, the base of `AzureStorageException`, for failures of any service.
- `AddVifaa()` with `AddBlobStorage()`, `AddQueueStorage()`, `AddTableStorage()` and `AddFileStorage()` for dependency injection.
- `FromClient(...)` on every client, to wrap an Azure SDK client you configured yourself.
- `VifaaOptions`, one place for the shared retry and storage settings.
- .NET 10 and .NET 11 support.
- A documentation site at https://clifftech123.github.io/Vifaa/, with task pages for every service and an API reference.

### Removed

- The Blob SAS overloads that took the Azure SDK permissions type.
- Blobs: clearer names and a smaller API. See `docs/migration.md`.
- Queues: clearer names. `IQueueClient` is now `IQueueStorageClient`. See `docs/migration.md`.
- Tables: `ITableStorageClient` and its own entity types, with streaming queries. See `docs/migration.md`.
- Files: `IFileStorageClient`, with streaming listings and downloads. See `docs/migration.md`.
- `VifaaBuilder.AddClient`, which no package used. `VifaaRegistration` is now `VifaaServiceCollectionExtensions`.
- The setters of `AzureStorageException.StatusCode` and `ErrorCode`.
- `AzureStorageFactory` and `IStorageFactory`, replaced by `AddVifaa(options => ...)`, which configures every storage client in one place.

### Fixed

- Blobs: moving or renaming could delete the source before the copy finished, or delete a blob moved onto itself.
- Blobs: SAS links did not work for clients created from a connection string.
- Blobs: changing the content type removed the stored content hash.
- Blobs: failed batch uploads lost the Azure error code.
- Files: a path containing `..` could read, overwrite or delete files in another directory or share.
- Tables: a partition key containing a quote could return other partitions.
- Tables: updates overwrote newer versions by default, and values that could not be read were silently lost.
- Files: a trailing dot acted on the name without it.
- Blobs: a leading or trailing slash deleted the blob without it, and `GetBlobUri` could include the SAS secret.
- Blobs and Queues: timeouts escaped `AzureStorageException`.
- Tables: `CreateTableIfNotExistsAsync` returned `true` for a table that already existed.
- Files: a copy reported success before Azure had finished it.
- Blobs and Queues: a name containing `/` could reach a different operation and delete the wrong thing. Names are now checked.
- Queues: bytes sent to a queue could not be read back as bytes.
- Queues: failures while sending several messages, or reaching an unreachable service, escaped `AzureStorageException`.
- Blobs: an unreachable service raised `AggregateException` instead of `AzureStorageException`.
- Blobs: moving a blob with snapshots left two copies behind.

## 1.0.0

Released in October 2025 as AzureStorage.Standard.
