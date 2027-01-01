# Manage File service settings

This article shows how to read and change the settings of the File service, such as SMB options, CORS and soft delete.

## Prerequisites

- The `Vifaa.Files` package, with `IFileStorageClient` registered as shown in the [Azure Files overview](index.md). In the examples, `files` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.Files;        // IFileStorageClient
using Vifaa.Files.Models; // FileStorageItem, FileStorageDetails
using Azure.Storage.Files.Shares.Models; // ShareFileHttpHeaders, ShareServiceProperties and the other large Azure settings
using Azure.Storage.Sas;                  // AccountSasPermissions, for account links
```

## Get service settings

`GetServicePropertiesAsync` reads the File service settings: metrics, CORS, soft delete and SMB settings.

```csharp
ShareServiceProperties settings = await files.GetServicePropertiesAsync();
```

## Set service settings

`SetServicePropertiesAsync` replaces the File service settings. Read them first and change what you need.

```csharp
settings.Cors.Clear();
await files.SetServicePropertiesAsync(settings);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
