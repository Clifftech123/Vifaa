# Manage file shares

A file share holds directories and files, like a network drive. This article shows how to create, list, inspect and delete shares, set their quota, tier, metadata and access policies, and restore deleted ones.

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

## Create a share

`CreateShareIfNotExistsAsync` creates a file share. Returns `false` if it already exists.

```csharp
bool created = await files.CreateShareIfNotExistsAsync("documents");
```

## Check that a share exists

`ShareExistsAsync` checks whether a share exists.

```csharp
bool exists = await files.ShareExistsAsync("documents");
```

## List shares

`GetSharesAsync` lists share names.

```csharp
await foreach (string name in files.GetSharesAsync())
    Console.WriteLine(name);
```

## Get share properties

`GetShareDetailsAsync` reads the quota, tier, protocols and metadata of a share.

```csharp
FileShareDetails share = await files.GetShareDetailsAsync("documents");
Console.WriteLine($"{share.QuotaInGigabytes} GiB, {share.AccessTier}");
```

## Get share usage

`GetShareUsageAsync` reads how many bytes the share holds.

```csharp
long bytes = await files.GetShareUsageAsync("documents");
```

## Set the quota

`SetShareQuotaAsync` limits how much a share can hold.

```csharp
await files.SetShareQuotaAsync("documents", quotaInGigabytes: 100);
```

## Set the access tier

`SetShareAccessTierAsync` moves a standard share to another tier: transaction optimized, hot or cool.

```csharp
await files.SetShareAccessTierAsync("archive", ShareAccessTier.Cool);
```

## Set share metadata

`SetShareMetadataAsync` replaces the metadata of a share.

```csharp
await files.SetShareMetadataAsync("documents", new Dictionary<string, string> { ["owner"] = "finance" });
```

## Get the access policy

`GetShareAccessPolicyAsync` reads the stored access policies of a share.

```csharp
foreach (ShareSignedIdentifier identifier in await files.GetShareAccessPolicyAsync("documents"))
    Console.WriteLine(identifier.Id);
```

## Set the access policy

`SetShareAccessPolicyAsync` replaces the stored access policies, up to 5.

```csharp
await files.SetShareAccessPolicyAsync("documents", new[] {
    new ShareSignedIdentifier {
        Id = "read-only",
        AccessPolicy = new ShareAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "r" }
    }
});
```

## Delete a share

`DeleteShareAsync` deletes a share and everything in it. A share with snapshots is deleted only with `includeSnapshots`.

```csharp
bool deleted = await files.DeleteShareAsync("old-documents", includeSnapshots: true);
```

## List deleted shares

`GetDeletedSharesAsync` lists soft-deleted shares that can still be restored.

```csharp
await foreach (FileDeletedShare deleted in files.GetDeletedSharesAsync())
    Console.WriteLine($"{deleted.Name} {deleted.VersionId}");
```

## Restore a deleted share

`UndeleteShareAsync` restores a soft-deleted share with its files.

```csharp
await files.UndeleteShareAsync(deleted.Name, deleted.VersionId);
```

## Next steps

- [Azure Files overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IFileStorageClient` in the API reference](xref:Vifaa.Files.IFileStorageClient)
