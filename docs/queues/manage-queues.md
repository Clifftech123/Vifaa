# Manage queues

This article shows how to create, list, check and delete queues, and how to count their messages.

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

## Create a queue

`CreateQueueIfNotExistsAsync` creates a queue. Returns `false` if it already exists.

```csharp
bool created = await queues.CreateQueueIfNotExistsAsync("orders");
```

## Check that a queue exists

`QueueExistsAsync` checks whether a queue exists.

```csharp
bool exists = await queues.QueueExistsAsync("orders");
```

## List queues

`GetQueuesAsync` lists queue names, page by page.

```csharp
await foreach (string name in queues.GetQueuesAsync())
    Console.WriteLine(name);
```

## Count the messages

`GetApproximateMessageCountAsync` gives a rough count of the messages.

```csharp
int count = await queues.GetApproximateMessageCountAsync("orders");
```

## Delete a queue

`DeleteQueueAsync` deletes a queue and its messages.

```csharp
bool deleted = await queues.DeleteQueueAsync("old-orders");
```

## Next steps

- [Azure Queue Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IQueueStorageClient` in the API reference](xref:Vifaa.Queues.IQueueStorageClient)
