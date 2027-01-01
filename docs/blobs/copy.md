# Copy and move blobs

This article shows how to copy, move and rename blobs within the account, and how to copy a blob from any address.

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

## Copy a blob

`CopyBlobAsync` copies a blob and waits until the copy has finished.

```csharp
await blobs.CopyBlobAsync("documents", "2026/report.pdf", "archive", "2026/report.pdf");
```

## Move a blob

`MoveBlobAsync` copies, then deletes the source only after the copy succeeds. A blob with snapshots is not moved.

```csharp
await blobs.MoveBlobAsync("documents", "draft.pdf", "archive", "draft.pdf");
```

## Rename a blob

`RenameBlobAsync` moves a blob to a new name in the same container.

```csharp
await blobs.RenameBlobAsync("documents", "draft.pdf", "final.pdf");
```

## Copy a blob from an address

`CopyBlobFromUriAsync` copies up to 256 MiB from an address and returns when it is done.

```csharp
await blobs.CopyBlobFromUriAsync(sourceSasUri, "imports", "data.csv");
```

## Start a copy from an address

`StartCopyBlobFromUriAsync` starts a copy from any readable address and returns its copy id. The service copies in the background; follow it with `GetBlobDetailsAsync` and its `CopyStatus`.

```csharp
string copyId = await blobs.StartCopyBlobFromUriAsync(new Uri("https://example.com/files/data.csv"), "imports", "data.csv");
```

## Stop a pending copy

`AbortBlobCopyAsync` stops a copy that is still running and leaves an empty blob.

```csharp
await blobs.AbortBlobCopyAsync("imports", "data.csv", copyId);
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
