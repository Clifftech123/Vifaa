# Vifaa Data Lake guide

One section per method of `IDataLakeStorageClient`. In the examples, `lake` is that interface.

## Before you start

The storage account must have the [hierarchical namespace](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-namespace) enabled. It gives the account real directories, which can be renamed or deleted in one step. Turn it on when you [create the account](https://learn.microsoft.com/azure/storage/blobs/create-data-lake-storage-account), or [upgrade an existing one](https://learn.microsoft.com/azure/storage/blobs/upgrade-to-data-lake-storage-gen2-how-to). It cannot be turned off again. For accounts without it, use [Vifaa.Blobs](blobs.md).

The Azurite emulator does not support Data Lake Storage, so you need a real storage account.

## Setup

```csharp
using Vifaa;
using Vifaa.DataLake;        // IDataLakeStorageClient
using Vifaa.DataLake.Models; // DataLakePathItem, DataLakeFileDetails

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddDataLakeStorage();
```

To use managed identity, add [Vifaa.Identity](identity.md) and set only the account name:

```csharp
builder.Services.AddVifaa(options => options.Storage.AccountName = "<account>")
    .AddManagedIdentity()
    .AddDataLakeStorage();
```

A configured `DataLakeServiceClient` of the Azure SDK also works: `AddDataLakeStorage(_ => client)`.

The service address can be the `dfs` or the `blob` one. The Azure SDK uses both and works out one from the other, so a firewall must allow both, and private endpoints are [needed for both](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-known-issues#private-endpoints-for-azure-data-lake-storage). It cannot do that for a custom domain.

## Permissions and costs

With **managed identity**, give the application one of these roles on the storage account or on one file system:

| To | Role |
| --- | --- |
| Read and list | Storage Blob Data Reader |
| Also write, rename and delete | Storage Blob Data Contributor |

The Owner and Contributor roles of the account do not give access to the data. For access to single directories, use [access control lists](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-access-control-model).

An **account key** can do everything, so keep it in a secret store. A **SAS token** can be limited. Renaming and moving can need its Move permission as well.

You pay for the data you store and for [operations](https://learn.microsoft.com/azure/storage/blobs/map-rest-apis-transaction-categories):

- Reads and writes are billed for every 4 MiB, so many small files cost more than a few large ones.
- An upload is at least three writes: create, append and flush.
- A rename or move is an *iterative write*, priced per 100 operations where other writes are priced per 10,000. Rename one directory rather than each file in it.

See [Data Lake Storage pricing](https://azure.microsoft.com/pricing/details/storage/data-lake/).

## Good to know

- **Errors.** Failed requests throw `AzureStorageException`, which carries the HTTP status and the Azure error code. Something missing is `PathNotFound` or `FilesystemNotFound` when you list, write or rename, and `BlobNotFound` or `ContainerNotFound` when you read.
- **Names.** File system names are 3 to 63 lowercase letters, numbers and single hyphens. Paths are case-sensitive and use `/`. They cannot start or end with a slash, contain a backslash, or have an empty, `.` or `..` part. A new path in a rename cannot contain `?`. Other names and paths throw `ArgumentException`.
- **Files and directories.** Before a delete, rename or move, the client asks Azure what is at the path, which is one more read request. A rename or move throws `PathNotFound` when it finds a file instead of a directory, or the other way round. The look and the change are two requests, so do not let one writer replace a file by a directory of the same name, or the reverse, while another deletes or moves it.
- **One writer per file.** Do not upload to the same path from two places at once. Give each upload its own name, then rename.
- **Retries.** When a connection drops after Azure did the work, the retry can fail even though the first attempt worked: a rename reports `SourcePathNotFound`, and an upload `ConditionNotMet` or `PathAlreadyExists`. Check the path before you try again.
- **Events.** Azure raises `BlobCreated` twice for an upload. [Filter on the `FlushWithClose` operation](https://learn.microsoft.com/azure/event-grid/event-schema-blob-storage) to act only on complete files. An empty file never gets that one.

[GetFileSystemsAsync](#getfilesystemsasync), [CreateFileSystemIfNotExistsAsync](#createfilesystemifnotexistsasync), [FileSystemExistsAsync](#filesystemexistsasync), [DeleteFileSystemAsync](#deletefilesystemasync), [CreateDirectoryIfNotExistsAsync](#createdirectoryifnotexistsasync), [DirectoryExistsAsync](#directoryexistsasync), [DeleteDirectoryAsync](#deletedirectoryasync), [GetPathsAsync](#getpathsasync), [UploadFileAsync](#uploadfileasync), [OpenReadFileAsync](#openreadfileasync), [DownloadFileAsBytesAsync](#downloadfileasbytesasync), [FileExistsAsync](#fileexistsasync), [GetFileDetailsAsync](#getfiledetailsasync), [RenameFileAsync](#renamefileasync), [MoveFileAsync](#movefileasync), [RenameDirectoryAsync](#renamedirectoryasync), [MoveDirectoryAsync](#movedirectoryasync), [DeleteFileAsync](#deletefileasync)

## GetFileSystemsAsync

Lists file system names. A file system is the same thing as a blob container.

```csharp
await foreach (string name in lake.GetFileSystemsAsync())
    Console.WriteLine(name);
```

## CreateFileSystemIfNotExistsAsync

Creates a private file system. Returns `false` if it already exists.

```csharp
bool created = await lake.CreateFileSystemIfNotExistsAsync("sales");
```

## FileSystemExistsAsync

Checks whether a file system exists.

```csharp
bool exists = await lake.FileSystemExistsAsync("sales");
```

## DeleteFileSystemAsync

Deletes a file system and everything in it. Returns `false` if there was none.

```csharp
bool deleted = await lake.DeleteFileSystemAsync("old-sales");
```

## CreateDirectoryIfNotExistsAsync

Creates a directory and any missing ones above it. Returns `false` if the path is taken. An upload creates its own directories, so you only need this for an empty one.

```csharp
bool created = await lake.CreateDirectoryIfNotExistsAsync("sales", "raw/2026");
```

## DirectoryExistsAsync

Checks whether a directory exists. A file at the path gives `false`.

```csharp
bool exists = await lake.DirectoryExistsAsync("sales", "raw/2026");
```

## DeleteDirectoryAsync

Deletes a directory **and everything in it**. Returns `false` if there was none. A file at the path is left alone. If a large delete fails part way, call it again.

```csharp
bool deleted = await lake.DeleteDirectoryAsync("sales", "raw/2020");
```

## GetPathsAsync

Lists files and directories: one level, or everything below with `recursive: true`. Without a directory, it starts at the top. Pages are fetched as you read.

A directory that does not exist throws while you read, with the error code `PathNotFound`. An empty one gives no items.

```csharp
await foreach (DataLakePathItem item in lake.GetPathsAsync("sales", "raw/2026", recursive: true))
    Console.WriteLine($"{item.Path} {(item.IsDirectory ? "directory" : item.Size)}");
```

## UploadFileAsync

Uploads from a stream or bytes, creating missing directories. The stream does not need a known length, and no more than 8 MiB of it is held in memory.

The file is empty until everything has arrived, and a failed upload is removed again. If you cancel or lose the connection at the very start, an empty file can stay behind. By default an existing file is replaced. With `overwrite: false`, an existing file gives the error code `PathAlreadyExists`.

```csharp
using (Stream content = File.OpenRead("march.csv"))
    await lake.UploadFileAsync("sales", "raw/2026/march.csv", content, "text/csv");

await lake.UploadFileAsync("sales", "notes.txt", new byte[] { 1, 2, 3 }, overwrite: false);
```

## OpenReadFileAsync

Streams a file. Returns `null` if there is none. A failure while you read the stream also throws `AzureStorageException`.

```csharp
using Stream? content = await lake.OpenReadFileAsync("sales", "raw/2026/march.csv");
if (content is not null)
    await content.CopyToAsync(Console.OpenStandardOutput());
```

## DownloadFileAsBytesAsync

Downloads a small file into memory. Returns `null` if there is none.

```csharp
byte[]? bytes = await lake.DownloadFileAsBytesAsync("sales", "notes.txt");
```

## FileExistsAsync

Checks whether a file exists. A directory at the path gives `false`.

```csharp
bool exists = await lake.FileExistsAsync("sales", "notes.txt");
```

## GetFileDetailsAsync

Reads size, type, dates, access tier, ETag and metadata. Throws if there is no file.

```csharp
DataLakeFileDetails details = await lake.GetFileDetailsAsync("sales", "notes.txt");
Console.WriteLine(details.Size);
```

## RenameFileAsync

Gives a file a new path, creating missing directories. An existing file is kept unless you pass `overwrite: true`.

Use it to replace a file that others are reading. They get the old content until the new content is complete:

```csharp
using (Stream content = File.OpenRead("prices.csv"))
    await lake.UploadFileAsync("sales", "prices.csv.tmp", content, "text/csv");

await lake.RenameFileAsync("sales", "prices.csv.tmp", "prices.csv", overwrite: true);
```

## MoveFileAsync

Moves a file to another file system in the same account, without copying it.

```csharp
await lake.MoveFileAsync("inbox", "march.csv", "sales", "raw/2026/march.csv");
```

## RenameDirectoryAsync

Gives a directory and everything in it a new path, in one atomic step, however many files it holds. It never replaces what is at the new path: that gives an error such as `PathAlreadyExists`.

```csharp
await lake.RenameDirectoryAsync("sales", "staging/run-42", "published/run-42");
```

## MoveDirectoryAsync

Moves a directory to another file system in the same account, with the same rules.

```csharp
await lake.MoveDirectoryAsync("inbox", "march", "sales", "raw/2026/march");
```

## DeleteFileAsync

Deletes a file. Returns `false` if there was none. A directory at the path is left alone.

```csharp
bool deleted = await lake.DeleteFileAsync("sales", "notes.txt");
```
