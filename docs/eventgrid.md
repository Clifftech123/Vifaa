# Vifaa Event Grid guide

One section per method of `IEventGridPublishingClient` and `IEventGridNamespaceClient`. In the examples, `eventGrid` and `namespaceTopic` are those interfaces.

## Permissions and costs

Without an access key, give the identity of the application the **EventGrid Data Sender** role on the topic or domain. A custom role needs only the data action `Microsoft.EventGrid/events/send/action`. See [authentication with Microsoft Entra ID](https://learn.microsoft.com/azure/event-grid/authenticate-with-microsoft-entra-id).

With an **access key**, no role is needed. The key can publish anything to the topic or domain, so keep it in a secret store. Keys stop working when local authentication is turned off on the resource.

Event Grid is billed per operation. Each event you publish is one operation, and so is each attempt to deliver it to a subscriber. Events are counted in blocks of 64 KB, so an event of 130 KB counts as three. A batch saves requests, not operations. See [Event Grid pricing](https://azure.microsoft.com/pricing/details/event-grid/).

## Setup

Create the topic or domain with the CloudEvents 1.0 input schema, the one Microsoft recommends. For a topic:

```sh
az eventgrid topic create --name contoso --resource-group shop --location westeurope --input-schema cloudeventschemav1_0
```

```csharp
using Vifaa;
using Vifaa.EventGrid;        // IEventGridPublishingClient
using Vifaa.EventGrid.Models; // EventGridOutgoingEvent

builder.Services.AddVifaa()
    .AddEventGridPublishing(options =>
        options.Endpoint = new Uri("https://contoso.westeurope-1.eventgrid.azure.net/api/events"));
```

Copy `Endpoint` from the overview page of the topic or domain, with its path. The application signs in with `DefaultAzureCredential`, or with the identity you set up through [Vifaa.Identity](identity.md); set `AccessKey` to use a key instead. Wrong settings throw at startup. One registration works with one topic or domain.

To configure the Azure SDK client yourself, for example with a shared access signature, register an `EventGridPublisherClient`, pass a `factory` to `AddEventGridPublishing`, or call `EventGridPublishingClient.FromClient(...)`. Vifaa's retry settings then do not apply to it.

A topic or domain created with the older Event Grid schema works too: set `Schema = EventGridEventSchema.EventGrid`. That schema carries JSON content only, no extension attributes, and needs a subject; when you leave it out, the source is used. `DataVersion` defaults to `1.0`.

For a topic in an Event Grid namespace, which subscribers pull events from, see [Namespace topics](#namespace-topics).

## Creating an event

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

## Batches and duplicates

- **Limits.** A request can have up to 5,000 events and be up to 1 MB, for all events together. These are [limits of Event Grid](https://learn.microsoft.com/azure/event-grid/quotas-limits), and they cannot be raised.
- **Too many events.** More than 5,000 throw an `ArgumentException` before anything is sent.
- **Too large.** Event Grid answers with 413, and you get an `AzureServiceException` with that `StatusCode`. It is not retried. Send fewer events at a time.
- **One result.** `SendEventsAsync` makes one request and never splits it, so it reports one result for all events.
- **Duplicates.** A request that is retried can publish an event twice. This happens when the first request arrived but its answer was lost. Event Grid also delivers each event at least once, and not always in order. Receivers should therefore skip an event when they have already handled its source and ID.
- **Trying again.** After a failure without a clear answer, such as a timeout, the events may or may not have been published. Send the same objects again, not new ones, so that the IDs stay the same.

## Good to know

- **Errors.** Failed requests, including network and sign-in failures, throw `AzureServiceException`. `StatusCode` is 0 when the service was not reached and `null` when signing in failed. Cancelling your token gives an `OperationCanceledException`.
- **Success.** The call completes when Event Grid has accepted the events, not when a subscriber has received them.
- **Retries.** Turn them off with `VifaaRetryOptions.None` when you want to handle every failure yourself.
- **Content.** Every subscriber of the topic can read the event, so do not put secrets in it.

[SendEventAsync](#sendeventasync), [SendEventsAsync](#sendeventsasync), [SendEncodedEventsAsync](#sendencodedeventsasync)

## SendEventAsync

Publishes one event.

```csharp
await eventGrid.SendEventAsync(
    EventGridOutgoingEvent.FromJson("/orders/web", "Contoso.Orders.OrderPlaced", new { orderId = "A-17" }));
```

## SendEventsAsync

Publishes several events in one request. An empty list sends nothing.

```csharp
await eventGrid.SendEventsAsync(new[] { placed, note, photo });
```

For a long list, choose a batch size that keeps each request under 1 MB:

```csharp
foreach (var batch in events.Chunk(500))
    await eventGrid.SendEventsAsync(batch, cancellationToken);
```

Each batch is a request of its own. When one fails, the batches before it have already been published, so go on from the batch that failed.

## SendEncodedEventsAsync

Publishes events that are already JSON, such as ones read from a file or forwarded from elsewhere, without parsing them into objects. The content must be a JSON array of up to 5,000 events in the schema of the topic.

```csharp
byte[] json = await File.ReadAllBytesAsync("events.json");
await eventGrid.SendEncodedEventsAsync(json);
```

## Namespace topics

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

[ReceiveEventsAsync](#receiveeventsasync), [AcknowledgeEventsAsync](#acknowledgeeventsasync), [ReleaseEventsAsync](#releaseeventsasync), [RejectEventsAsync](#rejecteventsasync), [RenewEventLocksAsync](#reneweventlocksasync)

## ReceiveEventsAsync

Receives up to 100 events of a subscription, waiting 10 to 120 seconds for them. Each event is locked for the subscription's lock time.

```csharp
IReadOnlyList<EventGridReceivedEvent> received = await namespaceTopic.ReceiveEventsAsync("fulfilment", maxEvents: 20, TimeSpan.FromSeconds(30));
foreach (EventGridReceivedEvent each in received)
{
    var order = each.GetData<OrderPlaced>();
    await FulfilAsync(order);
}
```

## AcknowledgeEventsAsync

Removes handled events. The result lists the lock tokens that failed, such as ones whose lock ran out.

```csharp
EventGridSettlementResult result = await namespaceTopic.AcknowledgeEventsAsync("fulfilment", received.Select(each => each.LockToken));
foreach (var (lockToken, errorCode, message) in result.FailedLockTokens)
    logger.LogWarning("Could not acknowledge {LockToken}: {ErrorCode}", lockToken, errorCode);
```

## ReleaseEventsAsync

Gives events back to be delivered again, now or after a delay of 10 seconds up to an hour.

```csharp
await namespaceTopic.ReleaseEventsAsync("fulfilment", new[] { failed.LockToken }, EventGridReleaseDelay.OneMinute);
```

## RejectEventsAsync

Stops delivering events that can never be handled. They go to the dead-letter destination, when the subscription has one.

```csharp
await namespaceTopic.RejectEventsAsync("fulfilment", new[] { poison.LockToken });
```

## RenewEventLocksAsync

Extends the locks of events that take long to handle, up to 1,000 at a time.

```csharp
await namespaceTopic.RenewEventLocksAsync("fulfilment", new[] { slow.LockToken });
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating topics, domains, namespaces and subscriptions | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.EventGrid`. |
| Push delivery to webhooks and validation handshakes | Handled by the receiving endpoint, not by a client library. |
| The MQTT broker of namespaces | Clients connect with an MQTT library, not this API. |

