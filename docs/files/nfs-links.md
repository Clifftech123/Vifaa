# Create NFS links

On NFS shares, a file can have hard links and symbolic links. This article shows how to create them and read where a symbolic link points.

## Prerequisites

- The `Vifaa.Files` package, with `IFileStorageClient` registered as shown in the [Azure Files overview](index.md). In the examples, `files` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.Files;        // IFileStorageClient
using Vifaa.Files.Models; // FileStorageItem, FileStorageDetails
using Azure.Storage.Files.Shares.Models; // ShareFileHttpHeaders, ShareServiceProperties and the other large Azure settings
using Azure.Storage.Sas;                  // AccountSasPermissions, for account links
```

## Create a hard link

Use `CreateHardLinkAsync`. On an NFS share, gives a file a second path. Both name the same data.

```csharp
await files.CreateHardLinkAsync("nfs-data", "current/config.yaml", "releases/42/config.yaml");
```

## Create a symbolic link

Use `CreateSymbolicLinkAsync`. On an NFS share, creates a link that points to a path.

```csharp
await files.CreateSymbolicLinkAsync("nfs-data", "current", "releases/42");
```

## Read a symbolic link

`GetSymbolicLinkTargetAsync` reads where a symbolic link points.

```csharp
string target = await files.GetSymbolicLinkTargetAsync("nfs-data", "current");
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
