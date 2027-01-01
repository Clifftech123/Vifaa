# Vifaa Blobs guide

One section per method of `IBlobStorageClient`. In the examples, `blobs` is that interface.

Large settings, such as service properties, access policies and HTTP headers, use the Azure SDK types, so every option the service has is there.

## Setup

```csharp
using System.Text;         // Encoding, in the text examples
using Vifaa;
using Vifaa.Blobs;        // IBlobStorageClient
using Vifaa.Blobs.Models; // BlobDetails, BlobAccessTier and the other data types
using Azure.Storage.Blobs.Models; // BlobHttpHeaders, BlobServiceProperties and the other large Azure settings

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddBlobStorage();
```

Failed requests to Azure throw `AzureStorageException`, which carries the HTTP status and the Azure error code.

**Containers:** [CreateContainerIfNotExistsAsync](#createcontainerifnotexistsasync), [DeleteContainerAsync](#deletecontainerasync), [ContainerExistsAsync](#containerexistsasync), [GetContainersAsync](#getcontainersasync), [GetContainerDetailsAsync](#getcontainerdetailsasync), [SetContainerMetadataAsync](#setcontainermetadataasync)

**Uploads:** [UploadBlobAsync](#uploadblobasync), [UploadBlobFromFileAsync](#uploadblobfromfileasync), [UploadBlobsFromFilesAsync](#uploadblobsfromfilesasync)

**Downloads:** [OpenReadBlobAsync](#openreadblobasync), [DownloadBlobAsBytesAsync](#downloadblobasbytesasync), [DownloadBlobToFileAsync](#downloadblobtofileasync)

**Finding blobs:** [GetBlobUri](#getbloburi), [BlobExistsAsync](#blobexistsasync), [GetBlobDetailsAsync](#getblobdetailsasync), [GetBlobsAsync](#getblobsasync)

**Metadata and tiers:** [GetBlobMetadataAsync](#getblobmetadataasync), [SetBlobMetadataAsync](#setblobmetadataasync), [SetBlobContentTypeAsync](#setblobcontenttypeasync), [SetBlobAccessTierAsync](#setblobaccesstierasync)

**Copy, move and delete:** [CopyBlobAsync](#copyblobasync), [MoveBlobAsync](#moveblobasync), [RenameBlobAsync](#renameblobasync), [DeleteBlobAsync](#deleteblobasync), [DeleteBlobsAsync](#deleteblobsasync)

**Snapshots:** [CreateBlobSnapshotAsync](#createblobsnapshotasync), [GetBlobSnapshotsAsync](#getblobsnapshotsasync)

**Temporary links:** [GenerateBlobSasUri](#generateblobsasuri), [GenerateContainerSasUri](#generatecontainersasuri)

**Tags and headers:** [GetBlobTagsAsync](#getblobtagsasync), [SetBlobTagsAsync](#setblobtagsasync), [FindBlobsByTagsAsync](#findblobsbytagsasync), [SetBlobHttpHeadersAsync](#setblobhttpheadersasync)

**Versions, snapshots and soft delete:** [GetBlobVersionsAsync](#getblobversionsasync), [OpenReadBlobVersionAsync](#openreadblobversionasync), [DeleteBlobVersionAsync](#deleteblobversionasync), [PromoteBlobVersionAsync](#promoteblobversionasync), [OpenReadBlobSnapshotAsync](#openreadblobsnapshotasync), [DeleteBlobSnapshotAsync](#deleteblobsnapshotasync), [UndeleteBlobAsync](#undeleteblobasync), [GetDeletedBlobsAsync](#getdeletedblobsasync)

**Immutability:** [SetBlobLegalHoldAsync](#setbloblegalholdasync), [SetBlobImmutabilityPolicyAsync](#setblobimmutabilitypolicyasync), [DeleteBlobImmutabilityPolicyAsync](#deleteblobimmutabilitypolicyasync)

**Copying from an address:** [StartCopyBlobFromUriAsync](#startcopyblobfromuriasync), [AbortBlobCopyAsync](#abortblobcopyasync), [CopyBlobFromUriAsync](#copyblobfromuriasync)

**Blocks, append and page blobs:** [StageBlockAsync](#stageblockasync), [CommitBlockListAsync](#commitblocklistasync), [GetBlockListAsync](#getblocklistasync), [OpenWriteBlobAsync](#openwriteblobasync), [CreateAppendBlobAsync](#createappendblobasync), [AppendBlockAsync](#appendblockasync), [SealAppendBlobAsync](#sealappendblobasync), [CreatePageBlobAsync](#createpageblobasync), [UploadPagesAsync](#uploadpagesasync), [ClearPagesAsync](#clearpagesasync), [GetPageRangesAsync](#getpagerangesasync), [ResizePageBlobAsync](#resizepageblobasync)

**Leases:** [AcquireBlobLeaseAsync](#acquireblobleaseasync), [RenewBlobLeaseAsync](#renewblobleaseasync), [ChangeBlobLeaseAsync](#changeblobleaseasync), [ReleaseBlobLeaseAsync](#releaseblobleaseasync), [BreakBlobLeaseAsync](#breakblobleaseasync), [AcquireContainerLeaseAsync](#acquirecontainerleaseasync), [RenewContainerLeaseAsync](#renewcontainerleaseasync), [ChangeContainerLeaseAsync](#changecontainerleaseasync), [ReleaseContainerLeaseAsync](#releasecontainerleaseasync), [BreakContainerLeaseAsync](#breakcontainerleaseasync)

**Containers and the account:** [GetContainerAccessPolicyAsync](#getcontaineraccesspolicyasync), [SetContainerAccessPolicyAsync](#setcontaineraccesspolicyasync), [GetDeletedContainersAsync](#getdeletedcontainersasync), [UndeleteContainerAsync](#undeletecontainerasync), [GetServicePropertiesAsync](#getservicepropertiesasync), [SetServicePropertiesAsync](#setservicepropertiesasync), [GetAccountDetailsAsync](#getaccountdetailsasync)

**Sign-in links and queries:** [GenerateBlobUserDelegationSasUriAsync](#generateblobuserdelegationsasuriasync), [GenerateContainerUserDelegationSasUriAsync](#generatecontaineruserdelegationsasuriasync), [QueryBlobAsync](#queryblobasync)

Container names are 3 to 63 lowercase letters, numbers and single hyphens. A blob name cannot start or end
with a slash, or have `.` or `..` as a path segment. Other names throw `ArgumentException`.


## Permissions and costs

With an identity, give the application **Storage Blob Data Contributor** on the account or the container. Reading only needs **Storage Blob Data Reader**. Tags need **Storage Blob Data Owner**, or the `tags/read` and `tags/write` data actions. Container settings, access policies, leases on containers and service properties need a management role such as **Storage Account Contributor**, or the account key. User delegation links need the `generateUserDelegationKey` action, which **Storage Blob Delegator** grants.

Blob Storage bills for the data stored, each operation and data read out of the region. Versions, snapshots and soft-deleted blobs are billed as stored data until they are deleted. See [Blob Storage pricing](https://azure.microsoft.com/pricing/details/storage/blobs/).

## CreateContainerIfNotExistsAsync

Creates a private container. Returns `false` if it already exists.

```csharp
bool created = await blobs.CreateContainerIfNotExistsAsync("documents");
```

## DeleteContainerAsync

Deletes a container and every blob in it.

```csharp
bool deleted = await blobs.DeleteContainerAsync("old-documents");
```

## ContainerExistsAsync

Checks whether a container exists.

```csharp
bool exists = await blobs.ContainerExistsAsync("documents");
```

## GetContainersAsync

Lists container names, page by page.

```csharp
await foreach (string name in blobs.GetContainersAsync())
    Console.WriteLine(name);
```

## GetContainerDetailsAsync

Reads the properties and metadata of a container.

```csharp
BlobContainerDetails details = await blobs.GetContainerDetailsAsync("documents");
```

## SetContainerMetadataAsync

Replaces all the metadata of a container.

```csharp
await blobs.SetContainerMetadataAsync("documents", new Dictionary<string, string> { ["owner"] = "finance" });
```

## UploadBlobAsync

Uploads a stream or a byte array. Pass `overwrite: false` to keep an existing blob.

```csharp
byte[] content = Encoding.UTF8.GetBytes("Hello");
await blobs.UploadBlobAsync("documents", "hello.txt", content, "text/plain");

using Stream stream = File.OpenRead("report.pdf");
await blobs.UploadBlobAsync("documents", "2026/report.pdf", stream, "application/pdf", overwrite: false);
```

## UploadBlobFromFileAsync

Uploads a local file without loading it all into memory.

```csharp
await blobs.UploadBlobFromFileAsync("documents", "2026/report.pdf", "report.pdf", "application/pdf");
```

## UploadBlobsFromFilesAsync

Uploads several files, one at a time. It stops at the first failure.

```csharp
var files = new Dictionary<string, string> { ["a.txt"] = "local/a.txt", ["b.txt"] = "local/b.txt" };
IReadOnlyList<string> uploaded = await blobs.UploadBlobsFromFilesAsync("documents", files);
```

## OpenReadBlobAsync

Opens a blob as a stream. Returns `null` if it does not exist.

```csharp
await using Stream? content = await blobs.OpenReadBlobAsync("documents", "2026/report.pdf");
```

## DownloadBlobAsBytesAsync

Downloads a small blob into memory. Returns `null` if it does not exist.

```csharp
byte[]? bytes = await blobs.DownloadBlobAsBytesAsync("documents", "hello.txt");
```

## DownloadBlobToFileAsync

Downloads to a local file. A failed download leaves no half-written file.

```csharp
await blobs.DownloadBlobToFileAsync("documents", "2026/report.pdf", "report.pdf");
```

## GetBlobUri

Gives the address of a blob. It does not call Azure or grant access.

```csharp
Uri address = blobs.GetBlobUri("documents", "2026/report.pdf");
```

## BlobExistsAsync

Checks whether a blob exists.

```csharp
bool exists = await blobs.BlobExistsAsync("documents", "2026/report.pdf");
```

## GetBlobDetailsAsync

Reads size, content type, dates and metadata. Throws if the blob does not exist.

```csharp
BlobDetails details = await blobs.GetBlobDetailsAsync("documents", "2026/report.pdf");
```

## GetBlobsAsync

Lists blobs, optionally only those whose names start with a prefix.

```csharp
await foreach (BlobDetails blob in blobs.GetBlobsAsync("documents", prefix: "2026/"))
    Console.WriteLine($"{blob.Name}: {blob.Size} bytes");
```

## GetBlobMetadataAsync

Reads the metadata of a blob. Keys ignore case.

```csharp
IDictionary<string, string> metadata = await blobs.GetBlobMetadataAsync("documents", "2026/report.pdf");
```

## SetBlobMetadataAsync

Replaces all the metadata of a blob.

```csharp
await blobs.SetBlobMetadataAsync("documents", "2026/report.pdf", new Dictionary<string, string> { ["status"] = "final" });
```

## SetBlobContentTypeAsync

Changes the content type and keeps the other headers.

```csharp
await blobs.SetBlobContentTypeAsync("documents", "2026/report.pdf", "application/pdf");
```

## SetBlobAccessTierAsync

Moves a blob to a hot, cool, cold or archive tier.

```csharp
await blobs.SetBlobAccessTierAsync("documents", "2026/report.pdf", BlobAccessTier.Cool);
```

## CopyBlobAsync

Copies a blob and waits until the copy has finished.

```csharp
await blobs.CopyBlobAsync("documents", "2026/report.pdf", "archive", "2026/report.pdf");
```

## MoveBlobAsync

Copies, then deletes the source only after the copy succeeds. A blob with snapshots is not moved.

```csharp
await blobs.MoveBlobAsync("documents", "draft.pdf", "archive", "draft.pdf");
```

## RenameBlobAsync

Moves a blob to a new name in the same container.

```csharp
await blobs.RenameBlobAsync("documents", "draft.pdf", "final.pdf");
```

## DeleteBlobAsync

Deletes a blob. Returns `false` if it did not exist. Pass `includeSnapshots: true` if it has snapshots.

```csharp
bool deleted = await blobs.DeleteBlobAsync("documents", "hello.txt");
```

## DeleteBlobsAsync

Deletes several blobs and returns the names that were deleted.

```csharp
IReadOnlyList<string> deleted = await blobs.DeleteBlobsAsync("documents", new[] { "a.txt", "b.txt" });
```

## CreateBlobSnapshotAsync

Takes a read-only snapshot and returns its identifier.

```csharp
string snapshot = await blobs.CreateBlobSnapshotAsync("documents", "2026/report.pdf");
```

## GetBlobSnapshotsAsync

Lists the snapshot identifiers of a blob.

```csharp
await foreach (string snapshot in blobs.GetBlobSnapshotsAsync("documents", "2026/report.pdf"))
    Console.WriteLine(snapshot);
```

## GenerateBlobSasUri

Creates a link to one blob. Treat it like a password. It needs the account key.

```csharp
Uri link = blobs.GenerateBlobSasUri("documents", "2026/report.pdf", TimeSpan.FromMinutes(15));
```

## GenerateContainerSasUri

Creates a link to a container.

```csharp
Uri link = blobs.GenerateContainerSasUri("documents", TimeSpan.FromHours(1),
    BlobAccessPermissions.Read | BlobAccessPermissions.List);
```

## GetBlobTagsAsync

Reads the index tags of a blob. Tags, unlike metadata, can be searched across the account.

```csharp
IDictionary<string, string> tags = await blobs.GetBlobTagsAsync("documents", "2026/report.pdf");
```

## SetBlobTagsAsync

Replaces every tag of a blob: up to 10, each key up to 128 characters and each value up to 256.

```csharp
await blobs.SetBlobTagsAsync("documents", "2026/report.pdf",
    new Dictionary<string, string> { ["project"] = "apollo", ["status"] = "final" });
```

## FindBlobsByTagsAsync

Finds blobs by tag across the account, or in one container. New tags can take a few seconds to be found.

```csharp
await foreach (BlobTagMatch match in blobs.FindBlobsByTagsAsync("\"project\" = 'apollo' AND \"status\" = 'final'"))
    Console.WriteLine($"{match.ContainerName}/{match.Name}");
```

## SetBlobHttpHeadersAsync

Replaces the HTTP headers a blob is served with. Headers you leave out are cleared.

```csharp
await blobs.SetBlobHttpHeadersAsync("documents", "2026/report.pdf", new BlobHttpHeaders {
    ContentType = "application/pdf",
    CacheControl = "public, max-age=3600",
    ContentDisposition = "attachment; filename=report.pdf"
});
```

## GetBlobVersionsAsync

Lists every version of a blob, oldest first. Versioning must be on for the account.

```csharp
await foreach (BlobDetails version in blobs.GetBlobVersionsAsync("documents", "2026/report.pdf"))
    Console.WriteLine($"{version.VersionId} {version.LastModified} latest: {version.IsLatestVersion}");
```

## OpenReadBlobVersionAsync

Opens one earlier version for reading. Returns `null` if it does not exist.

```csharp
await using Stream? old = await blobs.OpenReadBlobVersionAsync("documents", "2026/report.pdf", versionId);
```

## DeleteBlobVersionAsync

Deletes one earlier version. Returns `false` if it was not there.

```csharp
bool deleted = await blobs.DeleteBlobVersionAsync("documents", "2026/report.pdf", versionId);
```

## PromoteBlobVersionAsync

Makes an earlier version the current blob again, by copying it over the current one.

```csharp
await blobs.PromoteBlobVersionAsync("documents", "2026/report.pdf", versionId);
```

## OpenReadBlobSnapshotAsync

Opens a snapshot for reading. Returns `null` if it does not exist.

```csharp
await using Stream? snapshotContent = await blobs.OpenReadBlobSnapshotAsync("documents", "2026/report.pdf", snapshot);
```

## DeleteBlobSnapshotAsync

Deletes one snapshot. Returns `false` if it was not there.

```csharp
bool deleted = await blobs.DeleteBlobSnapshotAsync("documents", "2026/report.pdf", snapshot);
```

## UndeleteBlobAsync

Restores a soft-deleted blob and its snapshots. Soft delete must be on for the account.

```csharp
await blobs.UndeleteBlobAsync("documents", "2026/report.pdf");
```

## GetDeletedBlobsAsync

Lists soft-deleted blobs that can still be restored.

```csharp
await foreach (BlobDetails deleted in blobs.GetDeletedBlobsAsync("documents", prefix: "2026/"))
    Console.WriteLine(deleted.Name);
```

## SetBlobLegalHoldAsync

Sets or clears a legal hold. While it is set, the blob cannot be changed or deleted. The container or account needs version-level immutability support.

```csharp
await blobs.SetBlobLegalHoldAsync("evidence", "case-42/photo.jpg", hasLegalHold: true);
```

## SetBlobImmutabilityPolicyAsync

Keeps a blob unchangeable until a date. A locked policy can only be extended, never removed.

```csharp
await blobs.SetBlobImmutabilityPolicyAsync("evidence", "case-42/photo.jpg",
    DateTimeOffset.UtcNow.AddYears(7), BlobImmutabilityPolicyMode.Unlocked);
```

## DeleteBlobImmutabilityPolicyAsync

Removes an unlocked immutability policy.

```csharp
await blobs.DeleteBlobImmutabilityPolicyAsync("evidence", "case-42/photo.jpg");
```

## StartCopyBlobFromUriAsync

Starts a copy from any readable address and returns its copy id. The service copies in the background; follow it with `GetBlobDetailsAsync` and its `CopyStatus`.

```csharp
string copyId = await blobs.StartCopyBlobFromUriAsync(new Uri("https://example.com/files/data.csv"), "imports", "data.csv");
```

## AbortBlobCopyAsync

Stops a copy that is still running and leaves an empty blob.

```csharp
await blobs.AbortBlobCopyAsync("imports", "data.csv", copyId);
```

## CopyBlobFromUriAsync

Copies up to 256 MiB from an address and returns when it is done.

```csharp
await blobs.CopyBlobFromUriAsync(sourceSasUri, "imports", "data.csv");
```

## StageBlockAsync

Uploads one block of a blob without making it visible. Blocks can be sent in parallel. Each is up to 4,000 MiB.

```csharp
await blobs.StageBlockAsync("videos", "talk.mp4", "block-00001", firstPart);
await blobs.StageBlockAsync("videos", "talk.mp4", "block-00002", secondPart);
```

## CommitBlockListAsync

Makes the blob out of staged blocks, in the order given. Blocks left out are discarded.

```csharp
BlobUploadResult result = await blobs.CommitBlockListAsync("videos", "talk.mp4",
    new[] { "block-00001", "block-00002" }, contentType: "video/mp4");
```

## GetBlockListAsync

Lists the committed and uncommitted blocks of a blob.

```csharp
BlobBlockList list = await blobs.GetBlockListAsync("videos", "talk.mp4");
Console.WriteLine($"{list.CommittedBlocks.Count} committed, {list.UncommittedBlocks.Count} waiting");
```

## OpenWriteBlobAsync

Opens a stream that uploads as you write. The blob is saved when the stream is disposed.

```csharp
await using (Stream output = await blobs.OpenWriteBlobAsync("exports", "orders.csv", "text/csv"))
    await WriteOrdersAsCsvAsync(output);
```

## CreateAppendBlobAsync

Creates an empty append blob, for logs. Returns `false` if one exists and `overwrite` is not set.

```csharp
bool created = await blobs.CreateAppendBlobAsync("logs", "2026-01-01.log", "text/plain");
```

## AppendBlockAsync

Adds up to 100 MiB to the end of an append blob. A blob takes up to 50,000 blocks.

```csharp
BlobAppendResult appended = await blobs.AppendBlockAsync("logs", "2026-01-01.log",
    new MemoryStream(Encoding.UTF8.GetBytes("started\n")));
```

## SealAppendBlobAsync

Makes an append blob read-only.

```csharp
await blobs.SealAppendBlobAsync("logs", "2026-01-01.log");
```

## CreatePageBlobAsync

Creates an empty page blob of a size that is a multiple of 512 bytes, such as a disk image.

```csharp
bool created = await blobs.CreatePageBlobAsync("disks", "data.vhd", size: 1024L * 1024 * 1024);
```

## UploadPagesAsync

Writes pages at an offset. The offset and the length are multiples of 512, up to 4 MiB a call.

```csharp
await blobs.UploadPagesAsync("disks", "data.vhd", offset: 0, pages);
```

## ClearPagesAsync

Clears a range of pages, which then read as zeros and are not billed.

```csharp
await blobs.ClearPagesAsync("disks", "data.vhd", offset: 0, length: 4096);
```

## GetPageRangesAsync

Lists the ranges that hold data, or the ranges changed since a snapshot.

```csharp
foreach (BlobPageRange range in await blobs.GetPageRangesAsync("disks", "data.vhd", previousSnapshot: snapshot))
    Console.WriteLine($"{range.Offset} +{range.Length} cleared: {range.IsCleared}");
```

## ResizePageBlobAsync

Changes the size of a page blob. Shrinking it discards the pages past the new end.

```csharp
await blobs.ResizePageBlobAsync("disks", "data.vhd", size: 2L * 1024 * 1024 * 1024);
```

## AcquireBlobLeaseAsync

Takes a lease, so only its holder can write or delete the blob. A lease lasts 15 to 60 seconds, or until released when no duration is given. Pass the lease id to the write methods.

```csharp
string leaseId = await blobs.AcquireBlobLeaseAsync("documents", "2026/report.pdf", TimeSpan.FromSeconds(30));
await blobs.SetBlobMetadataAsync("documents", "2026/report.pdf", metadata, leaseId);
```

## RenewBlobLeaseAsync

Restarts the duration of a lease.

```csharp
await blobs.RenewBlobLeaseAsync("documents", "2026/report.pdf", leaseId);
```

## ChangeBlobLeaseAsync

Gives a lease a new id, such as when handing it to another process.

```csharp
await blobs.ChangeBlobLeaseAsync("documents", "2026/report.pdf", leaseId, Guid.NewGuid().ToString());
```

## ReleaseBlobLeaseAsync

Ends a lease at once.

```csharp
await blobs.ReleaseBlobLeaseAsync("documents", "2026/report.pdf", leaseId);
```

## BreakBlobLeaseAsync

Ends a lease without its id, after an optional wait of up to 60 seconds. Returns how long until it ends.

```csharp
TimeSpan remaining = await blobs.BreakBlobLeaseAsync("documents", "2026/report.pdf", TimeSpan.Zero);
```

## AcquireContainerLeaseAsync

Takes a lease on a container, so it cannot be deleted by anyone without the lease id.

```csharp
string containerLease = await blobs.AcquireContainerLeaseAsync("documents", TimeSpan.FromSeconds(60));
```

## RenewContainerLeaseAsync

Restarts the duration of a container lease.

```csharp
await blobs.RenewContainerLeaseAsync("documents", containerLease);
```

## ChangeContainerLeaseAsync

Gives a container lease a new id.

```csharp
await blobs.ChangeContainerLeaseAsync("documents", containerLease, Guid.NewGuid().ToString());
```

## ReleaseContainerLeaseAsync

Ends a container lease at once.

```csharp
await blobs.ReleaseContainerLeaseAsync("documents", containerLease);
```

## BreakContainerLeaseAsync

Ends a container lease without its id.

```csharp
TimeSpan remaining = await blobs.BreakContainerLeaseAsync("documents");
```

## GetContainerAccessPolicyAsync

Reads the stored access policies and the public access level of a container.

```csharp
BlobContainerAccessPolicy policy = await blobs.GetContainerAccessPolicyAsync("documents");
foreach (BlobSignedIdentifier identifier in policy.SignedIdentifiers)
    Console.WriteLine($"{identifier.Id} {identifier.AccessPolicy.Permissions}");
```

## SetContainerAccessPolicyAsync

Replaces the stored access policies, up to 5. A link signed against a policy can be cancelled by removing the policy.

```csharp
await blobs.SetContainerAccessPolicyAsync("documents", new[] {
    new BlobSignedIdentifier {
        Id = "read-only",
        AccessPolicy = new BlobAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "r" }
    }
});
```

## GetDeletedContainersAsync

Lists soft-deleted containers that can still be restored. Container soft delete must be on.

```csharp
await foreach (BlobDeletedContainer deleted in blobs.GetDeletedContainersAsync())
    Console.WriteLine($"{deleted.Name} {deleted.VersionId} {deleted.RemainingRetentionDays} days left");
```

## UndeleteContainerAsync

Restores a soft-deleted container with its blobs.

```csharp
await blobs.UndeleteContainerAsync(deleted.Name, deleted.VersionId);
```

## GetServicePropertiesAsync

Reads the Blob service settings: logging, metrics, CORS, soft delete and static websites.

```csharp
BlobServiceProperties settings = await blobs.GetServicePropertiesAsync();
```

## SetServicePropertiesAsync

Replaces the Blob service settings. Read them first and change what you need, because settings left empty are cleared.

```csharp
settings.DeleteRetentionPolicy = new BlobRetentionPolicy { Enabled = true, Days = 14 };
await blobs.SetServicePropertiesAsync(settings);
```

## GetAccountDetailsAsync

Reads the SKU and kind of the account, and whether it has a hierarchical namespace.

```csharp
BlobAccountDetails account = await blobs.GetAccountDetailsAsync();
```

## GenerateBlobUserDelegationSasUriAsync

Creates a link to one blob, signed with the identity of the application instead of the account key. A link lasts up to 7 days.

```csharp
Uri link = await blobs.GenerateBlobUserDelegationSasUriAsync("documents", "2026/report.pdf", TimeSpan.FromMinutes(15));
```

## GenerateContainerUserDelegationSasUriAsync

Creates a container link signed with the identity of the application.

```csharp
Uri link = await blobs.GenerateContainerUserDelegationSasUriAsync("documents", TimeSpan.FromHours(1),
    BlobAccessPermissions.Read | BlobAccessPermissions.List);
```

## QueryBlobAsync

Runs a SQL query on a CSV or JSON blob in the service and streams back only the result.

```csharp
await using Stream rows = await blobs.QueryBlobAsync("exports", "orders.csv",
    "SELECT * FROM BlobStorage WHERE _3 > 100",
    new BlobQueryOptions { InputTextConfiguration = new BlobQueryCsvTextOptions { HasHeaders = true } });
```

## Not covered

| Feature | Why |
| --- | --- |
| Account, container and encryption scope management through Azure Resource Manager | A deployment task. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Object replication and lifecycle management policies | Account settings in Azure Resource Manager, not the Blob service. |
| Customer-provided encryption keys on each request | Set them on a `BlobClient` you configure, and pass it with `FromClient`. |
| Batch set-tier requests | `SetBlobAccessTierAsync` per blob covers the same result. |
