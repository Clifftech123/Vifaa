# Process messages continuously

A processor receives and settles messages in the background until you stop it. This article shows how to process queues, subscriptions and their sessions.

## Prerequisites

- The `Vifaa.ServiceBus` package, with `IServiceBusMessagingClient` registered as shown in the [Azure Service Bus overview](index.md). In the examples, `messaging` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery
```

## Process a queue

`ProcessMessagesAsync` receives messages continuously and passes each to a handler until the token is cancelled. Locks are renewed while the handler runs. By default a message is completed when the handler returns, and abandoned when it throws.

```csharp
await messaging.ProcessMessagesAsync("orders",
    async (delivery, token) => await HandleOrderAsync(delivery.Body.ToString(), token),
    error => { logger.LogError(error.Exception, "Processing {Path} failed", error.EntityPath); return Task.CompletedTask; },
    new ServiceBusProcessingOptions { MaxConcurrentCalls = 4 },
    stoppingToken);
```

## Process a subscription

`ProcessSubscriptionMessagesAsync` processes the messages of a subscription continuously.

```csharp
await messaging.ProcessSubscriptionMessagesAsync("events", "audit", HandleAsync, HandleErrorAsync, cancellationToken: stoppingToken);
```

## Process queue sessions

`ProcessSessionMessagesAsync` processes a session-enabled queue continuously: several sessions at once, each in order.

```csharp
await messaging.ProcessSessionMessagesAsync("checkout", HandleAsync, HandleErrorAsync,
    new ServiceBusProcessingOptions { MaxConcurrentSessions = 8, SessionIdleTimeout = TimeSpan.FromSeconds(30) }, stoppingToken);
```

## Process subscription sessions

`ProcessSubscriptionSessionMessagesAsync` processes a session-enabled subscription continuously.

```csharp
await messaging.ProcessSubscriptionSessionMessagesAsync("events", "per-customer", HandleAsync, HandleErrorAsync, cancellationToken: stoppingToken);
```

## Next steps

- [Azure Service Bus overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IServiceBusMessagingClient` in the API reference](xref:Vifaa.ServiceBus.IServiceBusMessagingClient)
