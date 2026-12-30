# Changelog

Notable changes to Vifaa. Versions follow [Semantic Versioning](https://semver.org).

## Unreleased

### Changed

- Renamed the project from AzureStorage.Standard to Vifaa, with new package names and namespaces. See the [migration guide](docs/migration.md).
- Moved each Azure service into its own package under `src/`.
- Moved contracts and models out of Core and into the package that owns them. Core types now live in the `Vifaa` namespace.
- Missing names are rejected the same way by every client.
- New logo, brand colours and documentation.

### Added

- `Vifaa.SignalR`: send updates to users and groups.
- `Vifaa.WebPubSub`: manage group membership, broadcast messages and create client access addresses.
- `Vifaa.CommunicationServices`: send email and SMS and read delivery reports.
- `Vifaa.NotificationHubs`: target push notifications by tag.
- `Vifaa.Functions`: connect with Azure Functions connection settings.
- `Vifaa.ServiceBus`: send messages, and receive and settle them from queues and subscriptions.
- `Vifaa.KeyVault`: read secrets and list their versions, without logging values.
- `Vifaa.CosmosDB`: read items by partition key and page through queries.
- `AzureServiceException`, the base of `AzureStorageException`, for failures of any service.
- `AddVifaa()` with `AddBlobStorage()`, `AddQueueStorage()`, `AddTableStorage()` and `AddFileStorage()` for dependency injection.
- `FromClient(...)` on every client, to wrap an Azure SDK client you configured yourself.
- `VifaaOptions`, one place for the shared retry and storage settings.
- .NET 10 and .NET 11 support.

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
