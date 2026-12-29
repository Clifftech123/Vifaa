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
| `VifaaOptions`, `StorageOptions`, `RetryOptions`, `AzureStorageException` | `Vifaa` |
| `IBlobClient`, `AzureBlobClient` | `Vifaa.Blobs` |
| `BlobItem`, `BlobSasPermissions` | `Vifaa.Blobs.Models` |
| `IQueueClient`, `QueueClient` | `Vifaa.Queues` |
| `QueueMessageItem` | `Vifaa.Queues.Models` |
| `IFileShareClient`, `FileShareClient` | `Vifaa.Files` |
| `FileShareItem` | `Vifaa.Files.Models` |
| `ITableClient`, `TableClient` | `Vifaa.Tables` |
| `ITableEntity`, `TableEntity`, `TableTransactionAction` | `Vifaa.Tables.Models` |

## Changed behaviour

- `AzureStorageFactory` and `IStorageFactory` are gone. Use `AddVifaa(options => ...)` to configure every storage client in one place, or create the client you need directly.
- `StorageOptions.RetryOptions` is gone. Set `options.Retry` in `AddVifaa(options => ...)`, or pass `RetryOptions` as the second argument when you create a client directly.
- SAS methods on `AzureBlobClient` take `Vifaa.Blobs.Models.BlobSasPermissions`. The overloads that took the Azure SDK type are gone.
- Every client now throws `ArgumentNullException` for a null name and `ArgumentException` for a blank one.
