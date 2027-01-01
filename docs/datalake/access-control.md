# Manage access control lists

Data Lake Storage controls access to each file and directory with POSIX-style permissions and access control lists (ACLs). This article shows how to read and set them, on one path or a whole tree.

## Prerequisites

- The `Vifaa.DataLake` package, with `IDataLakeStorageClient` registered as shown in the [Azure Data Lake Storage overview](index.md). In the examples, `lake` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.DataLake;        // IDataLakeStorageClient
using Vifaa.DataLake.Models; // DataLakePathItem, DataLakeFileDetails
using Azure.Storage.Files.DataLake.Models; // PathAccessControlItem, PathHttpHeaders and the other large Azure settings
using Azure.Storage.Sas;                      // AccountSasPermissions, for account links
```

## Get the access control

`GetAccessControlAsync` reads the owner, group, permissions and access control list of a path. Ask for user principal names instead of object ids with `userPrincipalName`.

```csharp
PathAccessControl access = await lake.GetAccessControlAsync("raw", "2026/01");
foreach (PathAccessControlItem entry in access.AccessControlList)
    Console.WriteLine(entry);
```

## Set the access control list

`SetAccessControlListAsync` replaces the access control list of one path.

```csharp
await lake.SetAccessControlListAsync("raw", "2026/01",
    PathAccessControlExtensions.ParseAccessControlList("user::rwx,group::r-x,other::---,user:<object-id>:r-x"));
```

## Set permissions

`SetPermissionsAsync` sets the POSIX permissions of one path, in symbolic or octal form.

```csharp
await lake.SetPermissionsAsync("raw", "2026/01/orders.csv", "rw-r-----");
```

## Set the owner and group

`SetOwnerAsync` changes the owner or the owning group of a path. It needs the super-user, such as the Storage Blob Data Owner role.

```csharp
await lake.SetOwnerAsync("raw", "2026/01", owner: "<object-id>", group: "<group-object-id>");
```

## Set an access control list on a tree

`SetAccessControlRecursiveAsync` replaces the access control list of a directory and everything under it. A large tree is changed in batches; when `continueOnFailure` is set, failures are counted and the token lets you resume.

```csharp
var acl = PathAccessControlExtensions.ParseAccessControlList("user::rwx,group::r-x,other::---");
DataLakeAccessControlChangeResult result = await lake.SetAccessControlRecursiveAsync("raw", "2026", acl, continueOnFailure: true);
Console.WriteLine($"{result.DirectoriesChanged} directories, {result.FilesChanged} files, {result.FailureCount} failed");
```

## Update entries on a tree

`UpdateAccessControlRecursiveAsync` adds or changes entries under a directory, keeping the others.

```csharp
await lake.UpdateAccessControlRecursiveAsync("raw", "2026",
    PathAccessControlExtensions.ParseAccessControlList("user:<object-id>:r-x,default:user:<object-id>:r-x"));
```

## Remove entries from a tree

`RemoveAccessControlRecursiveAsync` removes entries under a directory.

```csharp
await lake.RemoveAccessControlRecursiveAsync("raw", "2026",
    RemovePathAccessControlItem.ParseAccessControlList("user:<object-id>"));
```

## Next steps

- [Azure Data Lake Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IDataLakeStorageClient` in the API reference](xref:Vifaa.DataLake.IDataLakeStorageClient)
