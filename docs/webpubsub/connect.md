# Connect clients

A client connects with a WebSocket address that carries an access token. This article shows how to create that address.

## Prerequisites

- The `Vifaa.WebPubSub` package, with `IWebPubSubMessagingClient` registered as shown in the [Azure Web PubSub overview](index.md). In the examples, `webPubSub` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.WebPubSub;        // IWebPubSubMessagingClient
using Vifaa.WebPubSub.Models; // WebPubSubOutgoingMessage
```

## Create a client access address

`GetClientAccessUriAsync` creates the address a client uses to open its WebSocket connection. **The address is a secret**: anyone who has it can connect as that client until it expires. Give it only to a signed-in user, over HTTPS, and do not log it. `ToString()` and serialization leave it out, so read it with `GetUri()`.

```csharp
var options = new WebPubSubClientAccessOptions
{
    UserId = "user-42",
    ExpiresAfter = TimeSpan.FromMinutes(5),
};
options.Groups.Add("room-7");                        // joined on connect
options.Roles.Add("webpubsub.sendToGroup.room-7");   // may send to this group only

WebPubSubClientAccessUri access = await webPubSub.GetClientAccessUriAsync(options);
Uri address = access.GetUri(); // wss://...
```

Without options, the connection has no user, roles or groups, and the address works for 1 hour. A .NET client can connect with `System.Net.WebSockets.ClientWebSocket`:

```csharp
using var socket = new ClientWebSocket();
await socket.ConnectAsync(address, cancellationToken);
```

## Next steps

- [Azure Web PubSub overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IWebPubSubMessagingClient` in the API reference](xref:Vifaa.WebPubSub.IWebPubSubMessagingClient)
