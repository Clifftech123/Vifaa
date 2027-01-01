# Upload blobs

This article shows how to upload blobs from a stream, bytes or files, and how to write a large blob in blocks or through a stream.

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

## Upload a stream or bytes

`UploadBlobAsync` uploads a stream or a byte array. Pass `overwrite: false` to keep an existing blob.

```csharp
byte[] content = Encoding.UTF8.GetBytes("Hello");
await blobs.UploadBlobAsync("documents", "hello.txt", content, "text/plain");

using Stream stream = File.OpenRead("report.pdf");
await blobs.UploadBlobAsync("documents", "2026/report.pdf", stream, "application/pdf", overwrite: false);
```

## Upload a file

`UploadBlobFromFileAsync` uploads a local file without loading it all into memory.

```csharp
await blobs.UploadBlobFromFileAsync("documents", "2026/report.pdf", "report.pdf", "application/pdf");
```

## Upload several files

`UploadBlobsFromFilesAsync` uploads several files, one at a time. It stops at the first failure.

```csharp
var files = new Dictionary<string, string> { ["a.txt"] = "local/a.txt", ["b.txt"] = "local/b.txt" };
IReadOnlyList<string> uploaded = await blobs.UploadBlobsFromFilesAsync("documents", files);
```

## Write a blob through a stream

`OpenWriteBlobAsync` opens a stream that uploads as you write. The blob is saved when the stream is disposed.

```csharp
await using (Stream output = await blobs.OpenWriteBlobAsync("exports", "orders.csv", "text/csv"))
    await WriteOrdersAsCsvAsync(output);
```

## Upload a block

`StageBlockAsync` uploads one block of a blob without making it visible. Blocks can be sent in parallel. Each is up to 4,000 MiB.

```csharp
await blobs.StageBlockAsync("videos", "talk.mp4", "block-00001", firstPart);
await blobs.StageBlockAsync("videos", "talk.mp4", "block-00002", secondPart);
```

## Commit a list of blocks

`CommitBlockListAsync` makes the blob out of staged blocks, in the order given. Blocks left out are discarded.

```csharp
BlobUploadResult result = await blobs.CommitBlockListAsync("videos", "talk.mp4",
    new[] { "block-00001", "block-00002" }, contentType: "video/mp4");
```

## Get the block list

`GetBlockListAsync` lists the committed and uncommitted blocks of a blob.

```csharp
BlobBlockList list = await blobs.GetBlockListAsync("videos", "talk.mp4");
Console.WriteLine($"{list.CommittedBlocks.Count} committed, {list.UncommittedBlocks.Count} waiting");
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
