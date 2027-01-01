# Manage Blob service settings

This article shows how to read and change the settings of the Blob service, such as logging, CORS and soft delete, and how to read account details.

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

## Get service settings

`GetServicePropertiesAsync` reads the Blob service settings: logging, metrics, CORS, soft delete and static websites.

```csharp
BlobServiceProperties settings = await blobs.GetServicePropertiesAsync();
```

## Set service settings

`SetServicePropertiesAsync` replaces the Blob service settings. Read them first and change what you need, because settings left empty are cleared.

```csharp
settings.DeleteRetentionPolicy = new BlobRetentionPolicy { Enabled = true, Days = 14 };
await blobs.SetServicePropertiesAsync(settings);
```

## Get account details

`GetAccountDetailsAsync` reads the SKU and kind of the account, and whether it has a hierarchical namespace.

```csharp
BlobAccountDetails account = await blobs.GetAccountDetailsAsync();
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
