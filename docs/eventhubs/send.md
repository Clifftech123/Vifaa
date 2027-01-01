# Send events

This article shows how to send events to an event hub, with a partition key or to one partition, and how to read the details of the event hub and its partitions.

## Prerequisites

- The `Vifaa.EventHubs` package, with `IEventHubsSendingClient` registered as shown in the [Azure Event Hubs overview](index.md). In the examples, `sending` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.EventHubs;        // IEventHubsSendingClient, IEventHubsProcessingClient
using Vifaa.EventHubs.Models; // EventHubsOutgoingEvent, EventHubsReceivedEvent, EventHubsProcessingError
```

## Send an event

`SendEventAsync` sends one event.

```csharp
await sending.SendEventAsync(new EventHubsOutgoingEvent("order-42 created") { MessageId = "order-42-created" });
```

## Send several events

`SendEventsAsync` sends many events in as few requests as their size allows. Events with the same partition key are read in the order they were sent.

```csharp
await sending.SendEventsAsync(
    new[] { new EventHubsOutgoingEvent("order-42 created"), new EventHubsOutgoingEvent("order-42 paid") },
    partitionKey: "order-42");
```

- **One event is too large.** You get `MessageSizeExceeded` with its index in the list, and nothing is sent.
- **The events need several requests.** Each request is accepted whole or not at all. If a later one fails, the earlier events stay in the event hub, and the message of the exception says how many.
- **Sending again after a failure.** This can make duplicates. Set `MessageId`, so that readers can recognise them.

## Send to a partition

`SendEventsToPartitionAsync` sends a batch to one partition you choose. Prefer a partition key, which keeps related events together and lets Event Hubs spread the load; name a partition only when the readers depend on it.

```csharp
await sending.SendEventsToPartitionAsync("0", new[] { new EventHubsOutgoingEvent("tick") });
```

## Get event hub details

`GetEventHubDetailsAsync` reads the name, creation time and partition ids of the event hub. Both the sending and the reading client have it.

```csharp
EventHubsDetails hub = await sending.GetEventHubDetailsAsync();
Console.WriteLine($"{hub.Name}: {hub.PartitionIds.Count} partitions");
```

## Get partition details

`GetPartitionDetailsAsync` reads the sequence numbers and last enqueued time of one partition, such as to see how far behind a reader is.

```csharp
EventHubsPartitionDetails partition = await sending.GetPartitionDetailsAsync("0");
Console.WriteLine($"last {partition.LastEnqueuedSequenceNumber} at {partition.LastEnqueuedOn}");
```

## Next steps

- [Azure Event Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IEventHubsSendingClient` in the API reference](xref:Vifaa.EventHubs.IEventHubsSendingClient)
