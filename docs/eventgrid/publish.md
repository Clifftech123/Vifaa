# Publish events to a topic or domain

This article shows how to create events and publish them to an Event Grid topic or domain, one at a time, in a batch or already encoded.

## Prerequisites

- The `Vifaa.EventGrid` package, with `IEventGridPublishingClient` registered as shown in the [Azure Event Grid overview](index.md). In the examples, `eventGrid` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.EventGrid;        // IEventGridPublishingClient
using Vifaa.EventGrid.Models; // EventGridOutgoingEvent
```

## Create an event

An event has a source (where it happened), a type (what happened) and content:

```csharp
var placed = EventGridOutgoingEvent.FromJson("/orders/web", "Contoso.Orders.OrderPlaced", new { orderId = "A-17", total = 40 });
var note = EventGridOutgoingEvent.FromText("/orders/web", "Contoso.Orders.NoteAdded", "Leave at the door.");
var photo = EventGridOutgoingEvent.FromBytes("/orders/web", "Contoso.Orders.PhotoAdded", imageBytes, "image/png");
```

`FromJson` uses camel case names unless you pass your own `JsonSerializerOptions`. Bytes are sent as base64, which makes them a third larger.

| Property | Default |
| --- | --- |
| `Id` | A new GUID. Together with the source it must be unique for each distinct event |
| `Time` | The time the object was created |
| `Subject` | None. Subscriptions can filter on how it starts and ends |
| `DataSchema` | None |
| `ExtensionAttributes` | Empty. Names have only lowercase letters and digits. Subscriptions can filter on them |

```csharp
placed.Subject = "orders/A-17";
placed.ExtensionAttributes["tenant"] = "north";
```

When you publish to a **domain**, the source is the name of the topic in the domain that receives the event.

## Publish an event

`SendEventAsync` publishes one event.

```csharp
await eventGrid.SendEventAsync(
    EventGridOutgoingEvent.FromJson("/orders/web", "Contoso.Orders.OrderPlaced", new { orderId = "A-17" }));
```

## Publish several events

`SendEventsAsync` publishes several events in one request. An empty list sends nothing.

```csharp
await eventGrid.SendEventsAsync(new[] { placed, note, photo });
```

For a long list, choose a batch size that keeps each request under 1 MB:

```csharp
foreach (var batch in events.Chunk(500))
    await eventGrid.SendEventsAsync(batch, cancellationToken);
```

Each batch is a request of its own. When one fails, the batches before it have already been published, so go on from the batch that failed.

## Publish encoded events

`SendEncodedEventsAsync` publishes events that are already JSON, such as ones read from a file or forwarded from elsewhere, without parsing them into objects. The content must be a JSON array of up to 5,000 events in the schema of the topic.

```csharp
byte[] json = await File.ReadAllBytesAsync("events.json");
await eventGrid.SendEncodedEventsAsync(json);
```

## Batches and duplicates

- **Limits.** A request can have up to 5,000 events and be up to 1 MB, for all events together. These are [limits of Event Grid](https://learn.microsoft.com/azure/event-grid/quotas-limits), and they cannot be raised.
- **Too many events.** More than 5,000 throw an `ArgumentException` before anything is sent.
- **Too large.** Event Grid answers with 413, and you get an `AzureServiceException` with that `StatusCode`. It is not retried. Send fewer events at a time.
- **One result.** `SendEventsAsync` makes one request and never splits it, so it reports one result for all events.
- **Duplicates.** A request that is retried can publish an event twice. This happens when the first request arrived but its answer was lost. Event Grid also delivers each event at least once, and not always in order. Receivers should therefore skip an event when they have already handled its source and ID.
- **Trying again.** After a failure without a clear answer, such as a timeout, the events may or may not have been published. Send the same objects again, not new ones, so that the IDs stay the same.

## Next steps

- [Azure Event Grid overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IEventGridPublishingClient` in the API reference](xref:Vifaa.EventGrid.IEventGridPublishingClient)
