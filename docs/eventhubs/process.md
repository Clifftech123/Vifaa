# Process events with checkpoints

A processor reads every partition, shares them with other instances of your application, and records checkpoints in Blob Storage so a restart continues where it stopped. This article shows how.

## Prerequisites

- The `Vifaa.EventHubs` package, with `IEventHubsProcessingClient` registered as shown in the [Azure Event Hubs overview](index.md). In the examples, `processing` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.EventHubs;        // IEventHubsSendingClient, IEventHubsProcessingClient
using Vifaa.EventHubs.Models; // EventHubsOutgoingEvent, EventHubsReceivedEvent, EventHubsProcessingError
```

## Process events

`ProcessEventsAsync` reads events until you cancel the token. Each partition continues after its last checkpoint, or starts at its oldest event when it has none.

```csharp
await processing.ProcessEventsAsync(
    async (receivedEvent, cancellationToken) =>
    {
        Console.WriteLine($"{receivedEvent.PartitionId}: {receivedEvent.Body}");
        await receivedEvent.CheckpointAsync();
    },
    error =>
    {
        Console.Error.WriteLine($"{error.Operation}: {error.Exception.Message}");
        return Task.CompletedTask;
    },
    stoppingToken);
```

**Order.** Events of one partition arrive one at a time and in order. Partitions are handled at the same time, so protect anything the handlers share.

**At least once.** After a restart, a crash or a move to another consumer, the events since the last checkpoint arrive again. Make sure that handling an event twice does no harm.

**When your event handler throws.** Processing stops on every partition, and `ProcessEventsAsync` throws your exception. No later event is handled, so the failed one is not skipped: it arrives again on the next run. To carry on past a bad event, catch the exception in the handler, put the event somewhere safe, and checkpoint.

**When reading fails.** The Azure SDK recovers from failures such as a lost connection, and your error handler is told about each one. Some repeat until someone acts, for example when a role is removed. Throw from the error handler to stop. If processing cannot start or cannot go on, `ProcessEventsAsync` throws `AzureServiceException`.

**Stopping.** Cancel the token. Handlers that are running get their own token cancelled and are waited for, the partitions are given up, and the method completes without an exception. Do not wait for it to complete from inside a handler: it is waiting for that handler.

**Several consumers.** Run as many copies as you like with the same event hub, consumer group and container. They share the partitions, and one partition is read by one copy at a time, so copies beyond the number of partitions stand by. When a copy stops cleanly, others can take its partitions at once. After a crash that can take two to three minutes, because the partitions first have to count as abandoned. While a partition moves, the old copy may still be finishing an event that the new one also handles.

## Record a checkpoint

`CheckpointAsync` records that an event, and every earlier one in its partition, has been handled. Call it on the event, after the work is done.

Each call is a write to Blob Storage. With many events, checkpoint less often and accept that more of them are handled again after a restart:

```csharp
await processing.ProcessEventsAsync(
    async (receivedEvent, cancellationToken) =>
    {
        await SaveAsync(receivedEvent.Body, cancellationToken);
        if (receivedEvent.SequenceNumber % 100 == 0) await receivedEvent.CheckpointAsync();
    },
    error => LogAsync(error),
    stoppingToken);
```

If it fails, it throws `AzureServiceException`. Not catching that stops the processing, like any other exception from the handler.

## Test your handler

`EventHubsReceivedEvent.Create` makes an event without Azure, and can tell you when it was checkpointed.

```csharp
var checkpointed = false;
var receivedEvent = EventHubsReceivedEvent.Create(
    BinaryData.FromString("order-42 created"),
    checkpoint: _ =>
    {
        checkpointed = true;
        return Task.CompletedTask;
    });
```

## Next steps

- [Azure Event Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IEventHubsProcessingClient` in the API reference](xref:Vifaa.EventHubs.IEventHubsProcessingClient)
