# Azure Web PubSub for .NET with Vifaa

`Vifaa.WebPubSub` gives your application one injectable client, `IWebPubSubMessagingClient`, for Azure Web PubSub. It creates client access addresses, sends to the hub, groups, users and connections with optional filters, and manages groups, connections and permissions. You don't need to install `Azure.Messaging.WebPubSub` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/webpubsub/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.WebPubSub.IWebPubSubMessagingClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.WebPubSub) | [Package](https://www.nuget.org/packages/Vifaa.WebPubSub)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.WebPubSub
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure Web PubSub](https://learn.microsoft.com/azure/azure-web-pubsub/howto-develop-create-instance) resource.

### Register the client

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

The client signs in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. Set `ConnectionString` to use the access key instead; keep it out of source control. If your application already registers a `WebPubSubServiceClient`, call `AddWebPubSubMessaging()` with no settings and Vifaa uses it.

## Key concepts

- **Hubs.** A hub is a named channel between your server and its WebSocket clients. One registration works with one hub.
- **Users, groups and connections.** A connection is one client. A user can have several connections, and a group holds the connections you add.
- **Client access address.** Your API gives each client a WebSocket address with a token, which can carry its user ID, roles and groups.
- **Filters.** Sends to everyone or a group can take an OData filter, to reach only some connections.

## Examples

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

## Troubleshooting

Failed requests, including network and sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Connect clients](https://clifftech123.github.io/Vifaa/docs/webpubsub/connect.html)
- [Send messages](https://clifftech123.github.io/Vifaa/docs/webpubsub/send.html)
- [Manage groups](https://clifftech123.github.io/Vifaa/docs/webpubsub/groups.html)
- [Manage connections](https://clifftech123.github.io/Vifaa/docs/webpubsub/connections.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/webpubsub/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
