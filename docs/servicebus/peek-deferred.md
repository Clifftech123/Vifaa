# Peek, deferred and dead-lettered messages

This article shows how to look at messages without locking them, and how to receive messages that were deferred or dead-lettered.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusMessagingClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `messaging` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery
```

## Peek at a queue

`PeekMessagesAsync` reads messages without locking or removing them, such as to look at a queue. Pass a sequence number to continue from it.

```csharp
IReadOnlyList<ServiceBusDelivery> peeked = await messaging.PeekMessagesAsync("orders", maxMessages: 10);
```

## Peek at a subscription

`PeekSubscriptionMessagesAsync` peeks at the messages of a subscription.

```csharp
var peeked = await messaging.PeekSubscriptionMessagesAsync("events", "audit", maxMessages: 10);
```

## Receive deferred messages from a queue

`ReceiveDeferredMessagesAsync` receives deferred messages of a queue by their sequence numbers. Settle them as usual.

```csharp
foreach (ServiceBusDelivery deferred in await messaging.ReceiveDeferredMessagesAsync("orders", deferredNumbers))
    await messaging.CompleteMessageAsync(deferred);
```

## Receive deferred messages from a subscription

`ReceiveDeferredSubscriptionMessagesAsync` receives deferred messages of a subscription.

```csharp
var deferred = await messaging.ReceiveDeferredSubscriptionMessagesAsync("events", "audit", deferredNumbers);
```

## Receive dead-lettered messages from a queue

`ReceiveDeadLetterMessagesAsync` receives from the dead-letter queue of a queue, to inspect, resend or remove failed messages.

```csharp
foreach (ServiceBusDelivery dead in await messaging.ReceiveDeadLetterMessagesAsync("orders", maxMessages: 20)) {
    Console.WriteLine($"{dead.MessageId}: {dead.DeadLetterReason}");
    await messaging.CompleteMessageAsync(dead);
}
```

## Receive dead-lettered messages from a subscription

`ReceiveDeadLetterSubscriptionMessagesAsync` receives from the dead-letter queue of a subscription.

```csharp
var dead = await messaging.ReceiveDeadLetterSubscriptionMessagesAsync("events", "audit", maxMessages: 20);
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusMessagingClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusMessagingClient)
