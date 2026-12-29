# Vifaa.Files

A small, injectable client for Azure Files. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Files
```

## Register

```csharp
using Vifaa;
using Azure.Storage.Files.Shares;

builder.Services.AddVifaa()
    .AddFiles(_ => new ShareServiceClient(connectionString));
```

## Use

```csharp
using Vifaa.Files;

public sealed class InvoiceShare(IFileShareClient files)
{
    public async Task SaveAsync(string name, Stream content, CancellationToken token)
    {
        await files.CreateShareIfNotExistsAsync("finance", token);
        await files.CreateDirectoryIfNotExistsAsync("finance", "invoices", token);
        await files.UploadFileAsync("finance", $"invoices/{name}", content, cancellationToken: token);
    }
}
```

The Azurite emulator does not support Azure Files. Test against a real share.

## What you can do

- Create, list and delete shares, and set their quota
- Create, list and delete directories
- Upload, download, copy and delete files
- Read file properties and set metadata

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) · [Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
