# Blob Storage permissions, costs and limits

What Azure Blob Storage needs from Azure, what it costs, and what `Vifaa.Blobs` leaves to other tools.

## Permissions and costs

With an identity, give the application **Storage Blob Data Contributor** on the account or the container. Reading only needs **Storage Blob Data Reader**. Tags need **Storage Blob Data Owner**, or the `tags/read` and `tags/write` data actions. Container settings, access policies, leases on containers and service properties need a management role such as **Storage Account Contributor**, or the account key. User delegation links need the `generateUserDelegationKey` action, which **Storage Blob Delegator** grants.

Blob Storage bills for the data stored, each operation and data read out of the region. Versions, snapshots and soft-deleted blobs are billed as stored data until they are deleted. See [Blob Storage pricing](https://azure.microsoft.com/pricing/details/storage/blobs/).

## Names

Container names are 3 to 63 lowercase letters, numbers and single hyphens. A blob name cannot start or end with a slash, or have `.` or `..` as a path segment. Other names throw `ArgumentException` before any request is sent.

## Not covered

| Feature | Why |
| --- | --- |
| Account, container and encryption scope management through Azure Resource Manager | A deployment task. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Object replication and lifecycle management policies | Account settings in Azure Resource Manager, not the Blob service. |
| Customer-provided encryption keys on each request | Set them on a `BlobClient` you configure, and pass it with `FromClient`. |
| Batch set-tier requests | `SetBlobAccessTierAsync` per blob covers the same result. |
