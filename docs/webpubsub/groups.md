# Manage groups

This article shows how to add users and connections to groups, remove them, and list the connections of a group.

## Prerequisites

- The `Vifaa.WebPubSub` package, with `IWebPubSubMessagingClient` registered as shown in the [Azure Web PubSub overview](index.md). In the examples, `webPubSub` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.WebPubSub;        // IWebPubSubMessagingClient
using Vifaa.WebPubSub.Models; // WebPubSubOutgoingMessage
```

## Add a user to a group

`AddUserToGroupAsync` puts the connections of a user in a group. To have a new connection in a group from the start, list the group in its client access address.

```csharp
await webPubSub.AddUserToGroupAsync("room-7", "user-42");
```

## Remove a user from a group

`RemoveUserFromGroupAsync` takes a user out of a group.

```csharp
await webPubSub.RemoveUserFromGroupAsync("room-7", "user-42");
```

## Remove a user from every group

`RemoveUserFromAllGroupsAsync` takes a user out of every group of the hub.

```csharp
await webPubSub.RemoveUserFromAllGroupsAsync("user-42");
```

## Add a connection to a group

`AddConnectionToGroupAsync` puts one connection in a group. It fails if the service does not know the connection. The service gives each connection its ID; get it from `GetGroupConnectionsAsync` or from your event handler.

```csharp
await webPubSub.AddConnectionToGroupAsync("room-7", connectionId);
```

## Remove a connection from a group

`RemoveConnectionFromGroupAsync` takes one connection out of a group.

```csharp
await webPubSub.RemoveConnectionFromGroupAsync("room-7", connectionId);
```

## Remove a connection from every group

`RemoveConnectionFromAllGroupsAsync` takes one connection out of every group.

```csharp
await webPubSub.RemoveConnectionFromAllGroupsAsync(connectionId);
```

## Add connections to groups by filter

`AddConnectionsToGroupsAsync` adds the connections that match a filter to several groups in one call. Without a filter, it adds every connection.

```csharp
await webPubSub.AddConnectionsToGroupsAsync(new[] { "announcements", "staff" }, filter: "userId eq 'ama'");
```

## Remove connections from groups by filter

`RemoveConnectionsFromGroupsAsync` removes the connections that match a filter from several groups.

```csharp
await webPubSub.RemoveConnectionsFromGroupsAsync(new[] { "staff" }, filter: "userId eq 'kofi'");
```

## List the connections of a group

`GetGroupConnectionsAsync` lists the connections in a group, page by page. The sequence is empty when the group has none.

```csharp
await foreach (var connection in webPubSub.GetGroupConnectionsAsync("room-7"))
    Console.WriteLine($"{connection.ConnectionId} {connection.UserId}");
```

## Next steps

- [Azure Web PubSub overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IWebPubSubMessagingClient` in the API reference](xref:Vifaa.WebPubSub.IWebPubSubMessagingClient)
