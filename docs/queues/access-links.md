# Create access links (SAS)

A shared access signature (SAS) link gives time-limited access to a queue or the account without sharing a key. This article shows how to create links signed with the account key or with the application's identity.

## Prerequisites

- The `Vifaa.Queues` package, with `IQueueStorageClient` registered as shown in the [Azure Queue Storage overview](index.md). In the examples, `queues` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.Queues;        // IQueueStorageClient
using Vifaa.Queues.Models; // QueueMessageDetails
using Azure.Storage.Queues.Models; // QueueSignedIdentifier, QueueServiceProperties
using Azure.Storage.Sas;          // AccountSasPermissions, for account links
```

## Create a queue link

`GenerateQueueSasUri` creates a link to one queue that works for the given time, signed with the account key. It reads (peeks) by default; `QueueAccessPermissions.Add` lets the holder send messages.

```csharp
Uri link = queues.GenerateQueueSasUri("orders", TimeSpan.FromHours(1), QueueAccessPermissions.Add);
```

## Create an account link

`GenerateAccountSasUri` creates an address of the service with an account shared access signature, which reaches every queue in the account. Prefer a link for one item, which grants less. It needs a client that signs in with the account key.

```csharp
Uri link = queues.GenerateAccountSasUri(TimeSpan.FromHours(1),
    AccountSasPermissions.Read | AccountSasPermissions.List, AccountSasResourceTypes.Container | AccountSasResourceTypes.Object);
```

## Create a queue link with the application identity

`GenerateQueueUserDelegationSasUriAsync` creates a link to a queue, signed with the identity of the application instead of the account key. A link lasts up to 7 days.

```csharp
Uri link = await queues.GenerateQueueUserDelegationSasUriAsync("orders", TimeSpan.FromHours(1), QueueAccessPermissions.Add);
```

## Next steps

- [Azure Queue Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IQueueStorageClient` in the API reference](xref:Vifaa.Queues.IQueueStorageClient)
