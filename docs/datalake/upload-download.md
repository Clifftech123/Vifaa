# Upload and download files

This article shows how to upload a file, read it as a stream or bytes, check and inspect files, and query CSV or JSON files in the service.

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

## Upload a file

`UploadFileAsync` uploads from a stream or bytes, creating missing directories. The stream does not need a known length, and no more than 8 MiB of it is held in memory.

The file is empty until everything has arrived, and a failed upload is removed again. If you cancel or lose the connection at the very start, an empty file can stay behind. By default an existing file is replaced. With `overwrite: false`, an existing file gives the error code `PathAlreadyExists`.

```csharp
using (Stream content = File.OpenRead("march.csv"))
    await lake.UploadFileAsync("sales", "raw/2026/march.csv", content, "text/csv");

await lake.UploadFileAsync("sales", "notes.txt", new byte[] { 1, 2, 3 }, overwrite: false);
```

## Read a file as a stream

`OpenReadFileAsync` streams a file. Returns `null` if there is none. A failure while you read the stream also throws `AzureStorageException`.

```csharp
using Stream? content = await lake.OpenReadFileAsync("sales", "raw/2026/march.csv");
if (content is not null)
    await content.CopyToAsync(Console.OpenStandardOutput());
```

## Download a file as bytes

`DownloadFileAsBytesAsync` downloads a small file into memory. Returns `null` if there is none.

```csharp
byte[]? bytes = await lake.DownloadFileAsBytesAsync("sales", "notes.txt");
```

## Check that a file exists

`FileExistsAsync` checks whether a file exists. A directory at the path gives `false`.

```csharp
bool exists = await lake.FileExistsAsync("sales", "notes.txt");
```

## Get file properties

`GetFileDetailsAsync` reads size, type, dates, access tier, ETag and metadata. Throws if there is no file.

```csharp
DataLakeFileDetails details = await lake.GetFileDetailsAsync("sales", "notes.txt");
Console.WriteLine(details.Size);
```

## Query a CSV or JSON file

`QueryFileAsync` runs a SQL query on a CSV or JSON file in the service and streams back only the result.

```csharp
await using Stream rows = await lake.QueryFileAsync("raw", "2026/01/orders.csv",
    "SELECT * FROM BlobStorage WHERE _3 > 100",
    new DataLakeQueryOptions { InputTextConfiguration = new DataLakeQueryCsvTextOptions { HasHeaders = true } });
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
