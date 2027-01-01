# Download blobs

This article shows how to read a blob as a stream, as bytes or into a file, and how to query the contents of a CSV or JSON blob in the service.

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

## Read a blob as a stream

`OpenReadBlobAsync` opens a blob as a stream. Returns `null` if it does not exist.

```csharp
await using Stream? content = await blobs.OpenReadBlobAsync("documents", "2026/report.pdf");
```

## Download a blob as bytes

`DownloadBlobAsBytesAsync` downloads a small blob into memory. Returns `null` if it does not exist.

```csharp
byte[]? bytes = await blobs.DownloadBlobAsBytesAsync("documents", "hello.txt");
```

## Download a blob to a file

`DownloadBlobToFileAsync` downloads to a local file. A failed download leaves no half-written file.

```csharp
await blobs.DownloadBlobToFileAsync("documents", "2026/report.pdf", "report.pdf");
```

## Query a CSV or JSON blob

`QueryBlobAsync` runs a SQL query on a CSV or JSON blob in the service and streams back only the result.

```csharp
await using Stream rows = await blobs.QueryBlobAsync("exports", "orders.csv",
    "SELECT * FROM BlobStorage WHERE _3 > 100",
    new BlobQueryOptions { InputTextConfiguration = new BlobQueryCsvTextOptions { HasHeaders = true } });
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
