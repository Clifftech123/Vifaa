# Lease paths and file systems

A lease gives one writer the right to change or delete a path or file system until the lease ends. This article shows how to acquire, renew, change, release and break leases.

## Prerequisites

- The `Vifaa.DataLake` package, with `IDataLakeStorageClient` registered as shown in the [Azure Data Lake Storage overview](index.md). In the examples, `lake` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.DataLake;        // IDataLakeStorageClient
using Vifaa.DataLake.Models; // DataLakePathItem, DataLakeFileDetails
using Azure.Storage.Files.DataLake.Models; // PathAccessControlItem, PathHttpHeaders and the other large Azure settings
using Azure.Storage.Sas;                      // AccountSasPermissions, for account links
```

## Acquire a path lease

`AcquirePathLeaseAsync` takes a lease on a file or directory, so only its holder can write or delete it. 15 to 60 seconds, or until released.

```csharp
string leaseId = await lake.AcquirePathLeaseAsync("raw", "2026/01/orders.csv", TimeSpan.FromSeconds(30));
```

## Renew a path lease

`RenewPathLeaseAsync` restarts the duration of a path lease.

```csharp
await lake.RenewPathLeaseAsync("raw", "2026/01/orders.csv", leaseId);
```

## Change a path lease

`ChangePathLeaseAsync` gives a path lease a new id.

```csharp
await lake.ChangePathLeaseAsync("raw", "2026/01/orders.csv", leaseId, Guid.NewGuid().ToString());
```

## Release a path lease

`ReleasePathLeaseAsync` ends a path lease.

```csharp
await lake.ReleasePathLeaseAsync("raw", "2026/01/orders.csv", leaseId);
```

## Break a path lease

`BreakPathLeaseAsync` ends a path lease without its id. Returns how long until it ends.

```csharp
TimeSpan remaining = await lake.BreakPathLeaseAsync("raw", "2026/01/orders.csv");
```

## Acquire a file system lease

`AcquireFileSystemLeaseAsync` takes a lease on a file system, so nobody can delete it without the lease id.

```csharp
string fileSystemLease = await lake.AcquireFileSystemLeaseAsync("raw", TimeSpan.FromSeconds(60));
```

## Renew a file system lease

`RenewFileSystemLeaseAsync` restarts the duration of a file system lease.

```csharp
await lake.RenewFileSystemLeaseAsync("raw", fileSystemLease);
```

## Change a file system lease

`ChangeFileSystemLeaseAsync` gives a file system lease a new id.

```csharp
await lake.ChangeFileSystemLeaseAsync("raw", fileSystemLease, Guid.NewGuid().ToString());
```

## Release a file system lease

`ReleaseFileSystemLeaseAsync` ends a file system lease.

```csharp
await lake.ReleaseFileSystemLeaseAsync("raw", fileSystemLease);
```

## Break a file system lease

`BreakFileSystemLeaseAsync` ends a file system lease without its id.

```csharp
TimeSpan remaining = await lake.BreakFileSystemLeaseAsync("raw");
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
