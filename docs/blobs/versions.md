# Use blob versions and snapshots

A snapshot is a read-only copy of a blob at one moment. With versioning on, Azure keeps a version each time a blob changes. This article shows how to create, read, restore and delete them.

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

## Create a snapshot

`CreateBlobSnapshotAsync` takes a read-only snapshot and returns its identifier.

```csharp
string snapshot = await blobs.CreateBlobSnapshotAsync("documents", "2026/report.pdf");
```

## List snapshots

`GetBlobSnapshotsAsync` lists the snapshot identifiers of a blob.

```csharp
await foreach (string snapshot in blobs.GetBlobSnapshotsAsync("documents", "2026/report.pdf"))
    Console.WriteLine(snapshot);
```

## Read a snapshot

`OpenReadBlobSnapshotAsync` opens a snapshot for reading. Returns `null` if it does not exist.

```csharp
await using Stream? snapshotContent = await blobs.OpenReadBlobSnapshotAsync("documents", "2026/report.pdf", snapshot);
```

## Delete a snapshot

`DeleteBlobSnapshotAsync` deletes one snapshot. Returns `false` if it was not there.

```csharp
bool deleted = await blobs.DeleteBlobSnapshotAsync("documents", "2026/report.pdf", snapshot);
```

## List versions

`GetBlobVersionsAsync` lists every version of a blob, oldest first. Versioning must be on for the account.

```csharp
await foreach (BlobDetails version in blobs.GetBlobVersionsAsync("documents", "2026/report.pdf"))
    Console.WriteLine($"{version.VersionId} {version.LastModified} latest: {version.IsLatestVersion}");
```

## Read a version

`OpenReadBlobVersionAsync` opens one earlier version for reading. Returns `null` if it does not exist.

```csharp
await using Stream? old = await blobs.OpenReadBlobVersionAsync("documents", "2026/report.pdf", versionId);
```

## Restore a version

`PromoteBlobVersionAsync` makes an earlier version the current blob again, by copying it over the current one.

```csharp
await blobs.PromoteBlobVersionAsync("documents", "2026/report.pdf", versionId);
```

## Delete a version

`DeleteBlobVersionAsync` deletes one earlier version. Returns `false` if it was not there.

```csharp
bool deleted = await blobs.DeleteBlobVersionAsync("documents", "2026/report.pdf", versionId);
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
