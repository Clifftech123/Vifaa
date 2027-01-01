# Read events without checkpoints

The reading client reads events as a stream, with no checkpoints and no sharing of partitions, for tools, tests and replays.

## Prerequisites

- The `Vifaa.EventHubs` package, with `IEventHubsReadingClient` registered as shown in the [Azure Event Hubs overview](index.md). In the examples, `reading` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.EventHubs;        // IEventHubsReadingClient
using Vifaa.EventHubs.Models;
```

## Set up the reading client

`IEventHubsReadingClient` reads events as a stream, with no checkpoints and no sharing of partitions, for tools, tests and replays. For a service that must not lose its place, use `ProcessEventsAsync`.

```csharp
builder.Services.AddVifaa()
    .AddEventHubsReading(options =>
    {
        options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
        options.EventHubName = "orders";
    });
```

It needs the **Azure Event Hubs Data Receiver** role. A consumer group allows 5 readers per partition at a time.

## Read all partitions

`ReadEventsAsync` reads every partition at once until the token is cancelled. Events of one partition are in order; across partitions they are not.

```csharp
await foreach (EventHubsReceivedEvent received in reading.ReadEventsAsync(startReadingAtEarliestEvent: true, cancellationToken))
    Console.WriteLine(received.Body);
```

`CheckpointAsync` on these events throws `InvalidOperationException`: there is nowhere to store a checkpoint.

## Read one partition

`ReadEventsFromPartitionAsync` reads one partition from a position until the token is cancelled.

```csharp
await foreach (EventHubsReceivedEvent received in reading.ReadEventsFromPartitionAsync("0",
    EventHubsStartPosition.FromEnqueuedTime(DateTimeOffset.UtcNow.AddHours(-1)), cancellationToken))
    Console.WriteLine($"{received.SequenceNumber}: {received.Body}");
```

## Next steps

- [Azure Event Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IEventHubsReadingClient` in the API reference](xref:Vifaa.EventHubs.IEventHubsReadingClient)
