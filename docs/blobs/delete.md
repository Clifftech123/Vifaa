# Delete and restore blobs

This article shows how to delete blobs, and how to list and restore blobs that soft delete kept.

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

## Delete a blob

`DeleteBlobAsync` deletes a blob. Returns `false` if it did not exist. Pass `includeSnapshots: true` if it has snapshots.

```csharp
bool deleted = await blobs.DeleteBlobAsync("documents", "hello.txt");
```

## Delete several blobs

`DeleteBlobsAsync` deletes several blobs and returns the names that were deleted.

```csharp
IReadOnlyList<string> deleted = await blobs.DeleteBlobsAsync("documents", new[] { "a.txt", "b.txt" });
```

## List deleted blobs

`GetDeletedBlobsAsync` lists soft-deleted blobs that can still be restored.

```csharp
await foreach (BlobDetails deleted in blobs.GetDeletedBlobsAsync("documents", prefix: "2026/"))
    Console.WriteLine(deleted.Name);
```

## Restore a deleted blob

`UndeleteBlobAsync` restores a soft-deleted blob and its snapshots. Soft delete must be on for the account.

```csharp
await blobs.UndeleteBlobAsync("documents", "2026/report.pdf");
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
