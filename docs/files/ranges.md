# Write files in ranges

A file can be created at a fixed size and written in ranges, like a disk. This article shows how to create, write, clear and resize files, and write through a stream.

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

## Create a file of a given size

`CreateFileAsync` creates an empty file of a fixed size, to fill in ranges. Up to 4 TiB.

```csharp
await files.CreateFileAsync("disks", "data.img", size: 1024L * 1024 * 1024);
```

## Write a range

`UploadRangeAsync` writes up to 4 MiB at an offset of a file that exists.

```csharp
await files.UploadRangeAsync("disks", "data.img", offset: 0, chunk);
```

## Write a range from an address

`UploadRangeFromUriAsync` copies a range from another file or blob into a file, in the service.

```csharp
await files.UploadRangeFromUriAsync("disks", "data.img", offset: 0, sourceSasUri, sourceOffset: 0, length: 4 * 1024 * 1024);
```

## Clear a range

`ClearRangeAsync` clears a range, which then reads as zeros.

```csharp
await files.ClearRangeAsync("disks", "data.img", offset: 0, length: 4096);
```

## List written ranges

`GetFileRangesAsync` lists the ranges that hold data, or the ranges changed since a snapshot.

```csharp
foreach (FileRange range in await files.GetFileRangesAsync("disks", "data.img", previousSnapshot: snapshot))
    Console.WriteLine($"{range.Offset} +{range.Length}");
```

## Resize a file

`ResizeFileAsync` changes the size of a file. Shrinking it discards the data past the new end.

```csharp
await files.ResizeFileAsync("disks", "data.img", size: 2L * 1024 * 1024 * 1024);
```

## Write a file through a stream

`OpenWriteFileAsync` opens a stream that writes a file of a known size in ranges as you write.

```csharp
await using (Stream output = await files.OpenWriteFileAsync("exports", "orders.csv", size: csvLength))
    await WriteOrdersAsCsvAsync(output);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
