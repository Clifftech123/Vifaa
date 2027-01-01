# Send messages

This article shows how to send a message to one user, several users, groups, single connections or every client of the hub.

## Prerequisites

- The `Vifaa.SignalR` package, with `ISignalRMessagingClient` registered as shown in the [Azure SignalR Service overview](index.md). In the examples, `signalr` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.SignalR;        // ISignalRMessagingClient
using Vifaa.SignalR.Models; // SignalRClientConnection
```

## Send to a user

`SendToUserAsync` sends a message to every connection of one user. `orderChanged` is the method the clients listen on. The service does not say whether anyone received it.

```csharp
await signalr.SendToUserAsync("user-42", "orderChanged", new { OrderId = 7, Status = "shipped" });
```

## Send to several users

`SendToUsersAsync` sends to several users, with one request for each. When one fails, the others may still be delivered.

```csharp
await signalr.SendToUsersAsync(new[] { "user-42", "user-43" }, "announcement", "We are back.");
```

## Send to a group

`SendToGroupAsync` sends a message to every connection in a group.

```csharp
await signalr.SendToGroupAsync("sales", "stockChanged", new { Item = "rice", Count = 12 });
```

Leave out connections, such as the one that made the change:

```csharp
await signalr.SendToGroupAsync("sales", "stockChanged", update, excludedConnectionIds: new[] { senderConnectionId });
```

## Send to several groups

`SendToGroupsAsync` sends to several groups, with one request for each. A connection in two of them receives the message twice.

```csharp
await signalr.SendToGroupsAsync(new[] { "sales", "support" }, "announcement", "Meeting at noon.");
```

## Send to everyone

`SendToAllAsync` sends a message to every connection of the hub.

```csharp
await signalr.SendToAllAsync("announcement", "Maintenance starts in five minutes.");
```

It also takes `excludedConnectionIds`.

## Send to a connection

`SendToConnectionAsync` sends a message to one connection, such as a reply to the browser tab that asked. A connection id is what the client gets when it connects.

```csharp
await signalr.SendToConnectionAsync(connectionId, "exportReady", new { Url = downloadUrl });
```

## Send to several connections

`SendToConnectionsAsync` sends a message to several connections.

```csharp
await signalr.SendToConnectionsAsync(new[] { first, second }, "refresh", null);
```

## Next steps

- [Azure SignalR Service overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ISignalRMessagingClient` in the API reference](xref:Vifaa.SignalR.ISignalRMessagingClient)
