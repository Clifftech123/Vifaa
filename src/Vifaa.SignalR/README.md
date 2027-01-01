# Azure SignalR Service for .NET with Vifaa

`Vifaa.SignalR` gives your application one injectable client, `ISignalRMessagingClient`, for Azure SignalR Service. It sends to users, groups, connections and everyone, manages groups and connections, and gives clients the address and token they connect with. You don't need to install `Microsoft.Azure.SignalR.Management` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/signalr/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.SignalR.ISignalRMessagingClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.SignalR) | [Package](https://www.nuget.org/packages/Vifaa.SignalR)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.SignalR
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure SignalR Service](https://learn.microsoft.com/azure/azure-signalr/signalr-quickstart-azure-functions-csharp) resource. Use the **Serverless** mode when no hub server of yours is connected to it.

### Register the client

```csharp
using Vifaa;
using Vifaa.SignalR; // ISignalRMessagingClient

builder.Services.AddVifaa()
    .AddSignalRMessaging(options => {
        options.HubName = "chat";
        options.Endpoint = new Uri("https://contoso.service.signalr.net");
    });
```

The client signs in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. Set `ConnectionString` in place of `Endpoint` to sign in with an access key; keep it out of source control.

## Key concepts

- **Hubs.** A hub is a named channel between your server and its clients. One registration works with one hub.
- **Users, groups and connections.** A connection is one client. A user can have several connections, and a group holds connections or users you add.
- **Negotiate.** A client first asks your API where to connect; `NegotiateAsync` gives it the service address and an access token.
- **Sent once.** A send is not retried, so a message is never delivered twice.

## Examples

```csharp
using Vifaa.SignalR;

public sealed class OrderNotifier(ISignalRMessagingClient signalr)
{
    public Task ShippedAsync(string userId, int orderId, CancellationToken cancellationToken) =>
        signalr.SendToUserAsync(userId, "orderShipped", new { orderId }, cancellationToken);
}
```

## Troubleshooting

Failed requests, sign-ins and network connections throw `AzureServiceException`, in the `Vifaa` namespace.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Send messages](https://clifftech123.github.io/Vifaa/docs/signalr/send.html)
- [Manage groups and users](https://clifftech123.github.io/Vifaa/docs/signalr/groups.html)
- [Connect clients and manage connections](https://clifftech123.github.io/Vifaa/docs/signalr/connections.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/signalr/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
