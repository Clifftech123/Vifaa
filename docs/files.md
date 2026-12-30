# Vifaa Files guide

One section per method of `IFileStorageClient`. In the examples, `files` is that interface.

## Setup

```csharp
using Vifaa;
using Vifaa.Files;        // IFileStorageClient
using Vifaa.Files.Models; // FileStorageItem, FileStorageDetails

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddFileStorage();
```

Failed requests to Azure throw `AzureStorageException`, which carries the HTTP status and the Azure error code.

Share names are 3 to 63 lowercase letters, numbers and single hyphens. Paths are relative to the share. They cannot start or end with a slash, and no part can end with a dot. Other names and paths throw `ArgumentException`.

The Azurite emulator does not support Azure Files, so you need a real storage account.

[CreateShareIfNotExistsAsync](#createshareifnotexistsasync), [GetSharesAsync](#getsharesasync), [ShareExistsAsync](#shareexistsasync), [SetShareQuotaAsync](#setsharequotaasync), [DeleteShareAsync](#deleteshareasync), [CreateDirectoryIfNotExistsAsync](#createdirectoryifnotexistsasync), [GetFilesAndDirectoriesAsync](#getfilesanddirectoriesasync), [DirectoryExistsAsync](#directoryexistsasync), [DeleteDirectoryAsync](#deletedirectoryasync), [UploadFileAsync](#uploadfileasync), [OpenReadFileAsync](#openreadfileasync), [DownloadFileAsBytesAsync](#downloadfileasbytesasync), [FileExistsAsync](#fileexistsasync), [GetFileDetailsAsync](#getfiledetailsasync), [SetFileMetadataAsync](#setfilemetadataasync), [GetFileMetadataAsync](#getfilemetadataasync), [CopyFileAsync](#copyfileasync), [DeleteFileAsync](#deletefileasync)

## CreateShareIfNotExistsAsync

Creates a file share. Returns `false` if it already exists.

```csharp
bool created = await files.CreateShareIfNotExistsAsync("documents");
```

## GetSharesAsync

Lists share names.

```csharp
await foreach (string name in files.GetSharesAsync())
    Console.WriteLine(name);
```

## ShareExistsAsync

Checks whether a share exists.

```csharp
bool exists = await files.ShareExistsAsync("documents");
```

## SetShareQuotaAsync

Limits how much a share can hold.

```csharp
await files.SetShareQuotaAsync("documents", quotaInGigabytes: 100);
```

## DeleteShareAsync

Deletes a share and everything in it.

```csharp
bool deleted = await files.DeleteShareAsync("old-documents");
```

## CreateDirectoryIfNotExistsAsync

Creates a directory and any missing ones above it.

```csharp
await files.CreateDirectoryIfNotExistsAsync("documents", "reports/2026");
```

## GetFilesAndDirectoriesAsync

Lists what is directly inside a directory.

```csharp
await foreach (FileStorageItem item in files.GetFilesAndDirectoriesAsync("documents", "reports"))
    Console.WriteLine($"{item.Path} {(item.IsDirectory ? "directory" : item.Size)}");
```

## DirectoryExistsAsync

Checks whether a directory exists.

```csharp
bool exists = await files.DirectoryExistsAsync("documents", "reports");
```

## DeleteDirectoryAsync

Deletes an empty directory.

```csharp
bool deleted = await files.DeleteDirectoryAsync("documents", "reports/2025");
```

## UploadFileAsync

Uploads from a stream or bytes, creating missing directories. The content is written in place: if replacing a file fails part way, the old content is already gone.

```csharp
using (Stream content = File.OpenRead("march.pdf"))
    await files.UploadFileAsync("documents", "reports/2026/march.pdf", content);

await files.UploadFileAsync("documents", "notes.txt", new byte[] { 1, 2, 3 }, overwrite: false);
```

## OpenReadFileAsync

Streams a file. Returns `null` if there is none. A failure while you read the stream also throws `AzureStorageException`.

```csharp
using Stream? content = await files.OpenReadFileAsync("documents", "reports/2026/march.pdf");
if (content is not null)
    await content.CopyToAsync(Console.OpenStandardOutput());
```

## DownloadFileAsBytesAsync

Downloads a small file into memory.

```csharp
byte[]? bytes = await files.DownloadFileAsBytesAsync("documents", "notes.txt");
```

## FileExistsAsync

Checks whether a file exists.

```csharp
bool exists = await files.FileExistsAsync("documents", "notes.txt");
```

## GetFileDetailsAsync

Reads size, type, dates, ETag and metadata. Throws if there is no file.

```csharp
FileStorageDetails details = await files.GetFileDetailsAsync("documents", "notes.txt");
Console.WriteLine(details.Size);
```

## SetFileMetadataAsync

Replaces the metadata.

```csharp
await files.SetFileMetadataAsync("documents", "notes.txt", new Dictionary<string, string> { ["author"] = "ama" });
```

## GetFileMetadataAsync

Reads the metadata.

```csharp
IDictionary<string, string> metadata = await files.GetFileMetadataAsync("documents", "notes.txt");
```

## CopyFileAsync

Copies a file and waits for Azure to finish.

```csharp
await files.CopyFileAsync("documents", "notes.txt", "documents", "archive/notes.txt");
```

## DeleteFileAsync

Deletes a file. Returns `false` if there was none.

```csharp
bool deleted = await files.DeleteFileAsync("documents", "notes.txt");
```
