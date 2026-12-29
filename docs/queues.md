# Vifaa Queues guide

One section per method of `IQueueStorageClient`. In the examples, `queues` is that interface.

## Setup

```csharp
using Vifaa;
using Vifaa.Queues;        // IQueueStorageClient
using Vifaa.Queues.Models; // QueueMessageDetails

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddQueueStorage();
```

Failed requests to Azure throw `AzureStorageException`, which carries the HTTP status and the Azure error code. Sign-in failures from `Azure.Identity` keep their own type.

Queue names are 3 to 63 lowercase letters, numbers and single hyphens. Other names throw `ArgumentException`.

[CreateQueueIfNotExistsAsync](#createqueueifnotexistsasync), [GetQueuesAsync](#getqueuesasync), [QueueExistsAsync](#queueexistsasync), [GetApproximateMessageCountAsync](#getapproximatemessagecountasync), [DeleteQueueAsync](#deletequeueasync), [SendMessageAsync](#sendmessageasync), [SendMessagesAsync](#sendmessagesasync), [ReceiveMessagesAsync](#receivemessagesasync), [PeekMessagesAsync](#peekmessagesasync), [UpdateMessageAsync](#updatemessageasync), [DeleteMessageAsync](#deletemessageasync), [ClearMessagesAsync](#clearmessagesasync)

## CreateQueueIfNotExistsAsync

Creates a queue. Returns `false` if it already exists.

```csharp
bool created = await queues.CreateQueueIfNotExistsAsync("orders");
```

## GetQueuesAsync

Lists queue names, page by page.

```csharp
await foreach (string name in queues.GetQueuesAsync())
    Console.WriteLine(name);
```

## QueueExistsAsync

Checks whether a queue exists.

```csharp
bool exists = await queues.QueueExistsAsync("orders");
```

## GetApproximateMessageCountAsync

Gives a rough count of the messages.

```csharp
int count = await queues.GetApproximateMessageCountAsync("orders");
```

## DeleteQueueAsync

Deletes a queue and its messages.

```csharp
bool deleted = await queues.DeleteQueueAsync("old-orders");
```

## SendMessageAsync

Sends text or bytes. It can be delayed and given a time to live.

```csharp
await queues.SendMessageAsync("orders", "order-42");
await queues.SendMessageAsync("orders", "order-43", visibilityTimeout: TimeSpan.FromMinutes(5), timeToLive: TimeSpan.FromDays(1));

byte[] content = [1, 2, 3];
await queues.SendMessageAsync("orders", content); // read back with message.GetBytes()
```

## SendMessagesAsync

Sends several messages. Nothing is sent if one is `null`. It stops at the first failure.

```csharp
await queues.SendMessagesAsync("orders", new[] { "order-44", "order-45" });
```

## ReceiveMessagesAsync

Takes messages and hides them while you work. Delete each one when done.

```csharp
foreach (var message in await queues.ReceiveMessagesAsync("orders", maxMessages: 10))
{
    Console.WriteLine(message.MessageText);
    await queues.DeleteMessageAsync("orders", message.MessageId, message.PopReceipt!);
}
```

## PeekMessagesAsync

Reads messages without hiding them.

```csharp
IReadOnlyList<QueueMessageDetails> next = await queues.PeekMessagesAsync("orders", maxMessages: 5);
```

## UpdateMessageAsync

Changes a received message and keeps it hidden longer. It returns a `QueueMessageReceipt`; use its pop receipt afterwards.

```csharp
foreach (var message in await queues.ReceiveMessagesAsync("orders"))
{
    var receipt = await queues.UpdateMessageAsync("orders", message.MessageId, message.PopReceipt!, "step 2 of 3", TimeSpan.FromMinutes(2));
    await queues.DeleteMessageAsync("orders", message.MessageId, receipt.PopReceipt);
}
```

## DeleteMessageAsync

Removes a received message.

```csharp
foreach (var message in await queues.ReceiveMessagesAsync("orders"))
    await queues.DeleteMessageAsync("orders", message.MessageId, message.PopReceipt!);
```

## ClearMessagesAsync

Deletes every message. This cannot be undone.

```csharp
await queues.ClearMessagesAsync("orders");
```
