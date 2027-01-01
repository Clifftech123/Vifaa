# Azure Files permissions, costs and limits

What Azure Files needs from Azure, what it costs, and what `Vifaa.Files` leaves to other tools.

## Permissions and costs

The client signs in with the account key or a SAS token from the storage settings. An identity is not used by default, because over the REST API it [ignores the permissions on files and folders](https://learn.microsoft.com/azure/storage/files/authorize-oauth-rest). To use one anyway, register a `ShareServiceClient` with `ShareTokenIntent.Backup` and give the identity **Storage File Data Privileged Contributor** or **Reader**; share settings, snapshots and service properties then also need a management role such as **Storage Account Contributor**.

Azure Files bills for the provisioned or used capacity, the operations, and snapshots as stored data. See [Azure Files pricing](https://azure.microsoft.com/pricing/details/storage/files/).

## Names

Share names are 3 to 63 lowercase letters, numbers and single hyphens. Paths are relative to the share. They cannot start or end with a slash, and no part can end with a dot. Other names and paths throw `ArgumentException` before any request is sent.

## Not covered

| Feature | Why |
| --- | --- |
| Creating storage accounts, NFS settings and private endpoints | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Setting Windows attributes, times and permission keys on each file | Set them on a `ShareFileClient` you configure, and pass it with `FromClient`. |
| Azure File Sync | A separate service with its own management API. |
