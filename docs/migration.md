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
| `BlobDetails`, `BlobContainerDetails`, `BlobAccessTier`, `BlobAccessPermissions` | `Vifaa.Blobs.Models` |
| `IQueueStorageClient`, `QueueStorageClient` | `Vifaa.Queues` |
| `QueueMessageDetails` | `Vifaa.Queues.Models` |
| `IFileShareClient`, `FileShareClient` | `Vifaa.Files` |
| `FileShareItem` | `Vifaa.Files.Models` |
| `ITableClient`, `TableClient` | `Vifaa.Tables` |
| `ITableEntity`, `TableEntity`, `TableTransactionAction` | `Vifaa.Tables.Models` |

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

## All packages

- `RetryOptions` is now `VifaaRetryOptions`, so it no longer clashes with `Azure.Core.RetryOptions`.
- Names that Azure would not accept are rejected with `ArgumentException` before a request is sent.
- A file path can no longer start or end with a slash.
- Tables: deleting through a transaction now fails if the entity changed since it was read.
- Blob uploads return `BlobUploadResult` with the ETag. A blob name can no longer start or end with a slash,
  and a file share path segment can no longer end with a dot.
- `GetBlobUri` no longer includes the SAS token the client connects with. Use `GenerateBlobSasUri` to share a blob.
- Tables: `UpdateEntityAsync` and transaction updates now use the entity's ETag instead of overwriting any version.
  Pass `"*"` to overwrite. A stored value that does not fit its property now throws instead of being skipped.
  Enum and decimal properties are stored as text.
