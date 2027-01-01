# Manage directories

This article shows how to create, list, rename and delete directories, and read and set their properties.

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

## Create a directory

`CreateDirectoryIfNotExistsAsync` creates a directory and any missing ones above it.

```csharp
await files.CreateDirectoryIfNotExistsAsync("documents", "reports/2026");
```

## Check that a directory exists

`DirectoryExistsAsync` checks whether a directory exists.

```csharp
bool exists = await files.DirectoryExistsAsync("documents", "reports");
```

## List files and directories

`GetFilesAndDirectoriesAsync` lists what is directly inside a directory.

```csharp
await foreach (FileStorageItem item in files.GetFilesAndDirectoriesAsync("documents", "reports"))
    Console.WriteLine($"{item.Path} {(item.IsDirectory ? "directory" : item.Size)}");
```

## Get directory properties

`GetDirectoryDetailsAsync` reads the times, ETag and metadata of a directory.

```csharp
FileDirectoryDetails directory = await files.GetDirectoryDetailsAsync("documents", "reports");
```

## Set directory metadata

`SetDirectoryMetadataAsync` replaces the metadata of a directory.

```csharp
await files.SetDirectoryMetadataAsync("documents", "reports", new Dictionary<string, string> { ["year"] = "2026" });
```

## Rename a directory

`RenameDirectoryAsync` renames or moves a directory in one step, within the share.

```csharp
await files.RenameDirectoryAsync("documents", "reports/draft", "reports/final");
```

## Delete a directory

`DeleteDirectoryAsync` deletes an empty directory.

```csharp
bool deleted = await files.DeleteDirectoryAsync("documents", "reports/2025");
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
