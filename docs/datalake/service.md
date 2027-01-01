# Manage service settings

This article shows how to read and change the settings of the service, such as logging, CORS and soft delete.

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

## Get service settings

`GetServicePropertiesAsync` reads the service settings: logging, metrics, CORS, soft delete and static websites.

```csharp
DataLakeServiceProperties settings = await lake.GetServicePropertiesAsync();
```

## Set service settings

`SetServicePropertiesAsync` replaces the service settings. Read them first and change what you need.

```csharp
settings.DeleteRetentionPolicy = new DataLakeRetentionPolicy { Enabled = true, Days = 14 };
await lake.SetServicePropertiesAsync(settings);
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
