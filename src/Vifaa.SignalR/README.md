# Vifaa.SignalR

Send updates to users, groups and connections with Azure SignalR Service. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.SignalR
```

## Register

```csharp
using Vifaa;
using Vifaa.SignalR; // ISignalRMessagingClient

builder.Services.AddVifaa()
    .AddSignalRMessaging(options => {
        options.HubName = "chat";
        options.Endpoint = new Uri("https://contoso.service.signalr.net");
    });
```

## Use

```csharp
using Vifaa.SignalR;

public sealed class OrderNotifier(ISignalRMessagingClient signalr)
{
    public Task ShippedAsync(string userId, int orderId, CancellationToken cancellationToken) =>
        signalr.SendToUserAsync(userId, "orderShipped", new { orderId }, cancellationToken);
}
```

## What you can do

- Send to a user, several users, a group, several groups, a connection or everyone, leaving out some connections
- Add users and connections to groups, remove them, and list a group's connections
- Check whether a user, connection or group exists, and close connections
- Create the address and token a client connects with (`NegotiateAsync`)

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/signalr.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/signalr.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, sign-ins and network connections throw `AzureServiceException`, in the `Vifaa` namespace.

## Connecting

Set `Endpoint` to sign in with managed identity, or `ConnectionString`. A configured Azure SDK `ServiceManager` also works.

On .NET 8 and later, the Azure SDK underneath needs the ASP.NET Core runtime, also in console and worker applications.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
