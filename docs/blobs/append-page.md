# Use append and page blobs

An append blob only grows at the end, which suits logs. A page blob is read and written in 512-byte pages, which suits disks. This article shows how to create and write both.

## Prerequisites

- The `Vifaa.Blobs` package, with `IBlobStorageClient` registered as shown in the [Azure Blob Storage overview](index.md). In the examples, `blobs` is that client.
- These `using` directives:

```csharp
using System.Text;         // Encoding, in the text examples
using Vifaa;
using Vifaa.Blobs;        // IBlobStorageClient
using Vifaa.Blobs.Models; // BlobDetails, BlobAccessTier and the other data types
using Azure.Storage.Blobs.Models; // BlobHttpHeaders, BlobServiceProperties and the other large Azure settings
using Azure.Storage.Sas;          // AccountSasPermissions, for account links
```

## Create an append blob

`CreateAppendBlobAsync` creates an empty append blob, for logs. Returns `false` if one exists and `overwrite` is not set.

```csharp
bool created = await blobs.CreateAppendBlobAsync("logs", "2026-01-01.log", "text/plain");
```

## Append a block

`AppendBlockAsync` adds up to 100 MiB to the end of an append blob. A blob takes up to 50,000 blocks.

```csharp
BlobAppendResult appended = await blobs.AppendBlockAsync("logs", "2026-01-01.log",
    new MemoryStream(Encoding.UTF8.GetBytes("started\n")));
```

## Seal an append blob

`SealAppendBlobAsync` makes an append blob read-only.

```csharp
await blobs.SealAppendBlobAsync("logs", "2026-01-01.log");
```

## Create a page blob

`CreatePageBlobAsync` creates an empty page blob of a size that is a multiple of 512 bytes, such as a disk image.

```csharp
bool created = await blobs.CreatePageBlobAsync("disks", "data.vhd", size: 1024L * 1024 * 1024);
```

## Write pages

`UploadPagesAsync` writes pages at an offset. The offset and the length are multiples of 512, up to 4 MiB a call.

```csharp
await blobs.UploadPagesAsync("disks", "data.vhd", offset: 0, pages);
```

## Clear pages

`ClearPagesAsync` clears a range of pages, which then read as zeros and are not billed.

```csharp
await blobs.ClearPagesAsync("disks", "data.vhd", offset: 0, length: 4096);
```

## List page ranges

`GetPageRangesAsync` lists the ranges that hold data, or the ranges changed since a snapshot.

```csharp
foreach (BlobPageRange range in await blobs.GetPageRangesAsync("disks", "data.vhd", previousSnapshot: snapshot))
    Console.WriteLine($"{range.Offset} +{range.Length} cleared: {range.IsCleared}");
```

## Resize a page blob

`ResizePageBlobAsync` changes the size of a page blob. Shrinking it discards the pages past the new end.

```csharp
await blobs.ResizePageBlobAsync("disks", "data.vhd", size: 2L * 1024 * 1024 * 1024);
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
