# Create access links (SAS)

A shared access signature (SAS) link gives time-limited access to a file, a directory, a file system or the account without sharing a key. This article shows how to create links signed with the account key or with the application's identity.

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

## Create a file link

`GenerateFileSasUri` creates a link to one file that works for the given time, signed with the account key. It reads by default.

```csharp
Uri link = lake.GenerateFileSasUri("sales", "raw/2026/march.csv", TimeSpan.FromMinutes(15));
```

## Create a directory link

`GenerateDirectorySasUri` creates a link to a directory and everything under it, signed with the account key. It reads and lists by default.

```csharp
Uri link = lake.GenerateDirectorySasUri("sales", "raw/2026", TimeSpan.FromHours(1));
```

## Create a file system link

`GenerateFileSystemSasUri` creates a link to a whole file system, signed with the account key. It reads and lists by default.

```csharp
Uri link = lake.GenerateFileSystemSasUri("sales", TimeSpan.FromHours(1),
    DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List | DataLakeAccessPermissions.Write);
```

## Create an account link

`GenerateAccountSasUri` creates an address of the service with an account shared access signature, which reaches every file system in the account. Prefer a link for one item, which grants less. It needs a client that signs in with the account key.

```csharp
Uri link = lake.GenerateAccountSasUri(TimeSpan.FromHours(1),
    AccountSasPermissions.Read | AccountSasPermissions.List, AccountSasResourceTypes.Container | AccountSasResourceTypes.Object);
```

## Create a file link with the application identity

`GenerateFileUserDelegationSasUriAsync` creates a link to one file, signed with the identity of the application. A link lasts up to 7 days. It needs the `generateUserDelegationKey` action, which **Storage Blob Delegator** grants.

```csharp
Uri link = await lake.GenerateFileUserDelegationSasUriAsync("raw", "2026/01/orders.csv", TimeSpan.FromMinutes(15));
```

## Create a directory link with the application identity

`GenerateDirectoryUserDelegationSasUriAsync` creates a link to a directory and everything in it.

```csharp
Uri link = await lake.GenerateDirectoryUserDelegationSasUriAsync("raw", "2026/01", TimeSpan.FromHours(1));
```

## Create a file system link with the application identity

`GenerateFileSystemUserDelegationSasUriAsync` creates a link to a whole file system.

```csharp
Uri link = await lake.GenerateFileSystemUserDelegationSasUriAsync("raw", TimeSpan.FromHours(1),
    DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List);
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
