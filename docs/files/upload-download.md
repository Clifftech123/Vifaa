# Upload and download files

This article shows how to upload a file, read it as a stream or bytes, and check and inspect files.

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

## Upload a file

`UploadFileAsync` uploads from a stream or bytes, creating missing directories. The content is written in place: if replacing a file fails part way, the old content is already gone.

```csharp
using (Stream content = File.OpenRead("march.pdf"))
    await files.UploadFileAsync("documents", "reports/2026/march.pdf", content);

await files.UploadFileAsync("documents", "notes.txt", new byte[] { 1, 2, 3 }, overwrite: false);
```

## Read a file as a stream

`OpenReadFileAsync` streams a file. Returns `null` if there is none. A failure while you read the stream also throws `AzureStorageException`.

```csharp
using Stream? content = await files.OpenReadFileAsync("documents", "reports/2026/march.pdf");
if (content is not null)
    await content.CopyToAsync(Console.OpenStandardOutput());
```

## Download a file as bytes

`DownloadFileAsBytesAsync` downloads a small file into memory.

```csharp
byte[]? bytes = await files.DownloadFileAsBytesAsync("documents", "notes.txt");
```

## Check that a file exists

`FileExistsAsync` checks whether a file exists.

```csharp
bool exists = await files.FileExistsAsync("documents", "notes.txt");
```

## Get file properties

`GetFileDetailsAsync` reads size, type, dates, ETag and metadata. Throws if there is no file.

```csharp
FileStorageDetails details = await files.GetFileDetailsAsync("documents", "notes.txt");
Console.WriteLine(details.Size);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
