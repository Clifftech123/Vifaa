# Vifaa.Blobs

A small, injectable client for Azure Blob Storage. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Blobs
```

## Register

```csharp
using Azure.Storage.Blobs;
using Vifaa;

builder.Services.AddVifaa()
    .AddBlobs(_ => new BlobServiceClient(connectionString));
```

## Use

```csharp
using Vifaa.Blobs;

public sealed class ReportStore(IBlobClient blobs)
{
    public async Task SaveAsync(string name, Stream content, CancellationToken token)
    {
        await blobs.CreateContainerIfNotExistsAsync("reports", token);
        await blobs.UploadBlobAsync("reports", name, content, "application/pdf", overwrite: false, token);
    }

    public Task<Stream> OpenAsync(string name, CancellationToken token) =>
        blobs.DownloadBlobAsync("reports", name, token);
}
```

With `overwrite: false`, the upload fails if the blob already exists and the existing content is untouched.

## What you can do

- Upload from a stream, bytes or a file, and download to any of them
- List, copy, move, rename and delete blobs
- Create, list and delete containers
- Read and set metadata, content type and access tier
- Create and list snapshots
- Generate SAS tokens and URLs

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables) · [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
