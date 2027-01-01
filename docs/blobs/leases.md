# Lease blobs and containers

A lease gives one writer the right to change or delete a blob or container until the lease ends. This article shows how to acquire, renew, change, release and break leases.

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

## Acquire a blob lease

`AcquireBlobLeaseAsync` takes a lease, so only its holder can write or delete the blob. A lease lasts 15 to 60 seconds, or until released when no duration is given. Pass the lease id to the write methods.

```csharp
string leaseId = await blobs.AcquireBlobLeaseAsync("documents", "2026/report.pdf", TimeSpan.FromSeconds(30));
await blobs.SetBlobMetadataAsync("documents", "2026/report.pdf", metadata, leaseId);
```

## Renew a blob lease

`RenewBlobLeaseAsync` restarts the duration of a lease.

```csharp
await blobs.RenewBlobLeaseAsync("documents", "2026/report.pdf", leaseId);
```

## Change a blob lease

`ChangeBlobLeaseAsync` gives a lease a new id, such as when handing it to another process.

```csharp
await blobs.ChangeBlobLeaseAsync("documents", "2026/report.pdf", leaseId, Guid.NewGuid().ToString());
```

## Release a blob lease

`ReleaseBlobLeaseAsync` ends a lease at once.

```csharp
await blobs.ReleaseBlobLeaseAsync("documents", "2026/report.pdf", leaseId);
```

## Break a blob lease

`BreakBlobLeaseAsync` ends a lease without its id, after an optional wait of up to 60 seconds. Returns how long until it ends.

```csharp
TimeSpan remaining = await blobs.BreakBlobLeaseAsync("documents", "2026/report.pdf", TimeSpan.Zero);
```

## Acquire a container lease

`AcquireContainerLeaseAsync` takes a lease on a container, so it cannot be deleted by anyone without the lease id.

```csharp
string containerLease = await blobs.AcquireContainerLeaseAsync("documents", TimeSpan.FromSeconds(60));
```

## Renew a container lease

`RenewContainerLeaseAsync` restarts the duration of a container lease.

```csharp
await blobs.RenewContainerLeaseAsync("documents", containerLease);
```

## Change a container lease

`ChangeContainerLeaseAsync` gives a container lease a new id.

```csharp
await blobs.ChangeContainerLeaseAsync("documents", containerLease, Guid.NewGuid().ToString());
```

## Release a container lease

`ReleaseContainerLeaseAsync` ends a container lease at once.

```csharp
await blobs.ReleaseContainerLeaseAsync("documents", containerLease);
```

## Break a container lease

`BreakContainerLeaseAsync` ends a container lease without its id.

```csharp
TimeSpan remaining = await blobs.BreakContainerLeaseAsync("documents");
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
