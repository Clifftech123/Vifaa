# Vifaa Service Bus guide

One section per method of `IServiceBusMessagingClient`. In the examples, `messaging` is that interface.

## Permissions and costs

With managed identity, give the application the **Azure Service Bus Data Sender** role to send and **Azure Service Bus Data Receiver** to receive and settle. Grant them on the queue or topic rather than the whole namespace when you can.

Service Bus is billed for operations on the Basic and Standard tiers, and for messaging units on Premium. Topics and subscriptions need Standard or Premium. See [Service Bus pricing](https://azure.microsoft.com/pricing/details/service-bus/).

## Setup

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery

builder.Services.AddVifaa()
    .AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

Failed requests throw `AzureServiceException`. Its `ErrorCode` is the reason, such as `MessagingEntityNotFound` or `MessageLockLost`. Sessions are not supported. The queue, topic and subscription must already exist.

[SendMessageAsync](#sendmessageasync), [SendMessagesAsync](#sendmessagesasync), [ReceiveMessagesAsync](#receivemessagesasync), [ReceiveSubscriptionMessagesAsync](#receivesubscriptionmessagesasync), [CompleteMessageAsync](#completemessageasync), [AbandonMessageAsync](#abandonmessageasync), [DeadLetterMessageAsync](#deadlettermessageasync), [RenewMessageLockAsync](#renewmessagelockasync)

## SendMessageAsync

Sends one message to a queue or topic.

```csharp
await messaging.SendMessageAsync("orders", new ServiceBusOutgoingMessage("order-42") { Subject = "created" });
```

## SendMessagesAsync

Sends several in one request, all or nothing.

```csharp
await messaging.SendMessagesAsync("orders", new[] { new ServiceBusOutgoingMessage("order-43"), new ServiceBusOutgoingMessage("order-44") });
```

## ReceiveMessagesAsync

Receives from a queue. Each message is locked until you settle it.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders", maxMessages: 10, maxWaitTime: TimeSpan.FromSeconds(5)))
{
    Console.WriteLine(delivery.Body.ToString());
    await messaging.CompleteMessageAsync(delivery);
}
```

## ReceiveSubscriptionMessagesAsync

Receives from a subscription of a topic.

```csharp
foreach (var delivery in await messaging.ReceiveSubscriptionMessagesAsync("order-events", "billing"))
    await messaging.CompleteMessageAsync(delivery);
```

## CompleteMessageAsync

Removes a handled message.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.CompleteMessageAsync(delivery);
```

## AbandonMessageAsync

Releases a message so it is delivered again.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.AbandonMessageAsync(delivery);
```

## DeadLetterMessageAsync

Sets aside a message that cannot be handled.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.DeadLetterMessageAsync(delivery, "invalid", "The order has no customer.");
```

## RenewMessageLockAsync

Keeps the lock during long work.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
{
    await messaging.RenewMessageLockAsync(delivery);
    await messaging.CompleteMessageAsync(delivery);
}
```
