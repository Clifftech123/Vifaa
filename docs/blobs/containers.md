# Manage blob containers

A container groups blobs, like a folder at the top level of the account. This article shows how to create, list, inspect and delete containers, set their access policies and restore deleted ones.

## Prerequisites

- The `Vifaa.Blobs` package, with `IBlobStorageClient` registered as shown in the [Azure Blob Storage overview](index.md). In the examples, `blobs` is that client.
- These `using` directives:

```csharp
using System.Text;         // Encoding, in the text examples
using Vifaa;
using Vifaa.Blobs;        // IBlobStorageClient
using Vifaa.Blobs.Models; // BlobDetails, BlobAccessTier and the other data types
using Azure.Storage.Blobs.Models; // BlobHttpHeaders, BlobServiceProperties and the other large Azure settings
using Azure.Storage.Sas;          // AccountSasPermissions, for account links
```

## Create a container

`CreateContainerIfNotExistsAsync` creates a private container. Returns `false` if it already exists.

```csharp
bool created = await blobs.CreateContainerIfNotExistsAsync("documents");
```

## Check that a container exists

`ContainerExistsAsync` checks whether a container exists.

```csharp
bool exists = await blobs.ContainerExistsAsync("documents");
```

## List containers

`GetContainersAsync` lists container names, page by page.

```csharp
await foreach (string name in blobs.GetContainersAsync())
    Console.WriteLine(name);
```

## Get container properties

`GetContainerDetailsAsync` reads the properties and metadata of a container.

```csharp
BlobContainerDetails details = await blobs.GetContainerDetailsAsync("documents");
```

## Set container metadata

`SetContainerMetadataAsync` replaces all the metadata of a container.

```csharp
await blobs.SetContainerMetadataAsync("documents", new Dictionary<string, string> { ["owner"] = "finance" });
```

## Get the access policy

`GetContainerAccessPolicyAsync` reads the stored access policies and the public access level of a container.

```csharp
BlobContainerAccessPolicy policy = await blobs.GetContainerAccessPolicyAsync("documents");
foreach (BlobSignedIdentifier identifier in policy.SignedIdentifiers)
    Console.WriteLine($"{identifier.Id} {identifier.AccessPolicy.Permissions}");
```

## Set the access policy

`SetContainerAccessPolicyAsync` replaces the stored access policies, up to 5. A link signed against a policy can be cancelled by removing the policy.

```csharp
await blobs.SetContainerAccessPolicyAsync("documents", new[] {
    new BlobSignedIdentifier {
        Id = "read-only",
        AccessPolicy = new BlobAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "r" }
    }
});
```

## Delete a container

`DeleteContainerAsync` deletes a container and every blob in it.

```csharp
bool deleted = await blobs.DeleteContainerAsync("old-documents");
```

## List deleted containers

`GetDeletedContainersAsync` lists soft-deleted containers that can still be restored. Container soft delete must be on.

```csharp
await foreach (BlobDeletedContainer deleted in blobs.GetDeletedContainersAsync())
    Console.WriteLine($"{deleted.Name} {deleted.VersionId} {deleted.RemainingRetentionDays} days left");
```

## Restore a deleted container

`UndeleteContainerAsync` restores a soft-deleted container with its blobs.

```csharp
await blobs.UndeleteContainerAsync(deleted.Name, deleted.VersionId);
```

## Next steps

- [Azure Blob Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IBlobStorageClient` in the API reference](xref:Vifaa.Blobs.IBlobStorageClient)
