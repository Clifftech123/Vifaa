# Data Lake Storage permissions, costs and limits

What Azure Data Lake Storage needs from Azure, what it costs, and what `Vifaa.DataLake` leaves to other tools.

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

## Network access

The service address can be the `dfs` or the `blob` one. The Azure SDK uses both and works out one from the other, so a firewall must allow both, and private endpoints are [needed for both](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-known-issues#private-endpoints-for-azure-data-lake-storage). It cannot do that for a custom domain.

## Before you start

The storage account must have the [hierarchical namespace](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-namespace) enabled. It gives the account real directories, which can be renamed or deleted in one step. Turn it on when you [create the account](https://learn.microsoft.com/azure/storage/blobs/create-data-lake-storage-account), or [upgrade an existing one](https://learn.microsoft.com/azure/storage/blobs/upgrade-to-data-lake-storage-gen2-how-to). It cannot be turned off again. For accounts without it, use [Vifaa.Blobs](../blobs/index.md).

## Good to know

- **Errors.** Failed requests throw `AzureStorageException`, which carries the HTTP status and the Azure error code. Something missing is `PathNotFound` or `FilesystemNotFound` when you list, write or rename, and `BlobNotFound` or `ContainerNotFound` when you read.
- **Names.** File system names are 3 to 63 lowercase letters, numbers and single hyphens. Paths are case-sensitive and use `/`. They cannot start or end with a slash, contain a backslash, or have an empty, `.` or `..` part. A new path in a rename cannot contain `?`. Other names and paths throw `ArgumentException`.
- **Files and directories.** Before a delete, rename or move, the client asks Azure what is at the path, which is one more read request. A rename or move throws `PathNotFound` when it finds a file instead of a directory, or the other way round. The look and the change are two requests, so do not let one writer replace a file by a directory of the same name, or the reverse, while another deletes or moves it.
- **One writer per file.** Do not upload to the same path from two places at once. Give each upload its own name, then rename.
- **Retries.** When a connection drops after Azure did the work, the retry can fail even though the first attempt worked: a rename reports `SourcePathNotFound`, and an upload `ConditionNotMet` or `PathAlreadyExists`. Check the path before you try again.
- **Events.** Azure raises `BlobCreated` twice for an upload. [Filter on the `FlushWithClose` operation](https://learn.microsoft.com/azure/event-grid/event-schema-blob-storage) to act only on complete files. An empty file never gets that one.

## Not covered

| Feature | Why |
| --- | --- |
| Creating accounts and turning on the hierarchical namespace | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Customer-provided encryption keys and encryption scopes on each request | Set them on a `DataLakeServiceClient` you configure, and pass it with `FromClient`. |
| Access control changes with progress callbacks | The recursive methods return the counts and a token to resume; use `DataLakePathClient` for per-batch callbacks. |
