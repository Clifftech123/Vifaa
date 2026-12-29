# Moving from AzureStorage.Standard to Vifaa

Vifaa replaces the `AzureStorage.Standard` packages. It starts at version 2.0 because the names are breaking changes. It is not on NuGet.org yet, so stay on your current packages until the first release.

## Packages

| Old package | New package |
| --- | --- |
| AzureStorage.Standard.Core | Vifaa.Core |
| AzureStorage.Standard.Blobs | Vifaa.Blobs |
| AzureStorage.Standard.Queues | Vifaa.Queues |
| AzureStorage.Standard.Tables | Vifaa.Tables |
| AzureStorage.Standard.Files | Vifaa.Files |

## Steps

1. Remove the old package and add the new one.
2. Update your `using` lines to the namespaces below.
3. Build, then run your tests against the emulator or a test account.

| Type | Namespace |
| --- | --- |
| `AddVifaa()` and the `Add...()` methods | `Vifaa` |
| `VifaaOptions`, `StorageOptions`, `VifaaRetryOptions`, `AzureStorageException` | `Vifaa` |
| `IBlobStorageClient`, `BlobStorageClient` | `Vifaa.Blobs` |
| `BlobDetails`, `BlobContainerDetails`, `BlobUploadResult`, `BlobAccessTier`, `BlobAccessPermissions` | `Vifaa.Blobs.Models` |
| `IQueueStorageClient`, `QueueStorageClient` | `Vifaa.Queues` |
| `QueueMessageDetails`, `QueueMessageReceipt` | `Vifaa.Queues.Models` |
| `IFileStorageClient`, `FileStorageClient` | `Vifaa.Files` |
| `FileStorageItem`, `FileStorageDetails`, `FileUploadResult` | `Vifaa.Files.Models` |
| `ITableStorageClient`, `TableStorageClient` | `Vifaa.Tables` |
| `ITableStorageEntity`, `TableStorageEntity`, `TableStorageTransactionAction`, `TableStorageTransactionActionType` | `Vifaa.Tables.Models` |
| `TableStorageFilter` | `Vifaa.Tables` |

## Changed behaviour

- `AzureStorageFactory` and `IStorageFactory` are gone. Use `AddVifaa(options => ...)` to configure every storage client in one place, or create the client you need directly.
- `StorageOptions.RetryOptions` is gone. Set `options.Retry` in `AddVifaa(options => ...)`, or pass `VifaaRetryOptions` as the second argument when you create a client directly.
- Every client now throws `ArgumentNullException` for a null name and `ArgumentException` for a blank one.

## Blobs

