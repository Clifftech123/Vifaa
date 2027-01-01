# Manage directories and paths

This article shows how to create and delete directories, list the paths under them, and restore deleted paths.

## Prerequisites

- The `Vifaa.DataLake` package, with `IDataLakeStorageClient` registered as shown in the [Azure Data Lake Storage overview](index.md). In the examples, `lake` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.DataLake;        // IDataLakeStorageClient
using Vifaa.DataLake.Models; // DataLakePathItem, DataLakeFileDetails
using Azure.Storage.Files.DataLake.Models; // PathAccessControlItem, PathHttpHeaders and the other large Azure settings
using Azure.Storage.Sas;                      // AccountSasPermissions, for account links
```

## Create a directory

`CreateDirectoryIfNotExistsAsync` creates a directory and any missing ones above it. Returns `false` if the path is taken. An upload creates its own directories, so you only need this for an empty one.

```csharp
bool created = await lake.CreateDirectoryIfNotExistsAsync("sales", "raw/2026");
```

## Check that a directory exists

`DirectoryExistsAsync` checks whether a directory exists. A file at the path gives `false`.

```csharp
bool exists = await lake.DirectoryExistsAsync("sales", "raw/2026");
```

## List paths

`GetPathsAsync` lists files and directories: one level, or everything below with `recursive: true`. Without a directory, it starts at the top. Pages are fetched as you read.

A directory that does not exist throws while you read, with the error code `PathNotFound`. An empty one gives no items.

```csharp
await foreach (DataLakePathItem item in lake.GetPathsAsync("sales", "raw/2026", recursive: true))
    Console.WriteLine($"{item.Path} {(item.IsDirectory ? "directory" : item.Size)}");
```

## Get directory properties

`GetDirectoryDetailsAsync` reads the owner, permissions, times and metadata of a directory.

```csharp
DataLakeDirectoryDetails directory = await lake.GetDirectoryDetailsAsync("raw", "2026/01");
```

## Delete a directory

`DeleteDirectoryAsync` deletes a directory **and everything in it**. Returns `false` if there was none. A file at the path is left alone. If a large delete fails part way, call it again.

```csharp
bool deleted = await lake.DeleteDirectoryAsync("sales", "raw/2020");
```

## List deleted paths

`GetDeletedPathsAsync` lists soft-deleted files and directories that can still be restored.

```csharp
await foreach (DataLakeDeletedPath deleted in lake.GetDeletedPathsAsync("raw", "2026/01"))
    Console.WriteLine($"{deleted.Path} {deleted.DeletionId}");
```

## Restore a deleted path

`UndeletePathAsync` restores a soft-deleted path by its deletion id.

```csharp
await lake.UndeletePathAsync("raw", deleted.Path, deleted.DeletionId);
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
