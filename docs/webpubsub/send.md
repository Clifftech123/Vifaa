# Send messages

This article shows how to send a message to every client of the hub, a group, a user or one connection, with an optional filter.

## Prerequisites

- The `Vifaa.WebPubSub` package, with `IWebPubSubMessagingClient` registered as shown in the [Azure Web PubSub overview](index.md). In the examples, `webPubSub` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.WebPubSub;        // IWebPubSubMessagingClient
using Vifaa.WebPubSub.Models; // WebPubSubOutgoingMessage
```

## Send to everyone

`SendToAllAsync` broadcasts to every connection of the hub. A message is text, JSON or bytes, up to 1 MB. Success means the service accepted it, not that a client received it.

```csharp
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromText("The shop opens at 9."));
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromJson(new { orderId = "A-17", status = "Shipped" }));
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromBytes(new byte[] { 1, 2, 3 }), excludedConnectionIds: new[] { connectionId });
```

## Send to a group

`SendToGroupAsync` broadcasts to every connection in a group.

```csharp
await webPubSub.SendToGroupAsync("room-7", WebPubSubOutgoingMessage.FromText("Welcome!"),
    excludedConnectionIds: new[] { connectionId });
```

A filter, written in OData, sends only to the connections that match it, such as connections of some users or in some groups. It works on `SendToAllAsync`, `SendToGroupAsync` and `SendToUserAsync`:

```csharp
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromText("Staff meeting at 3."),
    filter: "'staff' in groups and not('interns' in groups)");
```

## Send to a user

`SendToUserAsync` sends to every connection of a user.

```csharp
await webPubSub.SendToUserAsync("ama", WebPubSubOutgoingMessage.FromJson(new { unread = 3 }));
```

## Send to a connection

`SendToConnectionAsync` sends to one connection.

```csharp
await webPubSub.SendToConnectionAsync(connectionId, WebPubSubOutgoingMessage.FromText("Your export is ready."));
```

## Next steps

- [Azure Web PubSub overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IWebPubSubMessagingClient` in the API reference](xref:Vifaa.WebPubSub.IWebPubSubMessagingClient)
