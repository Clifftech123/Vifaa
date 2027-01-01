# Use share snapshots

A share snapshot is a read-only copy of a share at one moment. This article shows how to create, list, read and delete them.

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

## Create a snapshot

`CreateShareSnapshotAsync` takes a read-only snapshot of the whole share and returns its identifier.

```csharp
string snapshot = await files.CreateShareSnapshotAsync("documents");
```

## List snapshots

`GetShareSnapshotsAsync` lists the snapshots of a share.

```csharp
await foreach (string each in files.GetShareSnapshotsAsync("documents"))
    Console.WriteLine(each);
```

## Read a file from a snapshot

`OpenReadFileSnapshotAsync` opens a file as it was in a snapshot. Returns `null` if it was not there.

```csharp
await using Stream? old = await files.OpenReadFileSnapshotAsync("documents", "reports/q1.pdf", snapshot);
```

## Delete a snapshot

`DeleteShareSnapshotAsync` deletes one snapshot. Returns `false` if it was not there.

```csharp
bool deleted = await files.DeleteShareSnapshotAsync("documents", snapshot);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
