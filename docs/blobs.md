# Vifaa Blobs guide

One section per method of `IBlobStorageClient`. In the examples, `blobs` is that interface.

## Setup

```csharp
using System.Text;         // Encoding, in the text examples
using Vifaa;
using Vifaa.Blobs;        // IBlobStorageClient
using Vifaa.Blobs.Models; // BlobDetails, BlobAccessTier and the other data types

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

Container names are 3 to 63 lowercase letters, numbers and single hyphens. A blob name cannot start or end
with a slash, or have `.` or `..` as a path segment. Other names throw `ArgumentException`.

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
