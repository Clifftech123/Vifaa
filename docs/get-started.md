# Get started with Vifaa

In this quickstart, you add Vifaa to an ASP.NET Core application, register the Blob Storage client and use it to save and read a file.

## Prerequisites

- The [.NET SDK](https://dotnet.microsoft.com/download), version 8 or later.
- An Azure storage account. [Create one](https://learn.microsoft.com/azure/storage/common/storage-account-create), or use the [Azurite emulator](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) on your computer.

## Install the packages

Every service is built on `Vifaa.Core`. Add it, then the package of the service you use:

```sh
dotnet add package Vifaa.Core
dotnet add package Vifaa.Blobs
```

## Register the client

In *Program.cs*, call `AddVifaa()` with the storage settings, then `AddBlobStorage()`:

```csharp
using Vifaa;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddVifaa(options =>
        options.Storage.ConnectionString = builder.Configuration.GetConnectionString("Storage"))
    .AddBlobStorage();
```

Keep the connection string in [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) on your computer, not in source control:

```sh
dotnet user-secrets set "ConnectionStrings:Storage" "<your-connection-string>"
```

## Use the client

Inject `IBlobStorageClient` where you need it:

```csharp
using Vifaa.Blobs;

public sealed class ReportStore(IBlobStorageClient blobs)
{
    public async Task SaveAsync(string name, byte[] report, CancellationToken cancellationToken)
    {
        await blobs.CreateContainerIfNotExistsAsync("reports", cancellationToken);
        await blobs.UploadBlobAsync("reports", name, report, overwrite: false, cancellationToken: cancellationToken);
    }

    public Task<byte[]?> ReadAsync(string name, CancellationToken cancellationToken) =>
        blobs.DownloadBlobAsBytesAsync("reports", name, cancellationToken);
}
```

With `overwrite: false`, the upload fails if the name is already taken, so nothing is replaced by accident. `DownloadBlobAsBytesAsync` returns `null` when the blob doesn't exist.

## Next steps

- [Sign in with a managed identity](identity.md) instead of a connection string.
- [Configure retries and handle errors](configuration.md).
- Read the guide of each service you use, starting with [Azure Blob Storage](blobs/index.md).
