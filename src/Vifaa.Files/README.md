# Azure Files for .NET with Vifaa

`Vifaa.Files` gives your application one injectable client, `IFileStorageClient`, for Azure Files. It manages shares, directories and files, ranges, snapshots, leases, open handles, Windows permissions, NFS links and access links. You don't need to install `Azure.Storage.Files.Shares` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/files/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.Files.IFileStorageClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files) | [Package](https://www.nuget.org/packages/Vifaa.Files)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.Files
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure storage account](https://learn.microsoft.com/azure/storage/common/storage-account-create) with a file share. The Azurite emulator does not support Azure Files.

### Register the client

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddFileStorage();
```

The client connects with a connection string, an account key or a SAS token through `StorageOptions`; keep them out of source control. It doesn't use the managed identity from `Vifaa.Identity`, because over the REST API an identity [ignores the permissions on files and folders](https://learn.microsoft.com/azure/storage/files/authorize-oauth-rest). To use one anyway, register a `ShareServiceClient` yourself and call `AddFileStorage()` with no settings.

## Key concepts

- **Shares, directories and files.** A storage account holds shares; a share holds directories and files, like a network drive that SMB and NFS clients can also mount.
- **Paths.** Every method takes the share name and a path relative to the share, with `/` between parts.
- **Handles.** A file open in an SMB client has a handle. A file with open handles can be locked; list and close them when you need to.
- **Snapshots.** A share snapshot keeps a read-only copy of the whole share, from which single files can be read.

## Examples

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

## Troubleshooting

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Manage file shares](https://clifftech123.github.io/Vifaa/docs/files/shares.html)
- [Manage directories](https://clifftech123.github.io/Vifaa/docs/files/directories.html)
- [Upload and download files](https://clifftech123.github.io/Vifaa/docs/files/upload-download.html)
- [Write files in ranges](https://clifftech123.github.io/Vifaa/docs/files/ranges.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/files/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
