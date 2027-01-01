# Manage open handles

A handle is a file or directory that an SMB client has open. This article shows how to list and close handles, for example before you delete a file that is in use.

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

## List the handles of a file

`GetFileHandlesAsync` lists the handles open on one file.

```csharp
await foreach (FileHandle handle in files.GetFileHandlesAsync("documents", "reports/q1.pdf"))
    Console.WriteLine(handle.HandleId);
```

## List the handles of a directory

`GetDirectoryHandlesAsync` lists the handles SMB clients have open in a directory, or in the whole share.

```csharp
await foreach (FileHandle handle in files.GetDirectoryHandlesAsync("documents", "reports", recursive: true))
    Console.WriteLine($"{handle.Path} opened by {handle.ClientIp}");
```

## Close a handle

`CloseHandleAsync` closes one handle by its id.

```csharp
await files.CloseHandleAsync("documents", handle.HandleId);
```

## Close every handle of a file

`CloseFileHandlesAsync` closes every handle on a file, so a locked file can be changed.

```csharp
await files.CloseFileHandlesAsync("documents", "reports/q1.pdf");
```

## Close every handle of a directory

`CloseDirectoryHandlesAsync` closes every handle in a directory, such as before a migration.

```csharp
FileCloseHandlesResult result = await files.CloseDirectoryHandlesAsync("documents", "reports", recursive: true);
Console.WriteLine($"{result.ClosedCount} closed, {result.FailedCount} failed");
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
