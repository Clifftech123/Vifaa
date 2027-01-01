# Manage connections

This article shows how to check whether users, connections and groups are connected, and how to close connections.

## Prerequisites

- The `Vifaa.WebPubSub` package, with `IWebPubSubMessagingClient` registered as shown in the [Azure Web PubSub overview](index.md). In the examples, `webPubSub` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.WebPubSub;        // IWebPubSubMessagingClient
using Vifaa.WebPubSub.Models; // WebPubSubOutgoingMessage
```

## Check that a user is connected

`UserExistsAsync` checks whether a user has an open connection.

```csharp
bool online = await webPubSub.UserExistsAsync("ama");
```

## Check that a connection exists

`ConnectionExistsAsync` checks whether a connection is open.

```csharp
bool open = await webPubSub.ConnectionExistsAsync(connectionId);
```

## Check that a group has connections

`GroupExistsAsync` checks whether a group has any connection.

```csharp
bool active = await webPubSub.GroupExistsAsync("room-7");
```

## Close a connection

`CloseConnectionAsync` closes one connection, with a reason the client receives.

```csharp
await webPubSub.CloseConnectionAsync(connectionId, reason: "Session expired.");
```

## Close the connections of a user

`CloseUserConnectionsAsync` closes every connection of a user, such as after a password change. Keep some open with `excludedConnectionIds`.

```csharp
await webPubSub.CloseUserConnectionsAsync("ama", excludedConnectionIds: new[] { currentConnectionId }, reason: "Signed out elsewhere.");
```

## Close the connections of a group

`CloseGroupConnectionsAsync` closes every connection in a group.

```csharp
await webPubSub.CloseGroupConnectionsAsync("room-7", reason: "The room was closed.");
```

## Close every connection

`CloseAllConnectionsAsync` closes every connection of the hub, such as before maintenance.

```csharp
await webPubSub.CloseAllConnectionsAsync(reason: "Maintenance.");
```

## Next steps

- [Azure Web PubSub overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IWebPubSubMessagingClient` in the API reference](xref:Vifaa.WebPubSub.IWebPubSubMessagingClient)
