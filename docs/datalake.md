# Vifaa Data Lake guide

One section per method of `IDataLakeStorageClient`. In the examples, `lake` is that interface.

## Before you start

The storage account must have the [hierarchical namespace](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-namespace) enabled. It gives the account real directories, which can be renamed or deleted in one step. Turn it on when you [create the account](https://learn.microsoft.com/azure/storage/blobs/create-data-lake-storage-account), or [upgrade an existing one](https://learn.microsoft.com/azure/storage/blobs/upgrade-to-data-lake-storage-gen2-how-to). It cannot be turned off again. For accounts without it, use [Vifaa.Blobs](blobs.md).

## Setup

```csharp
using Vifaa;
using Vifaa.DataLake;        // IDataLakeStorageClient
using Vifaa.DataLake.Models; // DataLakePathItem, DataLakeFileDetails
using Azure.Storage.Files.DataLake.Models; // PathAccessControlItem, PathHttpHeaders and the other large Azure settings

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddDataLakeStorage();
```

To use managed identity, add [Vifaa.Identity](identity.md) and set only the account name:

```csharp
builder.Services.AddVifaa(options => options.Storage.AccountName = "<account>")
    .AddManagedIdentity()
    .AddDataLakeStorage();
```

A configured `DataLakeServiceClient` of the Azure SDK also works: `AddDataLakeStorage(_ => client)`.

The service address can be the `dfs` or the `blob` one. The Azure SDK uses both and works out one from the other, so a firewall must allow both, and private endpoints are [needed for both](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-known-issues#private-endpoints-for-azure-data-lake-storage). It cannot do that for a custom domain.

## Permissions and costs

With **managed identity**, give the application one of these roles on the storage account or on one file system:

| To | Role |
| --- | --- |
| Read and list | Storage Blob Data Reader |
| Also write, rename and delete | Storage Blob Data Contributor |
| Also change owners, access control lists and tags | Storage Blob Data Owner |

The Owner and Contributor roles of the account do not give access to the data, but they do allow the file system settings, access policies, file system leases and service properties. For access to single directories, use [access control lists](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-access-control-model).

An **account key** can do everything, so keep it in a secret store. A **SAS token** can be limited. Renaming and moving can need its Move permission as well.

You pay for the data you store and for [operations](https://learn.microsoft.com/azure/storage/blobs/map-rest-apis-transaction-categories):

- Reads and writes are billed for every 4 MiB, so many small files cost more than a few large ones.
- An upload is at least three writes: create, append and flush.
- A rename or move is an *iterative write*, priced per 100 operations where other writes are priced per 10,000. Rename one directory rather than each file in it.

See [Data Lake Storage pricing](https://azure.microsoft.com/pricing/details/storage/data-lake/).

## Good to know

- **Errors.** Failed requests throw `AzureStorageException`, which carries the HTTP status and the Azure error code. Something missing is `PathNotFound` or `FilesystemNotFound` when you list, write or rename, and `BlobNotFound` or `ContainerNotFound` when you read.
- **Names.** File system names are 3 to 63 lowercase letters, numbers and single hyphens. Paths are case-sensitive and use `/`. They cannot start or end with a slash, contain a backslash, or have an empty, `.` or `..` part. A new path in a rename cannot contain `?`. Other names and paths throw `ArgumentException`.
- **Files and directories.** Before a delete, rename or move, the client asks Azure what is at the path, which is one more read request. A rename or move throws `PathNotFound` when it finds a file instead of a directory, or the other way round. The look and the change are two requests, so do not let one writer replace a file by a directory of the same name, or the reverse, while another deletes or moves it.
- **One writer per file.** Do not upload to the same path from two places at once. Give each upload its own name, then rename.
- **Retries.** When a connection drops after Azure did the work, the retry can fail even though the first attempt worked: a rename reports `SourcePathNotFound`, and an upload `ConditionNotMet` or `PathAlreadyExists`. Check the path before you try again.
- **Events.** Azure raises `BlobCreated` twice for an upload. [Filter on the `FlushWithClose` operation](https://learn.microsoft.com/azure/event-grid/event-schema-blob-storage) to act only on complete files. An empty file never gets that one.

[GetFileSystemsAsync](#getfilesystemsasync), [CreateFileSystemIfNotExistsAsync](#createfilesystemifnotexistsasync), [FileSystemExistsAsync](#filesystemexistsasync), [DeleteFileSystemAsync](#deletefilesystemasync), [CreateDirectoryIfNotExistsAsync](#createdirectoryifnotexistsasync), [DirectoryExistsAsync](#directoryexistsasync), [DeleteDirectoryAsync](#deletedirectoryasync), [GetPathsAsync](#getpathsasync), [UploadFileAsync](#uploadfileasync), [OpenReadFileAsync](#openreadfileasync), [DownloadFileAsBytesAsync](#downloadfileasbytesasync), [FileExistsAsync](#fileexistsasync), [GetFileDetailsAsync](#getfiledetailsasync), [RenameFileAsync](#renamefileasync), [MoveFileAsync](#movefileasync), [RenameDirectoryAsync](#renamedirectoryasync), [MoveDirectoryAsync](#movedirectoryasync), [DeleteFileAsync](#deletefileasync)

**File systems and the account:** [GetFileSystemDetailsAsync](#getfilesystemdetailsasync), [SetFileSystemMetadataAsync](#setfilesystemmetadataasync), [GetFileSystemAccessPolicyAsync](#getfilesystemaccesspolicyasync), [SetFileSystemAccessPolicyAsync](#setfilesystemaccesspolicyasync), [GetDeletedFileSystemsAsync](#getdeletedfilesystemsasync), [UndeleteFileSystemAsync](#undeletefilesystemasync), [GetDeletedPathsAsync](#getdeletedpathsasync), [UndeletePathAsync](#undeletepathasync), [GetServicePropertiesAsync](#getservicepropertiesasync), [SetServicePropertiesAsync](#setservicepropertiesasync)

**Access control:** [GetAccessControlAsync](#getaccesscontrolasync), [SetAccessControlListAsync](#setaccesscontrollistasync), [SetPermissionsAsync](#setpermissionsasync), [SetOwnerAsync](#setownerasync), [SetAccessControlRecursiveAsync](#setaccesscontrolrecursiveasync), [UpdateAccessControlRecursiveAsync](#updateaccesscontrolrecursiveasync), [RemoveAccessControlRecursiveAsync](#removeaccesscontrolrecursiveasync)

**Properties and tags:** [GetDirectoryDetailsAsync](#getdirectorydetailsasync), [SetPathMetadataAsync](#setpathmetadataasync), [SetFileHttpHeadersAsync](#setfilehttpheadersasync), [GetPathTagsAsync](#getpathtagsasync), [SetPathTagsAsync](#setpathtagsasync)

**Writing in steps:** [CreateFileAsync](#createfileasync), [AppendFileAsync](#appendfileasync), [FlushFileAsync](#flushfileasync), [OpenWriteFileAsync](#openwritefileasync), [ScheduleFileDeletionAsync](#schedulefiledeletionasync), [QueryFileAsync](#queryfileasync)

**Leases:** [AcquirePathLeaseAsync](#acquirepathleaseasync), [RenewPathLeaseAsync](#renewpathleaseasync), [ChangePathLeaseAsync](#changepathleaseasync), [ReleasePathLeaseAsync](#releasepathleaseasync), [BreakPathLeaseAsync](#breakpathleaseasync), [AcquireFileSystemLeaseAsync](#acquirefilesystemleaseasync), [RenewFileSystemLeaseAsync](#renewfilesystemleaseasync), [ChangeFileSystemLeaseAsync](#changefilesystemleaseasync), [ReleaseFileSystemLeaseAsync](#releasefilesystemleaseasync), [BreakFileSystemLeaseAsync](#breakfilesystemleaseasync)

**Sign-in links:** [GenerateFileUserDelegationSasUriAsync](#generatefileuserdelegationsasuriasync), [GenerateDirectoryUserDelegationSasUriAsync](#generatedirectoryuserdelegationsasuriasync), [GenerateFileSystemUserDelegationSasUriAsync](#generatefilesystemuserdelegationsasuriasync)

## GetFileSystemsAsync

Lists file system names. A file system is the same thing as a blob container.

```csharp
await foreach (string name in lake.GetFileSystemsAsync())
    Console.WriteLine(name);
```

## CreateFileSystemIfNotExistsAsync

Creates a private file system. Returns `false` if it already exists.

```csharp
bool created = await lake.CreateFileSystemIfNotExistsAsync("sales");
```

## FileSystemExistsAsync

Checks whether a file system exists.

```csharp
bool exists = await lake.FileSystemExistsAsync("sales");
```

## DeleteFileSystemAsync

Deletes a file system and everything in it. Returns `false` if there was none.

```csharp
bool deleted = await lake.DeleteFileSystemAsync("old-sales");
```

## CreateDirectoryIfNotExistsAsync

Creates a directory and any missing ones above it. Returns `false` if the path is taken. An upload creates its own directories, so you only need this for an empty one.

```csharp
bool created = await lake.CreateDirectoryIfNotExistsAsync("sales", "raw/2026");
```

## DirectoryExistsAsync

Checks whether a directory exists. A file at the path gives `false`.

```csharp
bool exists = await lake.DirectoryExistsAsync("sales", "raw/2026");
```

## DeleteDirectoryAsync

Deletes a directory **and everything in it**. Returns `false` if there was none. A file at the path is left alone. If a large delete fails part way, call it again.

```csharp
bool deleted = await lake.DeleteDirectoryAsync("sales", "raw/2020");
```

## GetPathsAsync

Lists files and directories: one level, or everything below with `recursive: true`. Without a directory, it starts at the top. Pages are fetched as you read.

A directory that does not exist throws while you read, with the error code `PathNotFound`. An empty one gives no items.

```csharp
await foreach (DataLakePathItem item in lake.GetPathsAsync("sales", "raw/2026", recursive: true))
    Console.WriteLine($"{item.Path} {(item.IsDirectory ? "directory" : item.Size)}");
```

## UploadFileAsync

Uploads from a stream or bytes, creating missing directories. The stream does not need a known length, and no more than 8 MiB of it is held in memory.

The file is empty until everything has arrived, and a failed upload is removed again. If you cancel or lose the connection at the very start, an empty file can stay behind. By default an existing file is replaced. With `overwrite: false`, an existing file gives the error code `PathAlreadyExists`.

```csharp
using (Stream content = File.OpenRead("march.csv"))
    await lake.UploadFileAsync("sales", "raw/2026/march.csv", content, "text/csv");

await lake.UploadFileAsync("sales", "notes.txt", new byte[] { 1, 2, 3 }, overwrite: false);
```

## OpenReadFileAsync

Streams a file. Returns `null` if there is none. A failure while you read the stream also throws `AzureStorageException`.

```csharp
using Stream? content = await lake.OpenReadFileAsync("sales", "raw/2026/march.csv");
if (content is not null)
    await content.CopyToAsync(Console.OpenStandardOutput());
```

## DownloadFileAsBytesAsync

Downloads a small file into memory. Returns `null` if there is none.

```csharp
byte[]? bytes = await lake.DownloadFileAsBytesAsync("sales", "notes.txt");
```

## FileExistsAsync

Checks whether a file exists. A directory at the path gives `false`.

```csharp
bool exists = await lake.FileExistsAsync("sales", "notes.txt");
```

## GetFileDetailsAsync

Reads size, type, dates, access tier, ETag and metadata. Throws if there is no file.

```csharp
DataLakeFileDetails details = await lake.GetFileDetailsAsync("sales", "notes.txt");
Console.WriteLine(details.Size);
```

## RenameFileAsync

Gives a file a new path, creating missing directories. An existing file is kept unless you pass `overwrite: true`.

Use it to replace a file that others are reading. They get the old content until the new content is complete:

```csharp
using (Stream content = File.OpenRead("prices.csv"))
    await lake.UploadFileAsync("sales", "prices.csv.tmp", content, "text/csv");

await lake.RenameFileAsync("sales", "prices.csv.tmp", "prices.csv", overwrite: true);
```

## MoveFileAsync

Moves a file to another file system in the same account, without copying it.

```csharp
await lake.MoveFileAsync("inbox", "march.csv", "sales", "raw/2026/march.csv");
```

## RenameDirectoryAsync

Gives a directory and everything in it a new path, in one atomic step, however many files it holds. It never replaces what is at the new path: that gives an error such as `PathAlreadyExists`.

```csharp
await lake.RenameDirectoryAsync("sales", "staging/run-42", "published/run-42");
```

## MoveDirectoryAsync

Moves a directory to another file system in the same account, with the same rules.

```csharp
await lake.MoveDirectoryAsync("inbox", "march", "sales", "raw/2026/march");
```

## DeleteFileAsync

Deletes a file. Returns `false` if there was none. A directory at the path is left alone.

```csharp
bool deleted = await lake.DeleteFileAsync("sales", "notes.txt");
```

## GetFileSystemDetailsAsync

Reads the public access, lease state, holds and metadata of a file system.

```csharp
DataLakeFileSystemDetails fileSystem = await lake.GetFileSystemDetailsAsync("raw");
```

## SetFileSystemMetadataAsync

Replaces the metadata of a file system.

```csharp
await lake.SetFileSystemMetadataAsync("raw", new Dictionary<string, string> { ["team"] = "analytics" });
```

## GetFileSystemAccessPolicyAsync

Reads the stored access policies and public access level of a file system.

```csharp
FileSystemAccessPolicy policy = await lake.GetFileSystemAccessPolicyAsync("raw");
```

## SetFileSystemAccessPolicyAsync

Replaces the stored access policies, up to 5.

```csharp
await lake.SetFileSystemAccessPolicyAsync("raw", new[] {
    new DataLakeSignedIdentifier {
        Id = "read-only",
        AccessPolicy = new DataLakeAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "rl" }
    }
});
```

## GetDeletedFileSystemsAsync

Lists soft-deleted file systems that can still be restored.

```csharp
await foreach (DataLakeDeletedFileSystem deleted in lake.GetDeletedFileSystemsAsync())
    Console.WriteLine($"{deleted.Name} {deleted.VersionId}");
```

## UndeleteFileSystemAsync

Restores a soft-deleted file system.

```csharp
await lake.UndeleteFileSystemAsync(deleted.Name, deleted.VersionId);
```

## GetDeletedPathsAsync

Lists soft-deleted files and directories that can still be restored.

```csharp
await foreach (DataLakeDeletedPath deleted in lake.GetDeletedPathsAsync("raw", "2026/01"))
    Console.WriteLine($"{deleted.Path} {deleted.DeletionId}");
```

## UndeletePathAsync

Restores a soft-deleted path by its deletion id.

```csharp
await lake.UndeletePathAsync("raw", deleted.Path, deleted.DeletionId);
```

## GetServicePropertiesAsync

Reads the service settings: logging, metrics, CORS, soft delete and static websites.

```csharp
DataLakeServiceProperties settings = await lake.GetServicePropertiesAsync();
```

## SetServicePropertiesAsync

Replaces the service settings. Read them first and change what you need.

```csharp
settings.DeleteRetentionPolicy = new DataLakeRetentionPolicy { Enabled = true, Days = 14 };
await lake.SetServicePropertiesAsync(settings);
```

## GetAccessControlAsync

Reads the owner, group, permissions and access control list of a path. Ask for user principal names instead of object ids with `userPrincipalName`.

```csharp
PathAccessControl access = await lake.GetAccessControlAsync("raw", "2026/01");
foreach (PathAccessControlItem entry in access.AccessControlList)
    Console.WriteLine(entry);
```

## SetAccessControlListAsync

Replaces the access control list of one path.

```csharp
await lake.SetAccessControlListAsync("raw", "2026/01",
    PathAccessControlExtensions.ParseAccessControlList("user::rwx,group::r-x,other::---,user:<object-id>:r-x"));
```

## SetPermissionsAsync

Sets the POSIX permissions of one path, in symbolic or octal form.

```csharp
await lake.SetPermissionsAsync("raw", "2026/01/orders.csv", "rw-r-----");
```

## SetOwnerAsync

Changes the owner or the owning group of a path. It needs the super-user, such as the Storage Blob Data Owner role.

```csharp
await lake.SetOwnerAsync("raw", "2026/01", owner: "<object-id>", group: "<group-object-id>");
```

## SetAccessControlRecursiveAsync

Replaces the access control list of a directory and everything under it. A large tree is changed in batches; when `continueOnFailure` is set, failures are counted and the token lets you resume.

```csharp
var acl = PathAccessControlExtensions.ParseAccessControlList("user::rwx,group::r-x,other::---");
DataLakeAccessControlChangeResult result = await lake.SetAccessControlRecursiveAsync("raw", "2026", acl, continueOnFailure: true);
Console.WriteLine($"{result.DirectoriesChanged} directories, {result.FilesChanged} files, {result.FailureCount} failed");
```

## UpdateAccessControlRecursiveAsync

Adds or changes entries under a directory, keeping the others.

```csharp
await lake.UpdateAccessControlRecursiveAsync("raw", "2026",
    PathAccessControlExtensions.ParseAccessControlList("user:<object-id>:r-x,default:user:<object-id>:r-x"));
```

## RemoveAccessControlRecursiveAsync

Removes entries under a directory.

```csharp
await lake.RemoveAccessControlRecursiveAsync("raw", "2026",
    RemovePathAccessControlItem.ParseAccessControlList("user:<object-id>"));
```

## GetDirectoryDetailsAsync

Reads the owner, permissions, times and metadata of a directory.

```csharp
DataLakeDirectoryDetails directory = await lake.GetDirectoryDetailsAsync("raw", "2026/01");
```

## SetPathMetadataAsync

Replaces the metadata of a file or directory.

```csharp
await lake.SetPathMetadataAsync("raw", "2026/01/orders.csv", new Dictionary<string, string> { ["source"] = "erp" });
```

## SetFileHttpHeadersAsync

Replaces the headers a file is served with.

```csharp
await lake.SetFileHttpHeadersAsync("raw", "2026/01/orders.csv", new PathHttpHeaders { ContentType = "text/csv" });
```

## GetPathTagsAsync

Reads the index tags of a file.

```csharp
IDictionary<string, string> tags = await lake.GetPathTagsAsync("raw", "2026/01/orders.csv");
```

## SetPathTagsAsync

Replaces the index tags of a file, up to 10.

```csharp
await lake.SetPathTagsAsync("raw", "2026/01/orders.csv", new Dictionary<string, string> { ["status"] = "validated" });
```

## CreateFileAsync

Creates an empty file, to write with append and flush. Returns its ETag.

```csharp
await lake.CreateFileAsync("raw", "logs/today.log", overwrite: true);
```

## AppendFileAsync

Sends data to a file at an offset. It is not visible until flushed. Up to 4,000 MiB a call.

```csharp
await lake.AppendFileAsync("raw", "logs/today.log", offset: 0, firstChunk);
await lake.AppendFileAsync("raw", "logs/today.log", offset: firstChunk.Length, secondChunk);
```

## FlushFileAsync

Makes appended data visible, up to a position: the total length. With `close`, the `FlushWithClose` event is raised.

```csharp
await lake.FlushFileAsync("raw", "logs/today.log", position: firstChunk.Length + secondChunk.Length);
```

## OpenWriteFileAsync

Opens a stream that appends as you write and flushes when disposed.

```csharp
await using (Stream output = await lake.OpenWriteFileAsync("curated", "orders.parquet"))
    await WriteParquetAsync(output);
```

## ScheduleFileDeletionAsync

Has the service delete a file at a time. Pass `null` to cancel.

```csharp
await lake.ScheduleFileDeletionAsync("raw", "tmp/extract.csv", DateTimeOffset.UtcNow.AddDays(7));
```

## QueryFileAsync

Runs a SQL query on a CSV or JSON file in the service and streams back only the result.

```csharp
await using Stream rows = await lake.QueryFileAsync("raw", "2026/01/orders.csv",
    "SELECT * FROM BlobStorage WHERE _3 > 100",
    new DataLakeQueryOptions { InputTextConfiguration = new DataLakeQueryCsvTextOptions { HasHeaders = true } });
```

## AcquirePathLeaseAsync

Takes a lease on a file or directory, so only its holder can write or delete it. 15 to 60 seconds, or until released.

```csharp
string leaseId = await lake.AcquirePathLeaseAsync("raw", "2026/01/orders.csv", TimeSpan.FromSeconds(30));
```

## RenewPathLeaseAsync

Restarts the duration of a path lease.

```csharp
await lake.RenewPathLeaseAsync("raw", "2026/01/orders.csv", leaseId);
```

## ChangePathLeaseAsync

Gives a path lease a new id.

```csharp
await lake.ChangePathLeaseAsync("raw", "2026/01/orders.csv", leaseId, Guid.NewGuid().ToString());
```

## ReleasePathLeaseAsync

Ends a path lease.

```csharp
await lake.ReleasePathLeaseAsync("raw", "2026/01/orders.csv", leaseId);
```

## BreakPathLeaseAsync

Ends a path lease without its id. Returns how long until it ends.

```csharp
TimeSpan remaining = await lake.BreakPathLeaseAsync("raw", "2026/01/orders.csv");
```

## AcquireFileSystemLeaseAsync

Takes a lease on a file system, so nobody can delete it without the lease id.

```csharp
string fileSystemLease = await lake.AcquireFileSystemLeaseAsync("raw", TimeSpan.FromSeconds(60));
```

## RenewFileSystemLeaseAsync

Restarts the duration of a file system lease.

```csharp
await lake.RenewFileSystemLeaseAsync("raw", fileSystemLease);
```

## ChangeFileSystemLeaseAsync

Gives a file system lease a new id.

```csharp
await lake.ChangeFileSystemLeaseAsync("raw", fileSystemLease, Guid.NewGuid().ToString());
```

## ReleaseFileSystemLeaseAsync

Ends a file system lease.

```csharp
await lake.ReleaseFileSystemLeaseAsync("raw", fileSystemLease);
```

## BreakFileSystemLeaseAsync

Ends a file system lease without its id.

```csharp
TimeSpan remaining = await lake.BreakFileSystemLeaseAsync("raw");
```

## GenerateFileUserDelegationSasUriAsync

Creates a link to one file, signed with the identity of the application. A link lasts up to 7 days. It needs the `generateUserDelegationKey` action, which **Storage Blob Delegator** grants.

```csharp
Uri link = await lake.GenerateFileUserDelegationSasUriAsync("raw", "2026/01/orders.csv", TimeSpan.FromMinutes(15));
```

## GenerateDirectoryUserDelegationSasUriAsync

Creates a link to a directory and everything in it.

```csharp
Uri link = await lake.GenerateDirectoryUserDelegationSasUriAsync("raw", "2026/01", TimeSpan.FromHours(1));
```

## GenerateFileSystemUserDelegationSasUriAsync

Creates a link to a whole file system.

```csharp
Uri link = await lake.GenerateFileSystemUserDelegationSasUriAsync("raw", TimeSpan.FromHours(1),
    DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List);
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating accounts and turning on the hierarchical namespace | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Customer-provided encryption keys and encryption scopes on each request | Set them on a `DataLakeServiceClient` you configure, and pass it with `FromClient`. |
| Access control changes with progress callbacks | The recursive methods return the counts and a token to resume; use `DataLakePathClient` for per-batch callbacks. |
