# Write files in steps

A file can be written in parts: create it, append data, then flush to make the data readable. This article shows how, and how to schedule a file for deletion.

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

## Create an empty file

`CreateFileAsync` creates an empty file, to write with append and flush. Returns its ETag.

```csharp
await lake.CreateFileAsync("raw", "logs/today.log", overwrite: true);
```

## Append data

`AppendFileAsync` sends data to a file at an offset. It is not visible until flushed. Up to 4,000 MiB a call.

```csharp
await lake.AppendFileAsync("raw", "logs/today.log", offset: 0, firstChunk);
await lake.AppendFileAsync("raw", "logs/today.log", offset: firstChunk.Length, secondChunk);
```

## Flush appended data

`FlushFileAsync` makes appended data visible, up to a position: the total length. With `close`, the `FlushWithClose` event is raised.

```csharp
await lake.FlushFileAsync("raw", "logs/today.log", position: firstChunk.Length + secondChunk.Length);
```

## Write a file through a stream

`OpenWriteFileAsync` opens a stream that appends as you write and flushes when disposed.

```csharp
await using (Stream output = await lake.OpenWriteFileAsync("curated", "orders.parquet"))
    await WriteParquetAsync(output);
```

## Schedule a file for deletion

`ScheduleFileDeletionAsync` has the service delete a file at a time. Pass `null` to cancel.

```csharp
await lake.ScheduleFileDeletionAsync("raw", "tmp/extract.csv", DateTimeOffset.UtcNow.AddDays(7));
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
