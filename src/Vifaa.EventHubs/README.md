# Azure Event Hubs for .NET with Vifaa

`Vifaa.EventHubs` gives your application three injectable clients for Azure Event Hubs. `IEventHubsSendingClient` sends events. `IEventHubsProcessingClient` processes them with checkpoints, so a restarted application continues where it stopped. `IEventHubsReadingClient` reads them directly, for tools and replays. You don't need to install `Azure.Messaging.EventHubs` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/eventhubs/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.EventHubs.IEventHubsSendingClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.EventHubs) | [Package](https://www.nuget.org/packages/Vifaa.EventHubs)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.EventHubs
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Event Hubs namespace and event hub](https://learn.microsoft.com/azure/event-hubs/event-hubs-create).
- For processing, a blob container for the checkpoints.

### Register the client

Add the part you need. Many applications only send or only read.

```csharp
using Vifaa;
using Vifaa.EventHubs;        // IEventHubsSendingClient, IEventHubsProcessingClient
using Vifaa.EventHubs.Models; // EventHubsOutgoingEvent, EventHubsReceivedEvent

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
        options.CheckpointContainerUri = new Uri("https://contoso.blob.core.windows.net/order-checkpoints");
    });
```

The event hub and the blob container must already exist.

To read without checkpoints, register the reading client:

```csharp
builder.Services.AddVifaa()
    .AddEventHubsReading(options =>
    {
        options.FullyQualifiedNamespace = "contoso.servicebus.windows.net";
        options.EventHubName = "orders";
    });
```

The clients sign in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. A connection string also works through `options.ConnectionString`; keep it out of source control.

## Key concepts

- **Event hubs and partitions.** An event hub splits its events into partitions. Events with the same partition key land in the same partition, in order.
- **Consumer groups.** Each application reads through its own consumer group, with its own place in each partition.
- **Checkpoints.** The processor records how far it got in Blob Storage, so after a restart it continues from there.
- **At least once.** After a restart, events since the last checkpoint are read again, so make handling safe to repeat.

## Examples

Send:

```csharp
await sending.SendEventsAsync(
    new[] { new EventHubsOutgoingEvent("order-42 created"), new EventHubsOutgoingEvent("order-42 paid") },
    partitionKey: "order-42");
```

Read, for as long as the application runs:

```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Vifaa.EventHubs;
using Vifaa.EventHubs.Models;

public sealed class OrderWorker(IEventHubsProcessingClient processing, ILogger<OrderWorker> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        processing.ProcessEventsAsync(HandleAsync, LogAsync, stoppingToken);

    private async Task HandleAsync(EventHubsReceivedEvent receivedEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("{Order}", receivedEvent.Body.ToString());
        await receivedEvent.CheckpointAsync();
    }

    private Task LogAsync(EventHubsProcessingError error)
    {
        logger.LogWarning(error.Exception, "{Operation} failed on partition {Partition}", error.Operation, error.PartitionId);
        return Task.CompletedTask;
    }
}
```

## Troubleshooting

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. Its `ErrorCode` is the reason, such as `ResourceNotFound` for a missing event hub or `ContainerNotFound` for a missing checkpoint container. A failed sign-in has the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Send events](https://clifftech123.github.io/Vifaa/docs/eventhubs/send.html)
- [Process events with checkpoints](https://clifftech123.github.io/Vifaa/docs/eventhubs/process.html)
- [Read events without checkpoints](https://clifftech123.github.io/Vifaa/docs/eventhubs/read.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/eventhubs/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
