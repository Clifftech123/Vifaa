# Vifaa.Files

A small, injectable client for Azure Files. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Files
```

## Register

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddFileStorage();
```

## Use

```csharp
using Vifaa.Files;

public sealed class ReportStore(IFileStorageClient files)
{
    public async Task SaveAsync(string name, Stream report, CancellationToken cancellationToken)
    {
        await files.CreateShareIfNotExistsAsync("documents", cancellationToken);
        await files.UploadFileAsync("documents", $"reports/{name}", report, cancellationToken: cancellationToken);
    }
}
```

## What you can do

- Create, list and delete shares, and set their quota
- Create, list and delete directories
- Upload from a stream or bytes, and stream downloads
- Read details and metadata, copy and delete files

See the [Files guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/files.md) for every method with an example. The Azurite emulator does not support Azure Files.

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) · [Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
