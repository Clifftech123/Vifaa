# Vifaa.ServiceBus

Send, receive and settle Azure Service Bus messages, and manage queues, topics and subscriptions. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.ServiceBus
```

## Register

```csharp
using Vifaa;
using Vifaa.ServiceBus;        // IServiceBusMessagingClient
using Vifaa.ServiceBus.Models; // ServiceBusOutgoingMessage, ServiceBusDelivery

builder.Services.AddVifaa()
    .AddServiceBusMessaging(options => options.FullyQualifiedNamespace = "contoso.servicebus.windows.net");
```

## Use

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

## What you can do

- Send one message or a batch, now or at a scheduled time
- Receive from queues and subscriptions, peek, defer and read dead letters
- Complete, abandon, dead-letter and renew the lock
- Sessions, and continuous processing with concurrency and lock renewal
- Create, change and delete queues, topics, subscriptions and rules, and read their message counts

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/servicebus.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/servicebus.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

## Connecting

Set `FullyQualifiedNamespace` to sign in with managed identity, or `ConnectionString`. A configured Azure SDK client also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
