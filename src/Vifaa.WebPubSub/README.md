# Vifaa.WebPubSub

Send messages and manage connections with Azure Web PubSub. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.WebPubSub
```

## Register

```csharp
using Vifaa;
using Vifaa.WebPubSub;        // IWebPubSubMessagingClient
using Vifaa.WebPubSub.Models; // WebPubSubOutgoingMessage

builder.Services.AddVifaa()
    .AddWebPubSubMessaging(options =>
    {
        options.Endpoint = new Uri("https://contoso.webpubsub.azure.com");
        options.HubName = "chat";
    });
```

## Use

```csharp
using Vifaa.WebPubSub;
using Vifaa.WebPubSub.Models;

public sealed class RoomNotifier(IWebPubSubMessagingClient webPubSub)
{
    public async Task JoinAsync(string room, string userId, CancellationToken cancellationToken)
    {
        await webPubSub.AddUserToGroupAsync(room, userId, cancellationToken);
        await webPubSub.SendToGroupAsync(room, WebPubSubOutgoingMessage.FromText($"{userId} joined."),
            cancellationToken: cancellationToken);
    }
}
```

## What you can do

- Broadcast text, JSON or bytes to the hub, a group, a user or a connection, with OData filters
- Add users and connections to groups, remove them, and list the connections of a group
- Check users, connections and groups, and close connections
- Grant and revoke the permissions of a connection
- Create the address a client connects with. It is a secret, and `ToString()` leaves it out

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/webpubsub.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/webpubsub.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, including network and sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace.

## Connecting

Set `HubName`, and either `Endpoint` or `ConnectionString`. With `Endpoint`, the application signs in with `DefaultAzureCredential`, which uses managed identity in Azure. A configured Azure SDK client also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
