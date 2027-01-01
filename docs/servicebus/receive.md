# Receive and settle messages

A received message is locked for you. Settle it when you are done: complete it, abandon it for another try, move it to the dead-letter queue or defer it. This article shows how, from queues and subscriptions.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusMessagingClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `messaging` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery
```

## Receive from a queue

`ReceiveMessagesAsync` receives from a queue. Each message is locked until you settle it.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders", maxMessages: 10, maxWaitTime: TimeSpan.FromSeconds(5)))
{
    Console.WriteLine(delivery.Body.ToString());
    await messaging.CompleteMessageAsync(delivery);
}
```

## Receive from a subscription

`ReceiveSubscriptionMessagesAsync` receives from a subscription of a topic.

```csharp
foreach (var delivery in await messaging.ReceiveSubscriptionMessagesAsync("order-events", "billing"))
    await messaging.CompleteMessageAsync(delivery);
```

## Complete a message

`CompleteMessageAsync` removes a handled message.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.CompleteMessageAsync(delivery);
```

## Abandon a message

`AbandonMessageAsync` releases a message so it is delivered again.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.AbandonMessageAsync(delivery);
```

## Dead-letter a message

`DeadLetterMessageAsync` sets aside a message that cannot be handled.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
    await messaging.DeadLetterMessageAsync(delivery, "invalid", "The order has no customer.");
```

## Defer a message

`DeferMessageAsync` sets a received message aside. It stays in the queue and is received again only by its sequence number.

```csharp
await messaging.DeferMessageAsync(delivery);
deferredNumbers.Add(delivery.SequenceNumber);
```

## Renew a lock

`RenewMessageLockAsync` keeps the lock during long work.

```csharp
foreach (var delivery in await messaging.ReceiveMessagesAsync("orders"))
{
    await messaging.RenewMessageLockAsync(delivery);
    await messaging.CompleteMessageAsync(delivery);
}
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusMessagingClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusMessagingClient)
