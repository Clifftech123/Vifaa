# Manage path properties and tags

This article shows how to set metadata and HTTP headers, and read and set index tags.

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

## Set metadata

`SetPathMetadataAsync` replaces the metadata of a file or directory.

```csharp
await lake.SetPathMetadataAsync("raw", "2026/01/orders.csv", new Dictionary<string, string> { ["source"] = "erp" });
```

## Set HTTP headers

`SetFileHttpHeadersAsync` replaces the headers a file is served with.

```csharp
await lake.SetFileHttpHeadersAsync("raw", "2026/01/orders.csv", new PathHttpHeaders { ContentType = "text/csv" });
```

## Get index tags

`GetPathTagsAsync` reads the index tags of a file.

```csharp
IDictionary<string, string> tags = await lake.GetPathTagsAsync("raw", "2026/01/orders.csv");
```

## Set index tags

`SetPathTagsAsync` replaces the index tags of a file, up to 10.

```csharp
await lake.SetPathTagsAsync("raw", "2026/01/orders.csv", new Dictionary<string, string> { ["status"] = "validated" });
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
