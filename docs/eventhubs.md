# Vifaa Event Hubs guide

One section per method of `IEventHubsSendingClient`, `IEventHubsProcessingClient` and `IEventHubsReadingClient`. In the examples, `sending`, `processing` and `reading` are those interfaces.

## Permissions and costs

With managed identity, give the application only the roles it uses:

| To | Role | Grant it on |
| --- | --- | --- |
| Send events | **Azure Event Hubs Data Sender** | The event hub |
| Read events | **Azure Event Hubs Data Receiver** | The event hub |
| Keep checkpoints | **Storage Blob Data Contributor** | The checkpoint container |

Reading always needs the last two together. A new role can take a few minutes to work.

Event Hubs is billed for the capacity you choose. Basic and Standard also bill the events sent, in steps of 64 KB: an event of 96 KB counts as two. Reading events is not billed per event. Every checkpoint is a write to Blob Storage, and consumers also write there to share the partitions. See [Event Hubs pricing](https://azure.microsoft.com/pricing/details/event-hubs/) and [Blob Storage pricing](https://azure.microsoft.com/pricing/details/storage/blobs/).

| Limit | Basic | Standard | Premium | Dedicated |
| --- | --- | --- | --- | --- |
| Largest request, for one event or a batch | 256 KB | 1 MB | 1 MB | 20 MB |
| Consumer groups for each event hub | 1 | 20 | 100 | 1,000 |
| Longest time events are kept | 1 day | 7 days | 90 days | 90 days |

See [quotas and limits](https://learn.microsoft.com/azure/event-hubs/event-hubs-quotas) for the rest.

## Setup

```csharp
using Vifaa;
using Vifaa.EventHubs;        // IEventHubsSendingClient, IEventHubsProcessingClient
using Vifaa.EventHubs.Models; // EventHubsOutgoingEvent, EventHubsReceivedEvent, EventHubsProcessingError

builder.Services.AddVifaa()
    .AddEventHubsSending(options =>
    {
        options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
        options.EventHubName = "orders";
    })
    .AddEventHubsProcessing(options =>
    {
        options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
        options.EventHubName = "orders";
        options.ConsumerGroup = "billing"; // $Default when not set
        options.CheckpointContainerUri = new Uri("https://contoso.blob.core.windows.net/billing-checkpoints");
    });
```

Each registration works with one event hub. For a second one, create the client yourself with `new EventHubsSendingClient(options)`.

The event hub, consumer group and blob container must already exist. The container is not created for you, because a mistyped name would then make every event be read again. Create it once:

```sh
az storage container create --account-name contoso --name billing-checkpoints --auth-mode login
```

Use one container for each consumer group, and nothing else in it. In that storage account, turn off hierarchical namespace, blob soft delete and versioning, as [Microsoft recommends](https://learn.microsoft.com/azure/event-hubs/event-processor-balance-partition-load#checkpoint).

Failed requests throw `AzureServiceException`. Its `ErrorCode` is the reason, such as `ResourceNotFound` for a missing event hub or `ContainerNotFound` for a missing container.

[SendEventAsync](#sendeventasync), [SendEventsAsync](#sendeventsasync), [SendEventsToPartitionAsync](#sendeventstopartitionasync), [GetEventHubDetailsAsync](#geteventhubdetailsasync), [GetPartitionDetailsAsync](#getpartitiondetailsasync), [ProcessEventsAsync](#processeventsasync), [CheckpointAsync](#checkpointasync)

**Reading without checkpoints:** [ReadEventsFromPartitionAsync](#readeventsfrompartitionasync), [ReadEventsAsync](#readeventsasync)

## SendEventAsync

Sends one event.

```csharp
await sending.SendEventAsync(new EventHubsOutgoingEvent("order-42 created") { MessageId = "order-42-created" });
```

## SendEventsAsync

Sends many events in as few requests as their size allows. Events with the same partition key are read in the order they were sent.

```csharp
await sending.SendEventsAsync(
    new[] { new EventHubsOutgoingEvent("order-42 created"), new EventHubsOutgoingEvent("order-42 paid") },
    partitionKey: "order-42");
```

- **One event is too large.** You get `MessageSizeExceeded` with its index in the list, and nothing is sent.
- **The events need several requests.** Each request is accepted whole or not at all. If a later one fails, the earlier events stay in the event hub, and the message of the exception says how many.
- **Sending again after a failure.** This can make duplicates. Set `MessageId`, so that readers can recognise them.

## SendEventsToPartitionAsync

Sends a batch to one partition you choose. Prefer a partition key, which keeps related events together and lets Event Hubs spread the load; name a partition only when the readers depend on it.

```csharp
await sending.SendEventsToPartitionAsync("0", new[] { new EventHubsOutgoingEvent("tick") });
```

## GetEventHubDetailsAsync

Reads the name, creation time and partition ids of the event hub. Both the sending and the reading client have it.

```csharp
EventHubsDetails hub = await sending.GetEventHubDetailsAsync();
Console.WriteLine($"{hub.Name}: {hub.PartitionIds.Count} partitions");
```

## GetPartitionDetailsAsync

Reads the sequence numbers and last enqueued time of one partition, such as to see how far behind a reader is.

```csharp
EventHubsPartitionDetails partition = await sending.GetPartitionDetailsAsync("0");
Console.WriteLine($"last {partition.LastEnqueuedSequenceNumber} at {partition.LastEnqueuedOn}");
```

## ProcessEventsAsync

Reads events until you cancel the token. Each partition continues after its last checkpoint, or starts at its oldest event when it has none.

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

## CheckpointAsync

Records that an event, and every earlier one in its partition, has been handled. Call it on the event, after the work is done.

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

## Testing your handler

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

## Reading without checkpoints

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

## ReadEventsFromPartitionAsync

Reads one partition from a position until the token is cancelled.

```csharp
await foreach (EventHubsReceivedEvent received in reading.ReadEventsFromPartitionAsync("0",
    EventHubsStartPosition.FromEnqueuedTime(DateTimeOffset.UtcNow.AddHours(-1)), cancellationToken))
    Console.WriteLine($"{received.SequenceNumber}: {received.Body}");
```

## ReadEventsAsync

Reads every partition at once until the token is cancelled. Events of one partition are in order; across partitions they are not.

```csharp
await foreach (EventHubsReceivedEvent received in reading.ReadEventsAsync(startReadingAtEarliestEvent: true, cancellationToken))
    Console.WriteLine(received.Body);
```

`CheckpointAsync` on these events throws `InvalidOperationException`: there is nowhere to store a checkpoint.

## Not covered

| Feature | Why |
| --- | --- |
| Creating namespaces, event hubs and consumer groups | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.EventHubs`. |
| Kafka clients | Event Hubs takes Kafka clients directly; use a Kafka library. |
| Schema Registry | A separate package, `Azure.Data.SchemaRegistry`. |
| Idempotent publishing | A preview option of the SDK's buffered producer. |

