# Vifaa.EventGrid

Publish events to Azure Event Grid topics and domains, one at a time or in batches, in the CloudEvents format. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.EventGrid
```

## Register

```csharp
using Vifaa;
using Vifaa.EventGrid;        // IEventGridPublishingClient
using Vifaa.EventGrid.Models; // EventGridOutgoingEvent

builder.Services.AddVifaa()
    .AddEventGridPublishing(options =>
        options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net/api/events"));
```

## Use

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

## What you can do

- Publish one event, or up to 5,000 in one request
- Send an object as JSON, text or bytes
- Set the ID, time, subject, schema and your own attributes of an event

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/eventgrid.md) for every method with an example.

## Limits

One request can be up to 1 MB. When it is larger, Event Grid refuses it and you get an `AzureServiceException` with status 413. Vifaa never splits your events over several requests. A retried request can publish an event twice, with the same ID both times. See [batches and duplicates](https://github.com/Clifftech123/Vifaa/blob/main/docs/eventgrid.md#batches-and-duplicates).

## Permissions and costs

The identity of the application needs the **EventGrid Data Sender** role on the topic or domain. See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/eventgrid.md#permissions-and-costs) for the details and how the service is billed.

## Errors

Failed requests, including network and sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace.

## Connecting

Set `Endpoint`. The application signs in with `DefaultAzureCredential`, which uses managed identity in Azure. Set `AccessKey` as well to use an access key instead. A configured Azure SDK client also works.

The topic or domain must be created with the CloudEvents 1.0 input schema. Topics in an Event Grid namespace are not supported.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
