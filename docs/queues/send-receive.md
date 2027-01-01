# Send and receive messages

This article shows how to send messages, receive and peek at them, change a received message and delete it when its work is done.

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

## Send a message

`SendMessageAsync` sends text or bytes. It can be delayed and given a time to live.

```csharp
await queues.SendMessageAsync("orders", "order-42");
await queues.SendMessageAsync("orders", "order-43", visibilityTimeout: TimeSpan.FromMinutes(5), timeToLive: TimeSpan.FromDays(1));

byte[] content = [1, 2, 3];
await queues.SendMessageAsync("orders", content); // read back with message.GetBytes()
```

## Send several messages

`SendMessagesAsync` sends several messages. Nothing is sent if one is `null`. It stops at the first failure.

```csharp
await queues.SendMessagesAsync("orders", new[] { "order-44", "order-45" });
```

## Receive messages

`ReceiveMessagesAsync` takes messages and hides them while you work. Delete each one when done.

```csharp
foreach (var message in await queues.ReceiveMessagesAsync("orders", maxMessages: 10))
{
    Console.WriteLine(message.MessageText);
    await queues.DeleteMessageAsync("orders", message.MessageId, message.PopReceipt!);
}
```

## Peek at messages

`PeekMessagesAsync` reads messages without hiding them.

```csharp
IReadOnlyList<QueueMessageDetails> next = await queues.PeekMessagesAsync("orders", maxMessages: 5);
```

## Update a message

`UpdateMessageAsync` changes a received message and keeps it hidden longer. It returns a `QueueMessageReceipt`; use its pop receipt afterwards.

```csharp
foreach (var message in await queues.ReceiveMessagesAsync("orders"))
{
    var receipt = await queues.UpdateMessageAsync("orders", message.MessageId, message.PopReceipt!, "step 2 of 3", TimeSpan.FromMinutes(2));
    await queues.DeleteMessageAsync("orders", message.MessageId, receipt.PopReceipt);
}
```

## Delete a message

`DeleteMessageAsync` removes a received message.

```csharp
foreach (var message in await queues.ReceiveMessagesAsync("orders"))
    await queues.DeleteMessageAsync("orders", message.MessageId, message.PopReceipt!);
```

## Clear a queue

`ClearMessagesAsync` deletes every message. This cannot be undone.

```csharp
await queues.ClearMessagesAsync("orders");
```

## Next steps

- [Azure Queue Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IQueueStorageClient` in the API reference](xref:Vifaa.Queues.IQueueStorageClient)
