# Send and schedule messages

This article shows how to send messages to a queue or topic, one at a time or in a batch, and how to schedule them for later or cancel them.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusMessagingClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `messaging` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery
```

## Send a message

`SendMessageAsync` sends one message to a queue or topic.

```csharp
await messaging.SendMessageAsync("orders", new ServiceBusOutgoingMessage("order-42") { Subject = "created" });
```

## Send several messages

`SendMessagesAsync` sends several in one request, all or nothing.

```csharp
await messaging.SendMessagesAsync("orders", new[] { new ServiceBusOutgoingMessage("order-43"), new ServiceBusOutgoingMessage("order-44") });
```

## Schedule a message

`ScheduleMessageAsync` sends a message that becomes visible at a later time, and returns its sequence number to cancel it.

```csharp
long sequenceNumber = await messaging.ScheduleMessageAsync("reminders",
    new ServiceBusOutgoingMessage("renew-subscription"), DateTimeOffset.UtcNow.AddDays(1));
```

## Schedule several messages

`ScheduleMessagesAsync` schedules several messages for the same time, in one request.

```csharp
IReadOnlyList<long> numbers = await messaging.ScheduleMessagesAsync("reminders",
    new[] { new ServiceBusOutgoingMessage("a"), new ServiceBusOutgoingMessage("b") }, DateTimeOffset.UtcNow.AddHours(1));
```

## Cancel a scheduled message

`CancelScheduledMessageAsync` cancels a scheduled message that has not been enqueued yet.

```csharp
await messaging.CancelScheduledMessageAsync("reminders", sequenceNumber);
```

## Cancel several scheduled messages

`CancelScheduledMessagesAsync` cancels several scheduled messages.

```csharp
await messaging.CancelScheduledMessagesAsync("reminders", numbers);
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusMessagingClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusMessagingClient)
