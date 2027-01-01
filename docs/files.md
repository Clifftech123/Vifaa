# Vifaa Files guide

One section per method of `IFileStorageClient`. In the examples, `files` is that interface.

## Setup

```csharp
using Vifaa;
using Vifaa.Files;        // IFileStorageClient
using Vifaa.Files.Models; // FileStorageItem, FileStorageDetails
using Azure.Storage.Files.Shares.Models; // ShareFileHttpHeaders, ShareServiceProperties and the other large Azure settings

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddFileStorage();
```

Failed requests to Azure throw `AzureStorageException`, which carries the HTTP status and the Azure error code.

Share names are 3 to 63 lowercase letters, numbers and single hyphens. Paths are relative to the share. They cannot start or end with a slash, and no part can end with a dot. Other names and paths throw `ArgumentException`.

[CreateShareIfNotExistsAsync](#createshareifnotexistsasync), [GetSharesAsync](#getsharesasync), [ShareExistsAsync](#shareexistsasync), [SetShareQuotaAsync](#setsharequotaasync), [DeleteShareAsync](#deleteshareasync), [CreateDirectoryIfNotExistsAsync](#createdirectoryifnotexistsasync), [GetFilesAndDirectoriesAsync](#getfilesanddirectoriesasync), [DirectoryExistsAsync](#directoryexistsasync), [DeleteDirectoryAsync](#deletedirectoryasync), [UploadFileAsync](#uploadfileasync), [OpenReadFileAsync](#openreadfileasync), [DownloadFileAsBytesAsync](#downloadfileasbytesasync), [FileExistsAsync](#fileexistsasync), [GetFileDetailsAsync](#getfiledetailsasync), [SetFileMetadataAsync](#setfilemetadataasync), [GetFileMetadataAsync](#getfilemetadataasync), [CopyFileAsync](#copyfileasync), [DeleteFileAsync](#deletefileasync)

**Shares:** [GetShareDetailsAsync](#getsharedetailsasync), [SetShareMetadataAsync](#setsharemetadataasync), [SetShareAccessTierAsync](#setshareaccesstierasync), [GetShareUsageAsync](#getshareusageasync), [GetShareAccessPolicyAsync](#getshareaccesspolicyasync), [SetShareAccessPolicyAsync](#setshareaccesspolicyasync), [CreateFilePermissionAsync](#createfilepermissionasync), [GetFilePermissionAsync](#getfilepermissionasync), [GetDeletedSharesAsync](#getdeletedsharesasync), [UndeleteShareAsync](#undeleteshareasync), [GetServicePropertiesAsync](#getservicepropertiesasync), [SetServicePropertiesAsync](#setservicepropertiesasync)

**Snapshots:** [CreateShareSnapshotAsync](#createsharesnapshotasync), [GetShareSnapshotsAsync](#getsharesnapshotsasync), [DeleteShareSnapshotAsync](#deletesharesnapshotasync), [OpenReadFileSnapshotAsync](#openreadfilesnapshotasync)

**Directories and renames:** [GetDirectoryDetailsAsync](#getdirectorydetailsasync), [SetDirectoryMetadataAsync](#setdirectorymetadataasync), [RenameDirectoryAsync](#renamedirectoryasync), [RenameFileAsync](#renamefileasync)

**Writing in ranges:** [CreateFileAsync](#createfileasync), [UploadRangeAsync](#uploadrangeasync), [UploadRangeFromUriAsync](#uploadrangefromuriasync), [ClearRangeAsync](#clearrangeasync), [GetFileRangesAsync](#getfilerangesasync), [ResizeFileAsync](#resizefileasync), [OpenWriteFileAsync](#openwritefileasync), [SetFileHttpHeadersAsync](#setfilehttpheadersasync), [StartCopyFileFromUriAsync](#startcopyfilefromuriasync), [AbortFileCopyAsync](#abortfilecopyasync)

**Leases:** [AcquireFileLeaseAsync](#acquirefileleaseasync), [ChangeFileLeaseAsync](#changefileleaseasync), [ReleaseFileLeaseAsync](#releasefileleaseasync), [BreakFileLeaseAsync](#breakfileleaseasync), [AcquireShareLeaseAsync](#acquireshareleaseasync), [RenewShareLeaseAsync](#renewshareleaseasync), [ChangeShareLeaseAsync](#changeshareleaseasync), [ReleaseShareLeaseAsync](#releaseshareleaseasync), [BreakShareLeaseAsync](#breakshareleaseasync)

**Open handles:** [GetDirectoryHandlesAsync](#getdirectoryhandlesasync), [GetFileHandlesAsync](#getfilehandlesasync), [CloseDirectoryHandlesAsync](#closedirectoryhandlesasync), [CloseFileHandlesAsync](#closefilehandlesasync), [CloseHandleAsync](#closehandleasync)

**NFS links:** [CreateHardLinkAsync](#createhardlinkasync), [CreateSymbolicLinkAsync](#createsymboliclinkasync), [GetSymbolicLinkTargetAsync](#getsymboliclinktargetasync)


## Permissions and costs

The client signs in with the account key or a SAS token from the storage settings. An identity is not used by default, because over the REST API it [ignores the permissions on files and folders](https://learn.microsoft.com/azure/storage/files/authorize-oauth-rest). To use one anyway, register a `ShareServiceClient` with `ShareTokenIntent.Backup` and give the identity **Storage File Data Privileged Contributor** or **Reader**; share settings, snapshots and service properties then also need a management role such as **Storage Account Contributor**.

Azure Files bills for the provisioned or used capacity, the operations, and snapshots as stored data. See [Azure Files pricing](https://azure.microsoft.com/pricing/details/storage/files/).

## CreateShareIfNotExistsAsync

Creates a file share. Returns `false` if it already exists.

```csharp
bool created = await files.CreateShareIfNotExistsAsync("documents");
```

## GetSharesAsync

Lists share names.

```csharp
await foreach (string name in files.GetSharesAsync())
    Console.WriteLine(name);
```

## ShareExistsAsync

Checks whether a share exists.

```csharp
bool exists = await files.ShareExistsAsync("documents");
```

## SetShareQuotaAsync

Limits how much a share can hold.

```csharp
await files.SetShareQuotaAsync("documents", quotaInGigabytes: 100);
```

## DeleteShareAsync

Deletes a share and everything in it. A share with snapshots is deleted only with `includeSnapshots`.

```csharp
bool deleted = await files.DeleteShareAsync("old-documents", includeSnapshots: true);
```

## CreateDirectoryIfNotExistsAsync

Creates a directory and any missing ones above it.

```csharp
await files.CreateDirectoryIfNotExistsAsync("documents", "reports/2026");
```

## GetFilesAndDirectoriesAsync

Lists what is directly inside a directory.

```csharp
await foreach (FileStorageItem item in files.GetFilesAndDirectoriesAsync("documents", "reports"))
    Console.WriteLine($"{item.Path} {(item.IsDirectory ? "directory" : item.Size)}");
```

## DirectoryExistsAsync

Checks whether a directory exists.

```csharp
bool exists = await files.DirectoryExistsAsync("documents", "reports");
```

## DeleteDirectoryAsync

Deletes an empty directory.

```csharp
bool deleted = await files.DeleteDirectoryAsync("documents", "reports/2025");
```

## UploadFileAsync

Uploads from a stream or bytes, creating missing directories. The content is written in place: if replacing a file fails part way, the old content is already gone.

```csharp
using (Stream content = File.OpenRead("march.pdf"))
    await files.UploadFileAsync("documents", "reports/2026/march.pdf", content);

await files.UploadFileAsync("documents", "notes.txt", new byte[] { 1, 2, 3 }, overwrite: false);
```

## OpenReadFileAsync

Streams a file. Returns `null` if there is none. A failure while you read the stream also throws `AzureStorageException`.

```csharp
using Stream? content = await files.OpenReadFileAsync("documents", "reports/2026/march.pdf");
if (content is not null)
    await content.CopyToAsync(Console.OpenStandardOutput());
```

## DownloadFileAsBytesAsync

Downloads a small file into memory.

```csharp
byte[]? bytes = await files.DownloadFileAsBytesAsync("documents", "notes.txt");
```

## FileExistsAsync

Checks whether a file exists.

```csharp
bool exists = await files.FileExistsAsync("documents", "notes.txt");
```

## GetFileDetailsAsync

Reads size, type, dates, ETag and metadata. Throws if there is no file.

```csharp
FileStorageDetails details = await files.GetFileDetailsAsync("documents", "notes.txt");
Console.WriteLine(details.Size);
```

## SetFileMetadataAsync

Replaces the metadata.

```csharp
await files.SetFileMetadataAsync("documents", "notes.txt", new Dictionary<string, string> { ["author"] = "ama" });
```

## GetFileMetadataAsync

Reads the metadata.

```csharp
IDictionary<string, string> metadata = await files.GetFileMetadataAsync("documents", "notes.txt");
```

## CopyFileAsync

Copies a file and waits for Azure to finish.

```csharp
await files.CopyFileAsync("documents", "notes.txt", "documents", "archive/notes.txt");
```

## DeleteFileAsync

Deletes a file. Returns `false` if there was none.

```csharp
bool deleted = await files.DeleteFileAsync("documents", "notes.txt");
```

## GetShareDetailsAsync

Reads the quota, tier, protocols and metadata of a share.

```csharp
FileShareDetails share = await files.GetShareDetailsAsync("documents");
Console.WriteLine($"{share.QuotaInGigabytes} GiB, {share.AccessTier}");
```

## SetShareMetadataAsync

Replaces the metadata of a share.

```csharp
await files.SetShareMetadataAsync("documents", new Dictionary<string, string> { ["owner"] = "finance" });
```

## SetShareAccessTierAsync

Moves a standard share to another tier: transaction optimized, hot or cool.

```csharp
await files.SetShareAccessTierAsync("archive", ShareAccessTier.Cool);
```

## GetShareUsageAsync

Reads how many bytes the share holds.

```csharp
long bytes = await files.GetShareUsageAsync("documents");
```

## GetShareAccessPolicyAsync

Reads the stored access policies of a share.

```csharp
foreach (ShareSignedIdentifier identifier in await files.GetShareAccessPolicyAsync("documents"))
    Console.WriteLine(identifier.Id);
```

## SetShareAccessPolicyAsync

Replaces the stored access policies, up to 5.

```csharp
await files.SetShareAccessPolicyAsync("documents", new[] {
    new ShareSignedIdentifier {
        Id = "read-only",
        AccessPolicy = new ShareAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "r" }
    }
});
```

## CreateFilePermissionAsync

Stores a Windows security descriptor in SDDL form once, and returns a key to use for many files.

```csharp
string permissionKey = await files.CreateFilePermissionAsync("documents", "O:BAG:SYD:(A;;FA;;;BA)");
```

## GetFilePermissionAsync

Reads a stored security descriptor in SDDL form.

```csharp
string sddl = await files.GetFilePermissionAsync("documents", permissionKey);
```

## GetDeletedSharesAsync

Lists soft-deleted shares that can still be restored.

```csharp
await foreach (FileDeletedShare deleted in files.GetDeletedSharesAsync())
    Console.WriteLine($"{deleted.Name} {deleted.VersionId}");
```

## UndeleteShareAsync

Restores a soft-deleted share with its files.

```csharp
await files.UndeleteShareAsync(deleted.Name, deleted.VersionId);
```

## GetServicePropertiesAsync

Reads the File service settings: metrics, CORS, soft delete and SMB settings.

```csharp
ShareServiceProperties settings = await files.GetServicePropertiesAsync();
```

## SetServicePropertiesAsync

Replaces the File service settings. Read them first and change what you need.

```csharp
settings.Cors.Clear();
await files.SetServicePropertiesAsync(settings);
```

## CreateShareSnapshotAsync

Takes a read-only snapshot of the whole share and returns its identifier.

```csharp
string snapshot = await files.CreateShareSnapshotAsync("documents");
```

## GetShareSnapshotsAsync

Lists the snapshots of a share.

```csharp
await foreach (string each in files.GetShareSnapshotsAsync("documents"))
    Console.WriteLine(each);
```

## DeleteShareSnapshotAsync

Deletes one snapshot. Returns `false` if it was not there.

```csharp
bool deleted = await files.DeleteShareSnapshotAsync("documents", snapshot);
```

## OpenReadFileSnapshotAsync

Opens a file as it was in a snapshot. Returns `null` if it was not there.

```csharp
await using Stream? old = await files.OpenReadFileSnapshotAsync("documents", "reports/q1.pdf", snapshot);
```

## GetDirectoryDetailsAsync

Reads the times, ETag and metadata of a directory.

```csharp
FileDirectoryDetails directory = await files.GetDirectoryDetailsAsync("documents", "reports");
```

## SetDirectoryMetadataAsync

Replaces the metadata of a directory.

```csharp
await files.SetDirectoryMetadataAsync("documents", "reports", new Dictionary<string, string> { ["year"] = "2026" });
```

## RenameDirectoryAsync

Renames or moves a directory in one step, within the share.

```csharp
await files.RenameDirectoryAsync("documents", "reports/draft", "reports/final");
```

## RenameFileAsync

Renames or moves a file in one step. Set `overwrite` to replace a file at the new path.

```csharp
await files.RenameFileAsync("documents", "reports/q1.tmp", "reports/q1.pdf", overwrite: true);
```

## CreateFileAsync

Creates an empty file of a fixed size, to fill in ranges. Up to 4 TiB.

```csharp
await files.CreateFileAsync("disks", "data.img", size: 1024L * 1024 * 1024);
```

## UploadRangeAsync

Writes up to 4 MiB at an offset of a file that exists.

```csharp
await files.UploadRangeAsync("disks", "data.img", offset: 0, chunk);
```

## UploadRangeFromUriAsync

Copies a range from another file or blob into a file, in the service.

```csharp
await files.UploadRangeFromUriAsync("disks", "data.img", offset: 0, sourceSasUri, sourceOffset: 0, length: 4 * 1024 * 1024);
```

## ClearRangeAsync

Clears a range, which then reads as zeros.

```csharp
await files.ClearRangeAsync("disks", "data.img", offset: 0, length: 4096);
```

## GetFileRangesAsync

Lists the ranges that hold data, or the ranges changed since a snapshot.

```csharp
foreach (FileRange range in await files.GetFileRangesAsync("disks", "data.img", previousSnapshot: snapshot))
    Console.WriteLine($"{range.Offset} +{range.Length}");
```

## ResizeFileAsync

Changes the size of a file. Shrinking it discards the data past the new end.

```csharp
await files.ResizeFileAsync("disks", "data.img", size: 2L * 1024 * 1024 * 1024);
```

## OpenWriteFileAsync

Opens a stream that writes a file of a known size in ranges as you write.

```csharp
await using (Stream output = await files.OpenWriteFileAsync("exports", "orders.csv", size: csvLength))
    await WriteOrdersAsCsvAsync(output);
```

## SetFileHttpHeadersAsync

Replaces the content type and other headers of a file. Headers you leave out are cleared.

```csharp
await files.SetFileHttpHeadersAsync("documents", "reports/q1.pdf", new ShareFileHttpHeaders { ContentType = "application/pdf" });
```

## StartCopyFileFromUriAsync

Starts a copy from a readable address and returns its copy id. Follow it with `GetFileDetailsAsync`.

```csharp
string copyId = await files.StartCopyFileFromUriAsync("imports", "data.csv", sourceSasUri);
```

## AbortFileCopyAsync

Stops a copy that is still running.

```csharp
await files.AbortFileCopyAsync("imports", "data.csv", copyId);
```

## AcquireFileLeaseAsync

Takes a lease that lasts until released, so only its holder can write or delete the file.

```csharp
string leaseId = await files.AcquireFileLeaseAsync("documents", "reports/q1.pdf");
await files.UploadRangeAsync("documents", "reports/q1.pdf", 0, chunk, leaseId);
```

## ChangeFileLeaseAsync

Gives a file lease a new id.

```csharp
await files.ChangeFileLeaseAsync("documents", "reports/q1.pdf", leaseId, Guid.NewGuid().ToString());
```

## ReleaseFileLeaseAsync

Ends a file lease.

```csharp
await files.ReleaseFileLeaseAsync("documents", "reports/q1.pdf", leaseId);
```

## BreakFileLeaseAsync

Ends a file lease without its id.

```csharp
await files.BreakFileLeaseAsync("documents", "reports/q1.pdf");
```

## AcquireShareLeaseAsync

Takes a lease on a share, so nobody can delete it without the lease id. 15 to 60 seconds, or until released.

```csharp
string shareLease = await files.AcquireShareLeaseAsync("documents", TimeSpan.FromSeconds(60));
```

## RenewShareLeaseAsync

Restarts the duration of a share lease.

```csharp
await files.RenewShareLeaseAsync("documents", shareLease);
```

## ChangeShareLeaseAsync

Gives a share lease a new id.

```csharp
await files.ChangeShareLeaseAsync("documents", shareLease, Guid.NewGuid().ToString());
```

## ReleaseShareLeaseAsync

Ends a share lease.

```csharp
await files.ReleaseShareLeaseAsync("documents", shareLease);
```

## BreakShareLeaseAsync

Ends a share lease without its id.

```csharp
await files.BreakShareLeaseAsync("documents");
```

## GetDirectoryHandlesAsync

Lists the handles SMB clients have open in a directory, or in the whole share.

```csharp
await foreach (FileHandle handle in files.GetDirectoryHandlesAsync("documents", "reports", recursive: true))
    Console.WriteLine($"{handle.Path} opened by {handle.ClientIp}");
```

## GetFileHandlesAsync

Lists the handles open on one file.

```csharp
await foreach (FileHandle handle in files.GetFileHandlesAsync("documents", "reports/q1.pdf"))
    Console.WriteLine(handle.HandleId);
```

## CloseDirectoryHandlesAsync

Closes every handle in a directory, such as before a migration.

```csharp
FileCloseHandlesResult result = await files.CloseDirectoryHandlesAsync("documents", "reports", recursive: true);
Console.WriteLine($"{result.ClosedCount} closed, {result.FailedCount} failed");
```

## CloseFileHandlesAsync

Closes every handle on a file, so a locked file can be changed.

```csharp
await files.CloseFileHandlesAsync("documents", "reports/q1.pdf");
```

## CloseHandleAsync

Closes one handle by its id.

```csharp
await files.CloseHandleAsync("documents", handle.HandleId);
```

## CreateHardLinkAsync

On an NFS share, gives a file a second path. Both name the same data.

```csharp
await files.CreateHardLinkAsync("nfs-data", "current/config.yaml", "releases/42/config.yaml");
```

## CreateSymbolicLinkAsync

On an NFS share, creates a link that points to a path.

```csharp
await files.CreateSymbolicLinkAsync("nfs-data", "current", "releases/42");
```

## GetSymbolicLinkTargetAsync

Reads where a symbolic link points.

```csharp
string target = await files.GetSymbolicLinkTargetAsync("nfs-data", "current");
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating storage accounts, NFS settings and private endpoints | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Setting Windows attributes, times and permission keys on each file | Set them on a `ShareFileClient` you configure, and pass it with `FromClient`. |
| Azure File Sync | A separate service with its own management API. |
