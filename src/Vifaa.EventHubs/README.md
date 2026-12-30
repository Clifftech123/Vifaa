# Vifaa.EventHubs

Send events to Azure Event Hubs, and read them with checkpoints so that a restarted application continues where it stopped. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.EventHubs
```

## Register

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

## Use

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

## What you can do

- Send one event or many, with an optional partition key that keeps related events in order
- Read every partition, shared between all running copies of your application
- Checkpoint after handling, so nothing is skipped after a restart

Events are delivered **at least once**. The events since the last checkpoint are handled again after a restart, so handling an event twice must be safe.

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/eventhubs.md) for every method with an example.

## Permissions and costs

| To | Role | Grant it on |
| --- | --- | --- |
| Send events | Azure Event Hubs Data Sender | The event hub |
| Read events | Azure Event Hubs Data Receiver | The event hub |
| Keep checkpoints | Storage Blob Data Contributor | The checkpoint container |

Event Hubs is billed for capacity and, on the Basic and Standard tiers, for events sent. Each checkpoint is a write to Blob Storage. See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/eventhubs.md#permissions-and-costs) for limits and details.

## Errors

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`. An event that is too large has `MessageSizeExceeded`, and nothing is sent.

An exception from your event handler stops the processing and is thrown to you unchanged. The failed event is read again on the next run.

## Connecting

Set `FullyQualifiedNamespace` to sign in with managed identity, or `ConnectionString`. For the checkpoints, set `CheckpointContainerUri`, or `CheckpointConnectionString` with `CheckpointContainerName`. A configured Azure SDK client also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
