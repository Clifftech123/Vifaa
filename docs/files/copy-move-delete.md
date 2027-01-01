# Copy, rename and delete files

This article shows how to copy files within the account or from any address, rename them and delete them.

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

## Copy a file

`CopyFileAsync` copies a file and waits for Azure to finish.

```csharp
await files.CopyFileAsync("documents", "notes.txt", "documents", "archive/notes.txt");
```

## Start a copy from an address

`StartCopyFileFromUriAsync` starts a copy from a readable address and returns its copy id. Follow it with `GetFileDetailsAsync`.

```csharp
string copyId = await files.StartCopyFileFromUriAsync("imports", "data.csv", sourceSasUri);
```

## Stop a pending copy

`AbortFileCopyAsync` stops a copy that is still running.

```csharp
await files.AbortFileCopyAsync("imports", "data.csv", copyId);
```

## Rename a file

`RenameFileAsync` renames or moves a file in one step. Set `overwrite` to replace a file at the new path.

```csharp
await files.RenameFileAsync("documents", "reports/q1.tmp", "reports/q1.pdf", overwrite: true);
```

## Delete a file

`DeleteFileAsync` deletes a file. Returns `false` if there was none.

```csharp
bool deleted = await files.DeleteFileAsync("documents", "notes.txt");
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
