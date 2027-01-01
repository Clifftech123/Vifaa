# Azure Service Bus for .NET with Vifaa

`Vifaa.ServiceBus` gives your application two injectable clients for Azure Service Bus. `IServiceBusMessagingClient` sends, schedules, receives, peeks at, settles and processes messages, with sessions. `IServiceBusManagementClient` creates and changes queues, topics, subscriptions and rules. You don't need to install `Azure.Messaging.ServiceBus` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/servicebus/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.ServiceBus.IServiceBusMessagingClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.ServiceBus) | [Package](https://www.nuget.org/packages/Vifaa.ServiceBus)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.ServiceBus
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure Service Bus namespace](https://learn.microsoft.com/azure/service-bus-messaging/service-bus-quickstart-portal) with a queue or a topic.

### Register the client

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery

builder.Services.AddVifaa()
    .AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

To create and change queues, topics, subscriptions and rules, register the management client as well:

```csharp
builder.Services.AddVifaa()
    .AddServiceBusManagement(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

Both sign in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. A connection string also works through `options.ConnectionString`; keep it out of source control. If your application already registers a `ServiceBusClient`, call `AddServiceBusMessaging()` with no settings and Vifaa uses it.

## Key concepts

- **Queues, topics and subscriptions.** A queue delivers each message to one receiver. A topic delivers a copy to each of its subscriptions, filtered by rules.
- **Settlement.** A received message is locked. Complete it when done, abandon it to try again, dead-letter it when it cannot be handled, or defer it for later.
- **Sessions.** Messages with the same session ID are handled by one receiver, in order.
- **Two clients.** The messaging client needs the Data Sender or Data Receiver role. The management client needs Data Owner, so register it only where you change entities.

## Examples

```csharp
using Vifaa.ServiceBus;

public sealed class OrderWorker(IServiceBusMessagingClient messaging)
{
    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        foreach (var delivery in await messaging.ReceiveMessagesAsync("orders", 10, TimeSpan.FromSeconds(5), cancellationToken))
        {
            await HandleAsync(delivery.Body.ToString(), cancellationToken);
            await messaging.CompleteMessageAsync(delivery, cancellationToken);
        }
    }

    private static Task HandleAsync(string order, CancellationToken cancellationToken) => Task.CompletedTask;
}
```

## Troubleshooting

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. Its `ErrorCode` is the reason, such as `MessagingEntityNotFound` for a missing queue or `MessageLockLost` for a lock that expired before the message was settled. A failed sign-in has the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Send and schedule messages](https://clifftech123.github.io/Vifaa/docs/servicebus/send.html)
- [Receive and settle messages](https://clifftech123.github.io/Vifaa/docs/servicebus/receive.html)
- [Peek, deferred and dead-lettered messages](https://clifftech123.github.io/Vifaa/docs/servicebus/peek-deferred.html)
- [Process messages continuously](https://clifftech123.github.io/Vifaa/docs/servicebus/process.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/servicebus/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
