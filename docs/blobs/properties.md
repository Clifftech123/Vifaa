# Manage blob properties, metadata and tags

This article shows how to read and set the metadata, HTTP headers, content type and access tier of a blob, and its index tags.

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

## Get metadata

`GetBlobMetadataAsync` reads the metadata of a blob. Keys ignore case.

```csharp
IDictionary<string, string> metadata = await blobs.GetBlobMetadataAsync("documents", "2026/report.pdf");
```

## Set metadata

`SetBlobMetadataAsync` replaces all the metadata of a blob.

```csharp
await blobs.SetBlobMetadataAsync("documents", "2026/report.pdf", new Dictionary<string, string> { ["status"] = "final" });
```

## Set the content type

`SetBlobContentTypeAsync` changes the content type and keeps the other headers.

```csharp
await blobs.SetBlobContentTypeAsync("documents", "2026/report.pdf", "application/pdf");
```

## Set HTTP headers

`SetBlobHttpHeadersAsync` replaces the HTTP headers a blob is served with. Headers you leave out are cleared.

```csharp
await blobs.SetBlobHttpHeadersAsync("documents", "2026/report.pdf", new BlobHttpHeaders {
    ContentType = "application/pdf",
    CacheControl = "public, max-age=3600",
    ContentDisposition = "attachment; filename=report.pdf"
});
```

## Set the access tier

`SetBlobAccessTierAsync` moves a blob to a hot, cool, cold or archive tier.

```csharp
await blobs.SetBlobAccessTierAsync("documents", "2026/report.pdf", BlobAccessTier.Cool);
```

## Get index tags

`GetBlobTagsAsync` reads the index tags of a blob. Tags, unlike metadata, can be searched across the account.

```csharp
IDictionary<string, string> tags = await blobs.GetBlobTagsAsync("documents", "2026/report.pdf");
```

## Set index tags

`SetBlobTagsAsync` replaces every tag of a blob: up to 10, each key up to 128 characters and each value up to 256.

```csharp
await blobs.SetBlobTagsAsync("documents", "2026/report.pdf",
    new Dictionary<string, string> { ["project"] = "apollo", ["status"] = "final" });
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
