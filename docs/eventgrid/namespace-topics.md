# Send to and pull from namespace topics

An Event Grid namespace topic keeps events until a subscriber pulls them, like a queue. This article shows how to receive events and settle each one by its lock token.

## Prerequisites

- The `Vifaa.EventGrid` package, with `IEventGridNamespaceClient` registered as shown in the [Azure Event Grid overview](index.md). In the examples, `namespaceTopic` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.EventGrid;        // IEventGridNamespaceClient
using Vifaa.EventGrid.Models;
```

## Set up the namespace client

An Event Grid namespace topic keeps events until a subscriber pulls them, like a queue. Subscribers receive a batch, then acknowledge, release or reject each event by its lock token. Create the namespace, topic and a subscription with the **queue** delivery mode.

```csharp
builder.Services.AddVifaa()
    .AddEventGridNamespace(options =>
    {
        options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net");
        options.TopicName = "orders";
    });
```

To use Azure SDK clients you configured yourself, pass `factory: _ => EventGridNamespaceClient.FromClients(sender, subscription => receiver)` instead.

The application needs the **EventGrid Data Sender** role to send and **EventGrid Data Receiver** to receive, on the namespace or the topic. `SendEventAsync` and `SendEventsAsync` work as above, up to 1,000 events a request. Each receive, acknowledgement, release and rejection is a billed operation.

## Receive events

`ReceiveEventsAsync` receives up to 100 events of a subscription, waiting 10 to 120 seconds for them. Each event is locked for the subscription's lock time.

```csharp
IReadOnlyList<EventGridReceivedEvent> received = await namespaceTopic.ReceiveEventsAsync("fulfilment", maxEvents: 20, TimeSpan.FromSeconds(30));
foreach (EventGridReceivedEvent each in received)
{
    var order = each.GetData<OrderPlaced>();
    await FulfilAsync(order);
}
```

## Acknowledge events

`AcknowledgeEventsAsync` removes handled events. The result lists the lock tokens that failed, such as ones whose lock ran out.

```csharp
EventGridSettlementResult result = await namespaceTopic.AcknowledgeEventsAsync("fulfilment", received.Select(each => each.LockToken));
foreach (var (lockToken, errorCode, message) in result.FailedLockTokens)
    logger.LogWarning("Could not acknowledge {LockToken}: {ErrorCode}", lockToken, errorCode);
```

## Release events

`ReleaseEventsAsync` gives events back to be delivered again, now or after a delay of 10 seconds up to an hour.

```csharp
await namespaceTopic.ReleaseEventsAsync("fulfilment", new[] { failed.LockToken }, EventGridReleaseDelay.OneMinute);
```

## Reject events

`RejectEventsAsync` stops delivering events that can never be handled. They go to the dead-letter destination, when the subscription has one.

```csharp
await namespaceTopic.RejectEventsAsync("fulfilment", new[] { poison.LockToken });
```

## Renew event locks

`RenewEventLocksAsync` extends the locks of events that take long to handle, up to 1,000 at a time.

```csharp
await namespaceTopic.RenewEventLocksAsync("fulfilment", new[] { slow.LockToken });
```

## Next steps

- [Azure Event Grid overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IEventGridNamespaceClient` in the API reference](xref:Vifaa.EventGrid.IEventGridNamespaceClient)
