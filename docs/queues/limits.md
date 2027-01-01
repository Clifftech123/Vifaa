# Queue Storage permissions, costs and limits

What Azure Queue Storage needs from Azure, what it costs, and what `Vifaa.Queues` leaves to other tools.

## Permissions and costs

With an identity, give the application **Storage Queue Data Message Sender** to send, **Storage Queue Data Message Processor** to receive and delete, or **Storage Queue Data Contributor** for both and for creating queues. Access policies and service properties need a management role such as **Storage Account Contributor**, or the account key. User delegation links need **Storage Queue Delegator**.

Queue Storage bills for the data stored and for each operation: every send, receive, update and delete is one. See [Queue Storage pricing](https://azure.microsoft.com/pricing/details/storage/queues/).

## Names

Queue names are 3 to 63 lowercase letters, numbers and single hyphens. Other names throw `ArgumentException` before any request is sent.

## Not covered

| Feature | Why |
| --- | --- |
| Creating storage accounts and network rules | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Message encoding other than Base64 and client-side encryption | Set them on a `QueueServiceClient` you configure, and pass it with `FromClient`. |
