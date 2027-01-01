# Azure Data Lake Storage for .NET with Vifaa

`Vifaa.DataLake` gives your application one injectable client, `IDataLakeStorageClient`, for Azure Data Lake Storage. It manages file systems, directories and files, with one-step renames and moves, access control lists, leases, tags, appends, queries and access links. You don't need to install `Azure.Storage.Files.DataLake` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/datalake/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.DataLake.IDataLakeStorageClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.DataLake) | [Package](https://www.nuget.org/packages/Vifaa.DataLake)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.DataLake
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure storage account](https://learn.microsoft.com/azure/storage/common/storage-account-create) with the [hierarchical namespace](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-namespace) enabled. For an account without it, use `Vifaa.Blobs`. The Azurite emulator does not support it.

### Register the client

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddDataLakeStorage();
```

In Azure, sign in with a managed identity instead, so there are no keys to store. Install `Vifaa.Identity`, set `options.Storage.AccountName`, and call `AddManagedIdentity()`. See [Authentication](https://clifftech123.github.io/Vifaa/docs/identity.html). A connection string, an account key or a SAS token also work through `StorageOptions`; keep them out of source control. If your application already registers a `DataLakeServiceClient`, call `AddDataLakeStorage()` with no settings and Vifaa uses it.

## Key concepts

- **File systems, directories and files.** A file system holds real directories, which can be renamed, moved or deleted in one step however many files they hold.
- **Atomic batches.** Write a set of files under a temporary directory, then rename the directory. Readers see all of the files or none of them.
- **Access control lists.** Each file and directory has an owner, a group and POSIX-style permissions, and can have access control lists for other users and groups.
- **Paths.** Paths are case-sensitive and use `/`.

## Examples

Write a set of files under a temporary directory, then rename the directory. Readers see all of the files or none of them.

```csharp
using Vifaa.DataLake;

public sealed class ExportStore(IDataLakeStorageClient lake)
{
    public async Task PublishAsync(string run, Stream orders, Stream refunds, CancellationToken cancellationToken)
    {
        await lake.UploadFileAsync("sales", $"staging/{run}/orders.csv", orders, "text/csv", cancellationToken: cancellationToken);
        await lake.UploadFileAsync("sales", $"staging/{run}/refunds.csv", refunds, "text/csv", cancellationToken: cancellationToken);
        await lake.RenameDirectoryAsync("sales", $"staging/{run}", $"published/{run}", cancellationToken);
    }
}
```

## Troubleshooting

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Manage file systems](https://clifftech123.github.io/Vifaa/docs/datalake/file-systems.html)
- [Manage directories and paths](https://clifftech123.github.io/Vifaa/docs/datalake/directories.html)
- [Upload and download files](https://clifftech123.github.io/Vifaa/docs/datalake/upload-download.html)
- [Write files in steps](https://clifftech123.github.io/Vifaa/docs/datalake/write-in-steps.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/datalake/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
