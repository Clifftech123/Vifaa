# Create access links (SAS)

A shared access signature (SAS) link gives time-limited access to a file, a share or the account without sharing a key. This article shows how to create them.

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

## Create a file link

`GenerateFileSasUri` creates a link to one file that works for the given time, signed with the account key. It reads by default; pass other `FileAccessPermissions` to allow more.

```csharp
Uri link = files.GenerateFileSasUri("documents", "reports/2026/march.pdf", TimeSpan.FromMinutes(15));
```

## Create a share link

`GenerateShareSasUri` creates a link to a whole share, signed with the account key.

```csharp
Uri link = files.GenerateShareSasUri("documents", TimeSpan.FromHours(1),
    FileAccessPermissions.Read | FileAccessPermissions.List);
```

## Create an account link

`GenerateAccountSasUri` creates an address of the service with an account shared access signature, which reaches every share in the account. Prefer a link for one item, which grants less. It needs a client that signs in with the account key.

```csharp
Uri link = files.GenerateAccountSasUri(TimeSpan.FromHours(1),
    AccountSasPermissions.Read | AccountSasPermissions.List, AccountSasResourceTypes.Container | AccountSasResourceTypes.Object);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
