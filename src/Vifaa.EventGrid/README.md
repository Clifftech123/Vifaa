# Azure Event Grid for .NET with Vifaa

`Vifaa.EventGrid` gives your application two injectable clients for Azure Event Grid. `IEventGridPublishingClient` publishes CloudEvents or Event Grid schema events to topics and domains. `IEventGridNamespaceClient` sends to namespace topics and pulls events from their subscriptions. You don't need to install `Azure.Messaging.EventGrid` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/eventgrid/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.EventGrid.IEventGridPublishingClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.EventGrid) | [Package](https://www.nuget.org/packages/Vifaa.EventGrid)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.EventGrid
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Event Grid topic or domain](https://learn.microsoft.com/azure/event-grid/custom-event-quickstart-portal), or a namespace topic with a queue subscription.

### Register the client

```csharp
using Vifaa;
using Vifaa.EventGrid;        // IEventGridPublishingClient
using Vifaa.EventGrid.Models; // EventGridOutgoingEvent

builder.Services.AddVifaa()
    .AddEventGridPublishing(options =>
        options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net/api/events"));
```

For a namespace topic, register the namespace client:

```csharp
builder.Services.AddVifaa()
    .AddEventGridNamespace(options =>
    {
        options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net");
        options.TopicName = "orders";
    });
```

Both sign in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. An access key also works through `options.AccessKey`; keep it out of source control. Topics and domains use the CloudEvents 1.0 schema by default; set `Schema` for the older Event Grid schema.

## Key concepts

- **Events.** An event has a source (where it happened), a type (what happened) and content.
- **Topics and domains.** Event Grid pushes each published event to every matching subscription.
- **Namespace topics.** A namespace topic keeps events until a subscriber pulls them, then the subscriber acknowledges, releases or rejects each one.
- **At least once.** Event Grid can deliver an event more than once and not always in order, so receivers should skip an event whose source and ID they have already handled.

## Examples

```csharp
using Vifaa.EventGrid;
using Vifaa.EventGrid.Models;

public sealed record Order(string OrderId, decimal Total);

public sealed class OrderEvents(IEventGridPublishingClient eventGrid)
{
    public Task PublishAsync(IEnumerable<Order> orders, CancellationToken cancellationToken) =>
        eventGrid.SendEventsAsync(
            orders.Select(order => EventGridOutgoingEvent.FromJson("/orders/web", "Contoso.Orders.OrderPlaced", order)),
            cancellationToken);
}
```

## Troubleshooting

Failed requests, including network and sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Publish events to a topic or domain](https://clifftech123.github.io/Vifaa/docs/eventgrid/publish.html)
- [Send to and pull from namespace topics](https://clifftech123.github.io/Vifaa/docs/eventgrid/namespace-topics.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/eventgrid/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
