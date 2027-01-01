# Lease files and shares

A lease gives one writer the right to change or delete a file or share until the lease ends. This article shows how to acquire, renew, change, release and break leases.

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

## Acquire a file lease

`AcquireFileLeaseAsync` takes a lease that lasts until released, so only its holder can write or delete the file.

```csharp
string leaseId = await files.AcquireFileLeaseAsync("documents", "reports/q1.pdf");
await files.UploadRangeAsync("documents", "reports/q1.pdf", 0, chunk, leaseId);
```

## Change a file lease

`ChangeFileLeaseAsync` gives a file lease a new id.

```csharp
await files.ChangeFileLeaseAsync("documents", "reports/q1.pdf", leaseId, Guid.NewGuid().ToString());
```

## Release a file lease

`ReleaseFileLeaseAsync` ends a file lease.

```csharp
await files.ReleaseFileLeaseAsync("documents", "reports/q1.pdf", leaseId);
```

## Break a file lease

`BreakFileLeaseAsync` ends a file lease without its id.

```csharp
await files.BreakFileLeaseAsync("documents", "reports/q1.pdf");
```

## Acquire a share lease

`AcquireShareLeaseAsync` takes a lease on a share, so nobody can delete it without the lease id. 15 to 60 seconds, or until released.

```csharp
string shareLease = await files.AcquireShareLeaseAsync("documents", TimeSpan.FromSeconds(60));
```

## Renew a share lease

`RenewShareLeaseAsync` restarts the duration of a share lease.

```csharp
await files.RenewShareLeaseAsync("documents", shareLease);
```

## Change a share lease

`ChangeShareLeaseAsync` gives a share lease a new id.

```csharp
await files.ChangeShareLeaseAsync("documents", shareLease, Guid.NewGuid().ToString());
```

## Release a share lease

`ReleaseShareLeaseAsync` ends a share lease.

```csharp
await files.ReleaseShareLeaseAsync("documents", shareLease);
```

## Break a share lease

`BreakShareLeaseAsync` ends a share lease without its id.

```csharp
await files.BreakShareLeaseAsync("documents");
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
