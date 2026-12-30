# Vifaa.DataLake

A small, injectable client for Azure Data Lake Storage Gen2. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.DataLake
```

The storage account must have the **hierarchical namespace** enabled. For other accounts, use [Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs).

## Register

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddDataLakeStorage();
```

## Use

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

## What you can do

- Create, list and delete file systems
- Create and delete directories, and list what is in them, one level or all levels
- Upload from a stream or bytes, and stream downloads
- Rename and move files and directories without copying
- Read file details, check what exists and delete files

See the [Data Lake guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/datalake.md) for every method with an example. The Azurite emulator does not support Data Lake Storage.

## Permissions and costs

With managed identity, give the application the **Storage Blob Data Contributor** role, or **Storage Blob Data Reader** if it only reads. An account key needs no role.

You pay for stored data and for operations. Reads and writes are billed for every 4 MiB, and a rename costs far more than a write. The guide has the details.

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) · [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files) · [Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
