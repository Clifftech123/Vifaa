# Manage file properties and permissions

This article shows how to read and set file metadata and HTTP headers, and how to store and read Windows (SDDL) permissions.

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

## Get metadata

`GetFileMetadataAsync` reads the metadata.

```csharp
IDictionary<string, string> metadata = await files.GetFileMetadataAsync("documents", "notes.txt");
```

## Set metadata

`SetFileMetadataAsync` replaces the metadata.

```csharp
await files.SetFileMetadataAsync("documents", "notes.txt", new Dictionary<string, string> { ["author"] = "ama" });
```

## Set HTTP headers

`SetFileHttpHeadersAsync` replaces the content type and other headers of a file. Headers you leave out are cleared.

```csharp
await files.SetFileHttpHeadersAsync("documents", "reports/q1.pdf", new ShareFileHttpHeaders { ContentType = "application/pdf" });
```

## Store a Windows permission

`CreateFilePermissionAsync` stores a Windows security descriptor in SDDL form once, and returns a key to use for many files.

```csharp
string permissionKey = await files.CreateFilePermissionAsync("documents", "O:BAG:SYD:(A;;FA;;;BA)");
```

## Get a Windows permission

`GetFilePermissionAsync` reads a stored security descriptor in SDDL form.

```csharp
string sddl = await files.GetFilePermissionAsync("documents", permissionKey);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
