# Create access links (SAS)

A shared access signature (SAS) link gives time-limited access to a blob, a container or the account without sharing a key. This article shows how to create links signed with the account key or with the application's identity.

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

## Create a blob link

`GenerateBlobSasUri` creates a link to one blob. Treat it like a password. It needs the account key.

```csharp
Uri link = blobs.GenerateBlobSasUri("documents", "2026/report.pdf", TimeSpan.FromMinutes(15));
```

## Create a container link

`GenerateContainerSasUri` creates a link to a container.

```csharp
Uri link = blobs.GenerateContainerSasUri("documents", TimeSpan.FromHours(1),
    BlobAccessPermissions.Read | BlobAccessPermissions.List);
```

## Create an account link

`GenerateAccountSasUri` creates an address of the service with an account shared access signature, which reaches every container in the account. Prefer a link for one item, which grants less. It needs a client that signs in with the account key.

```csharp
Uri link = blobs.GenerateAccountSasUri(TimeSpan.FromHours(1),
    AccountSasPermissions.Read | AccountSasPermissions.List, AccountSasResourceTypes.Container | AccountSasResourceTypes.Object);
```

## Create a blob link with the application identity

`GenerateBlobUserDelegationSasUriAsync` creates a link to one blob, signed with the identity of the application instead of the account key. A link lasts up to 7 days.

```csharp
Uri link = await blobs.GenerateBlobUserDelegationSasUriAsync("documents", "2026/report.pdf", TimeSpan.FromMinutes(15));
```

## Create a container link with the application identity

`GenerateContainerUserDelegationSasUriAsync` creates a container link signed with the identity of the application.

```csharp
Uri link = await blobs.GenerateContainerUserDelegationSasUriAsync("documents", TimeSpan.FromHours(1),
    BlobAccessPermissions.Read | BlobAccessPermissions.List);
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
