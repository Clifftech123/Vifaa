# Vifaa Queues guide

One section per method of `IQueueStorageClient`. In the examples, `queues` is that interface.

## Setup

```csharp
using Vifaa;
using Vifaa.Queues;        // IQueueStorageClient
using Vifaa.Queues.Models; // QueueMessageDetails
using Azure.Storage.Queues.Models; // QueueSignedIdentifier, QueueServiceProperties

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddQueueStorage();
```

Failed requests to Azure throw `AzureStorageException`, which carries the HTTP status and the Azure error code. Sign-in failures from `Azure.Identity` keep their own type.

Queue names are 3 to 63 lowercase letters, numbers and single hyphens. Other names throw `ArgumentException`.

[CreateQueueIfNotExistsAsync](#createqueueifnotexistsasync), [GetQueuesAsync](#getqueuesasync), [QueueExistsAsync](#queueexistsasync), [GetApproximateMessageCountAsync](#getapproximatemessagecountasync), [DeleteQueueAsync](#deletequeueasync), [SendMessageAsync](#sendmessageasync), [SendMessagesAsync](#sendmessagesasync), [ReceiveMessagesAsync](#receivemessagesasync), [PeekMessagesAsync](#peekmessagesasync), [UpdateMessageAsync](#updatemessageasync), [DeleteMessageAsync](#deletemessageasync), [ClearMessagesAsync](#clearmessagesasync)

**Queue settings and the account:** [GetQueueMetadataAsync](#getqueuemetadataasync), [SetQueueMetadataAsync](#setqueuemetadataasync), [GetQueueAccessPolicyAsync](#getqueueaccesspolicyasync), [SetQueueAccessPolicyAsync](#setqueueaccesspolicyasync), [GetServicePropertiesAsync](#getservicepropertiesasync), [SetServicePropertiesAsync](#setservicepropertiesasync), [GetServiceStatisticsAsync](#getservicestatisticsasync), [GenerateQueueUserDelegationSasUriAsync](#generatequeueuserdelegationsasuriasync)


## Permissions and costs

With an identity, give the application **Storage Queue Data Message Sender** to send, **Storage Queue Data Message Processor** to receive and delete, or **Storage Queue Data Contributor** for both and for creating queues. Access policies and service properties need a management role such as **Storage Account Contributor**, or the account key. User delegation links need **Storage Queue Delegator**.

Queue Storage bills for the data stored and for each operation: every send, receive, update and delete is one. See [Queue Storage pricing](https://azure.microsoft.com/pricing/details/storage/queues/).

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

## GetQueueMetadataAsync

Reads the metadata of a queue.

```csharp
IDictionary<string, string> metadata = await queues.GetQueueMetadataAsync("orders");
```

## SetQueueMetadataAsync

Replaces the metadata of a queue.

```csharp
await queues.SetQueueMetadataAsync("orders", new Dictionary<string, string> { ["owner"] = "shop" });
```

## GetQueueAccessPolicyAsync

Reads the stored access policies of a queue.

```csharp
foreach (QueueSignedIdentifier identifier in await queues.GetQueueAccessPolicyAsync("orders"))
    Console.WriteLine(identifier.Id);
```

## SetQueueAccessPolicyAsync

Replaces the stored access policies, up to 5. Removing a policy cancels every link signed against it.

```csharp
await queues.SetQueueAccessPolicyAsync("orders", new[] {
    new QueueSignedIdentifier {
        Id = "add-only",
        AccessPolicy = new QueueAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "a" }
    }
});
```

## GetServicePropertiesAsync

Reads the Queue service settings: logging, metrics and CORS.

```csharp
QueueServiceProperties settings = await queues.GetServicePropertiesAsync();
```

## SetServicePropertiesAsync

Replaces the Queue service settings. Read them first and change what you need.

```csharp
settings.Logging.Delete = true;
await queues.SetServicePropertiesAsync(settings);
```

## GetServiceStatisticsAsync

Reads the replication status of the secondary region. It needs read-access geo-redundant storage.

```csharp
QueueServiceStatistics statistics = await queues.GetServiceStatisticsAsync();
Console.WriteLine($"{statistics.GeoReplication.Status} {statistics.GeoReplication.LastSyncedOn}");
```

## GenerateQueueUserDelegationSasUriAsync

Creates a link to a queue, signed with the identity of the application instead of the account key. A link lasts up to 7 days.

```csharp
Uri link = await queues.GenerateQueueUserDelegationSasUriAsync("orders", TimeSpan.FromHours(1), QueueAccessPermissions.Add);
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating storage accounts and network rules | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.Storage`. |
| Message encoding other than Base64 and client-side encryption | Set them on a `QueueServiceClient` you configure, and pass it with `FromClient`. |
