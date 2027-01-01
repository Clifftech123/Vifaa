# List and find blobs

This article shows how to check for a blob, read its properties, list the blobs of a container and find blobs by their tags.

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

## Get the address of a blob

`GetBlobUri` gives the address of a blob. It does not call Azure or grant access.

```csharp
Uri address = blobs.GetBlobUri("documents", "2026/report.pdf");
```

## Check that a blob exists

`BlobExistsAsync` checks whether a blob exists.

```csharp
bool exists = await blobs.BlobExistsAsync("documents", "2026/report.pdf");
```

## Get blob properties

`GetBlobDetailsAsync` reads size, content type, dates and metadata. Throws if the blob does not exist.

```csharp
BlobDetails details = await blobs.GetBlobDetailsAsync("documents", "2026/report.pdf");
```

## List blobs

`GetBlobsAsync` lists blobs, optionally only those whose names start with a prefix.

```csharp
await foreach (BlobDetails blob in blobs.GetBlobsAsync("documents", prefix: "2026/"))
    Console.WriteLine($"{blob.Name}: {blob.Size} bytes");
```

## Find blobs by tags

`FindBlobsByTagsAsync` finds blobs by tag across the account, or in one container. New tags can take a few seconds to be found.

```csharp
await foreach (BlobTagMatch match in blobs.FindBlobsByTagsAsync("\"project\" = 'apollo' AND \"status\" = 'final'"))
    Console.WriteLine($"{match.ContainerName}/{match.Name}");
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
