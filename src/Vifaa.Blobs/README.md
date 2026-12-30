# Vifaa.Blobs

A small, injectable client for Azure Blob Storage. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Blobs
```

## Register

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddBlobStorage();
```

## Use

```csharp
using Vifaa.Blobs;

public sealed class ReportStore(IBlobStorageClient blobs)
{
    public async Task SaveAsync(string name, Stream content, CancellationToken cancellationToken)
    {
        await blobs.CreateContainerIfNotExistsAsync("reports", cancellationToken);
        await blobs.UploadBlobAsync("reports", name, content, "application/pdf", overwrite: false, cancellationToken);
    }

    public Task<Stream?> OpenAsync(string name, CancellationToken cancellationToken) =>
        blobs.OpenReadBlobAsync("reports", name, cancellationToken);
}
```

With `overwrite: false`, the upload fails if the blob already exists and the existing content is untouched.

## What you can do

- Upload from a stream, bytes or a file, and read back as a stream, bytes or a file
- List blobs as a stream, so large containers never have to fit in memory
- Copy, move, rename and delete blobs
- Create, list and delete containers
- Read and set metadata, content type and access tier
- Create and list snapshots
- Create temporary SAS links

## Listing and links

```csharp
await foreach (var blob in blobs.GetBlobsAsync("reports", prefix: "2026/", cancellationToken))
{
    Uri link = blobs.GenerateBlobSasUri("reports", blob.Name, TimeSpan.FromHours(1));
}
```

Creating a SAS link needs a client that signs in with the account key.

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`. `OpenReadBlobAsync` and `DownloadBlobAsBytesAsync` return `null` for a blob that does not exist; `GetBlobDetailsAsync` and `GetBlobMetadataAsync` throw.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables) · [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).

See the [Blobs guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/blobs.md) for every method with an example.
