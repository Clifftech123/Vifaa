# Manage file systems

A file system is the top-level container of a Data Lake account. This article shows how to create, list, inspect and delete file systems, set their metadata and access policies, and restore deleted ones.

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

## Create a file system

`CreateFileSystemIfNotExistsAsync` creates a private file system. Returns `false` if it already exists.

```csharp
bool created = await lake.CreateFileSystemIfNotExistsAsync("sales");
```

## Check that a file system exists

`FileSystemExistsAsync` checks whether a file system exists.

```csharp
bool exists = await lake.FileSystemExistsAsync("sales");
```

## List file systems

`GetFileSystemsAsync` lists file system names. A file system is the same thing as a blob container.

```csharp
await foreach (string name in lake.GetFileSystemsAsync())
    Console.WriteLine(name);
```

## Get file system properties

`GetFileSystemDetailsAsync` reads the public access, lease state, holds and metadata of a file system.

```csharp
DataLakeFileSystemDetails fileSystem = await lake.GetFileSystemDetailsAsync("raw");
```

## Set file system metadata

`SetFileSystemMetadataAsync` replaces the metadata of a file system.

```csharp
await lake.SetFileSystemMetadataAsync("raw", new Dictionary<string, string> { ["team"] = "analytics" });
```

## Get the access policy

`GetFileSystemAccessPolicyAsync` reads the stored access policies and public access level of a file system.

```csharp
FileSystemAccessPolicy policy = await lake.GetFileSystemAccessPolicyAsync("raw");
```

## Set the access policy

`SetFileSystemAccessPolicyAsync` replaces the stored access policies, up to 5.

```csharp
await lake.SetFileSystemAccessPolicyAsync("raw", new[] {
    new DataLakeSignedIdentifier {
        Id = "read-only",
        AccessPolicy = new DataLakeAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "rl" }
    }
});
```

## Delete a file system

`DeleteFileSystemAsync` deletes a file system and everything in it. Returns `false` if there was none.

```csharp
bool deleted = await lake.DeleteFileSystemAsync("old-sales");
```

## List deleted file systems

`GetDeletedFileSystemsAsync` lists soft-deleted file systems that can still be restored.

```csharp
await foreach (DataLakeDeletedFileSystem deleted in lake.GetDeletedFileSystemsAsync())
    Console.WriteLine($"{deleted.Name} {deleted.VersionId}");
```

## Restore a deleted file system

`UndeleteFileSystemAsync` restores a soft-deleted file system.

```csharp
await lake.UndeleteFileSystemAsync(deleted.Name, deleted.VersionId);
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