Names follow the [.NET naming guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/naming-guidelines) and the [Azure SDK guidelines](https://azure.github.io/azure-sdk/dotnet_introduction.html).

| Before | Now |
| --- | --- |
| `IBlobClient`, `AzureBlobClient` | `IBlobStorageClient`, `BlobStorageClient` |
| `BlobItem` (`Container`, `ContentMD5`) | `BlobDetails` (`ContainerName`, `ContentHash`). `Url` and `IsDirectory` are gone |
| `BlobSasPermissions` | `BlobAccessPermissions` |
| `ListContainersAsync`, `ListBlobsAsync`, `ListBlobSnapshotsAsync` | `GetContainersAsync`, `GetBlobsAsync`, `GetBlobSnapshotsAsync`. They stream results: use `await foreach` |
| `GetBlobAsync`, `GetBlobPropertiesAsync` | `GetBlobDetailsAsync` |
| `GetContainerPropertiesAsync`, `GetContainerMetadataAsync` | `GetContainerDetailsAsync` |
| `AddBlobs()` | `AddBlobStorage()` |
| `GetBlobUrlAsync`, `GetBlobUriAsync` | `GetBlobUri` |
| `DownloadBlobAsync` | `OpenReadBlobAsync` |
| `UploadBlobsAsync` | `UploadBlobsFromFilesAsync`, which returns a list |
| `DeleteBlobsAsync` returning text | returns a list |
| `GenerateBlobSasTokenAsync`, `GenerateBlobSasUrlAsync` | `GenerateBlobSasUri` |
| `GenerateContainerSasTokenAsync` | `GenerateContainerSasUri` |
| `sourceContainer`, `destinationContainer` | `sourceContainerName`, `destinationContainerName` |
| `SetBlobAccessTierAsync(..., "Cool")` | `SetBlobAccessTierAsync(..., BlobAccessTier.Cool)` |

`IBlobStorageClient` is no longer disposable, so remove `using` around it.

Also note:

- `OpenReadBlobAsync` returns a forward-only stream. Copy it to a `MemoryStream` if you need to seek.
- To connect with a SAS token or your own endpoint, set it in `StorageOptions` together with `AccountName`.

## Queues

| Before | Now |
| --- | --- |
| `IQueueClient`, `QueueClient` | `IQueueStorageClient`, `QueueStorageClient` |
| `AddQueues()` | `AddQueueStorage()` |
| `ListQueuesAsync` (a list) | `GetQueuesAsync` (use `await foreach`) |
| `GetMessageCountAsync` | `GetApproximateMessageCountAsync` |
| `QueueMessageItem` | `QueueMessageDetails` |
| `MessageBytes` | `GetBytes()`, for messages sent as bytes |
| `QueuesRegistration` | `QueueStorageBuilderExtensions` |
| `SendMessageAsync(queueName, message: ...)` | `messageText:` for text, `messageTexts:` for several, `content:` for bytes |
| `UpdateMessageAsync` returned a message | It returns `QueueMessageReceipt` |
| `SendMessageAsync` and `SendMessagesAsync` returned nothing | They return receipts |
| `DequeueCount` (`int`) | `long` |
| Receive and peek returned `IEnumerable<T>` | `IReadOnlyList<T>` |

Empty messages are now allowed. Names that Azure would not accept are rejected before a request is sent.

The client is no longer `IDisposable`; there was nothing to dispose. Messages are stored the same way as before, so messages already in a queue still read.

## Tables

| Before | Now |
| --- | --- |
| `ITableClient`, `TableClient`, `AddTables()` | `ITableStorageClient`, `TableStorageClient`, `AddTableStorage()` |
| `ITableEntity`, `TableEntity` | `ITableStorageEntity`, `TableStorageEntity`, so they no longer clash with the SDK |
| `InsertEntityAsync` | `AddEntityAsync` |
| `GetEntityAsync` returned `null` | It throws; use `GetEntityIfExistsAsync` |
| `UpdateEntityAsync(..., string eTag = "*")` | `string? ifMatch`, taken from the entity when not set |
| `QueryByPartitionKeyAsync` | `GetPartitionEntitiesAsync` |
| `GetAllEntitiesAsync` | `QueryEntitiesAsync` with no filter |
| `ListTablesAsync`, lists of entities | `GetTablesAsync`, streams (use `await foreach`) |
| `ExecuteBatchAsync` with `TableTransactionAction.Insert(...)` | `SubmitTransactionAsync` with `new TableStorageTransactionAction(TableStorageTransactionActionType.Add, ...)` |
| `DeleteEntityAsync` returned nothing | It returns `bool` |

In a transaction, `Update` merges and `Upsert` replaces. Values stored by the old package still read.

## Files

| Before | Now |
| --- | --- |
| `IFileShareClient`, `FileShareClient`, `AddFiles()` | `IFileStorageClient`, `FileStorageClient`, `AddFileStorage()` |
| `ListSharesAsync`, `ListFilesAndDirectoriesAsync` | `GetSharesAsync`, `GetFilesAndDirectoriesAsync` (streams) |
| `DownloadFileAsync` (a stream in memory) | `OpenReadFileAsync` (streams from Azure) |
| `GetFilePropertiesAsync` returned `null` | `GetFileDetailsAsync` throws |
| `FileShareItem` | `FileStorageItem` from listings, `FileStorageDetails` for one file |
| `CopyFileAsync(sourceShare, ..., destinationShare, ...)` | `sourceShareName`, `destinationShareName`; it now waits for the copy |
| `quotaInGB` | `quotaInGigabytes` |
| `ContentMD5` | `ContentHash` |
| `UploadFileAsync` returned nothing | It returns `FileUploadResult` |

The clients are no longer `IDisposable`; there was nothing to dispose.

## All packages

- `RetryOptions` is now `VifaaRetryOptions`, so it no longer clashes with `Azure.Core.RetryOptions`.
- Names that Azure would not accept are rejected with `ArgumentException` before a request is sent.
- A file path can no longer start or end with a slash.
- Tables: deleting through a transaction now fails if the entity changed since it was read.
- Blob uploads return `BlobUploadResult` with the ETag. A blob name can no longer start or end with a slash,
  and a file share path segment can no longer end with a dot.
- `GetBlobUri` no longer includes the SAS token the client connects with. Use `GenerateBlobSasUri` to share a blob.
- Tables: updates now use the entity's ETag instead of overwriting any version.
  Pass `"*"` to overwrite. A stored value that does not fit its property now throws instead of being skipped.
  Enum and decimal properties are stored as text.
