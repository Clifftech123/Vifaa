# Protect blobs from changes

A legal hold or an immutability policy stops a blob from being changed or deleted. This article shows how to set and remove them.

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

## Set a legal hold

`SetBlobLegalHoldAsync` sets or clears a legal hold. While it is set, the blob cannot be changed or deleted. The container or account needs version-level immutability support.

```csharp
await blobs.SetBlobLegalHoldAsync("evidence", "case-42/photo.jpg", hasLegalHold: true);
```

## Set an immutability policy

`SetBlobImmutabilityPolicyAsync` keeps a blob unchangeable until a date. A locked policy can only be extended, never removed.

```csharp
await blobs.SetBlobImmutabilityPolicyAsync("evidence", "case-42/photo.jpg",
    DateTimeOffset.UtcNow.AddYears(7), BlobImmutabilityPolicyMode.Unlocked);
```

## Remove an immutability policy

`DeleteBlobImmutabilityPolicyAsync` removes an unlocked immutability policy.

```csharp
await blobs.DeleteBlobImmutabilityPolicyAsync("evidence", "case-42/photo.jpg");
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
