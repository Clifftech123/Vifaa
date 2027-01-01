# Rename, move and delete

With the hierarchical namespace, renaming or moving a directory is one step, however many files it holds. This article shows how to rename, move and delete files and directories.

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

## Rename a file

`RenameFileAsync` gives a file a new path, creating missing directories. An existing file is kept unless you pass `overwrite: true`.

Use it to replace a file that others are reading. They get the old content until the new content is complete:

```csharp
using (Stream content = File.OpenRead("prices.csv"))
    await lake.UploadFileAsync("sales", "prices.csv.tmp", content, "text/csv");

await lake.RenameFileAsync("sales", "prices.csv.tmp", "prices.csv", overwrite: true);
```

## Move a file

`MoveFileAsync` moves a file to another file system in the same account, without copying it.

```csharp
await lake.MoveFileAsync("inbox", "march.csv", "sales", "raw/2026/march.csv");
```

## Rename a directory

`RenameDirectoryAsync` gives a directory and everything in it a new path, in one atomic step, however many files it holds. It never replaces what is at the new path: that gives an error such as `PathAlreadyExists`.

```csharp
await lake.RenameDirectoryAsync("sales", "staging/run-42", "published/run-42");
```

## Move a directory

`MoveDirectoryAsync` moves a directory to another file system in the same account, with the same rules.

```csharp
await lake.MoveDirectoryAsync("inbox", "march", "sales", "raw/2026/march");
```

## Delete a file

`DeleteFileAsync` deletes a file. Returns `false` if there was none. A directory at the path is left alone.

```csharp
bool deleted = await lake.DeleteFileAsync("sales", "notes.txt");
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
