# Use sessions

A session groups related messages, which one receiver handles in order. This article shows how to accept a session and work with it.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusMessagingClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `messaging` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery
```

## Accept a queue session

`AcceptSessionAsync` locks a session of a session-enabled queue, so only this receiver gets its messages, in order. Without an id it takes the next free session. Dispose it to release the lock.

```csharp
await using ServiceBusSession session = await messaging.AcceptSessionAsync("checkout", sessionId: "cart-17");
foreach (ServiceBusDelivery step in await session.ReceiveMessagesAsync(maxMessages: 10))
    await messaging.CompleteMessageAsync(step);
await session.SetStateAsync(BinaryData.FromString("step-3"));
```

## Accept a subscription session

`AcceptSubscriptionSessionAsync` locks a session of a session-enabled subscription.

```csharp
await using var session = await messaging.AcceptSubscriptionSessionAsync("events", "per-customer");
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusMessagingClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusMessagingClient)
