# Azure Blob Storage for .NET with Vifaa

`Vifaa.Blobs` gives your application one injectable client, `IBlobStorageClient`, for Azure Blob Storage. It covers containers, uploads and downloads, properties and tags, versions and snapshots, leases, immutability, append and page blobs, access links and service settings. You don't need to install `Azure.Storage.Blobs` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/blobs/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.Blobs.IBlobStorageClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) | [Package](https://www.nuget.org/packages/Vifaa.Blobs)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.Blobs
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure storage account](https://learn.microsoft.com/azure/storage/common/storage-account-create), or the [Azurite emulator](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) on your computer.

### Register the client

In *Program.cs*, set how to connect, then add Blob Storage:

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddBlobStorage();
```

In Azure, sign in with a managed identity instead, so there are no keys to store. Install `Vifaa.Identity`, set `options.Storage.AccountName`, and call `AddManagedIdentity()`. See [Authentication](https://clifftech123.github.io/Vifaa/docs/identity.html).

If your application already registers a `BlobServiceClient`, call `AddBlobStorage()` with no settings and Vifaa uses it.

## Key concepts

- **Account, containers and blobs.** A storage account holds containers, and a container holds blobs. Container names are lowercase; blob names can contain `/` to look like folders.
- **One client.** `IBlobStorageClient` works on the whole account. Each method takes the container and blob names, so you register it once and inject it anywhere.
- **Safe by default.** Uploads can refuse to overwrite, listings stream one page at a time, and SAS tokens and keys never appear in messages or logs.
- **Azure settings types.** Large settings, such as service properties and HTTP headers, use the Azure SDK types, so every option the service has is there.

## Examples

### Upload and download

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

With `overwrite: false`, the upload fails if the blob already exists and the existing content is untouched. `OpenReadBlobAsync` returns `null` when the blob doesn't exist.

### List blobs and share a link

```csharp
await foreach (var blob in blobs.GetBlobsAsync("reports", prefix: "2026/", cancellationToken))
{
    Uri link = blobs.GenerateBlobSasUri("reports", blob.Name, TimeSpan.FromHours(1));
}
```

## Troubleshooting

A failed request throws `AzureStorageException`, in the `Vifaa` namespace. `StatusCode` holds the HTTP status and `ErrorCode` the Azure error code, such as `BlobNotFound` or `ContainerAlreadyExists`. A failed sign-in has the error code `AuthenticationFailed`; status 403 means the sign-in worked but the identity has no role.

An invalid name or argument throws `ArgumentException` before any request is sent. A SAS link signed with the account key throws `InvalidOperationException` when the client signs in with an identity: use a [link signed with the application identity](https://clifftech123.github.io/Vifaa/docs/blobs/access-links.html) instead.

## Next steps

- [Manage containers](https://clifftech123.github.io/Vifaa/docs/blobs/containers.html)
- [Upload blobs](https://clifftech123.github.io/Vifaa/docs/blobs/upload.html) and [download blobs](https://clifftech123.github.io/Vifaa/docs/blobs/download.html)
- [Create access links](https://clifftech123.github.io/Vifaa/docs/blobs/access-links.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/blobs/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
