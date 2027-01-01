# Manage groups and users

This article shows how to add users and connections to groups, remove them, and check who is in a group.

## Prerequisites

- The `Vifaa.SignalR` package, with `ISignalRMessagingClient` registered as shown in the [Azure SignalR Service overview](index.md). In the examples, `signalr` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.SignalR;        // ISignalRMessagingClient
using Vifaa.SignalR.Models; // SignalRClientConnection
```

## Add a user to a group

`AddUserToGroupAsync` puts a user in a group. Without a time to live, the membership lasts at most one year and the service keeps only the 100 groups the user joined last. With one, it lasts that long (up to 365 days). `TimeSpan.Zero` adds only the connections open now.

```csharp
await signalr.AddUserToGroupAsync("sales", "user-42");
await signalr.AddUserToGroupAsync("flash-sale", "user-42", TimeSpan.FromHours(1));
```

Groups are not a security check by themselves: remove a user who loses access.

## Remove a user from a group

Use `RemoveUserFromGroupAsync`. ```csharp
await signalr.RemoveUserFromGroupAsync("sales", "user-42");
```

## Remove a user from every group

Use `RemoveUserFromAllGroupsAsync`. ```csharp
await signalr.RemoveUserFromAllGroupsAsync("user-42");
```

## Check that a user is in a group

Use `IsUserInGroupAsync`. ```csharp
bool isMember = await signalr.IsUserInGroupAsync("sales", "user-42");
```

## Check that a user is connected

`UserExistsAsync` says whether the user has a connection to the hub now.

```csharp
bool isOnline = await signalr.UserExistsAsync("user-42");
```

## Add a connection to a group

`AddConnectionToGroupAsync` adds one connection to a group. Unlike a user's membership, it ends when the connection closes.

```csharp
await signalr.AddConnectionToGroupAsync("room-7", connectionId);
```

## Remove a connection from a group

`RemoveConnectionFromGroupAsync` removes one connection from a group.

```csharp
await signalr.RemoveConnectionFromGroupAsync("room-7", connectionId);
```

## Remove a connection from every group

`RemoveConnectionFromAllGroupsAsync` removes a connection from every group.

```csharp
await signalr.RemoveConnectionFromAllGroupsAsync(connectionId);
```

## List the connections of a group

`GetGroupConnectionIdsAsync` lists the connections in a group.

```csharp
await foreach (string id in signalr.GetGroupConnectionIdsAsync("room-7"))
    Console.WriteLine(id);
```

## Check that a group has connections

`GroupExistsAsync` checks whether a group has any connection.

```csharp
bool active = await signalr.GroupExistsAsync("room-7");
```

## Next steps

- [Azure SignalR Service overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ISignalRMessagingClient` in the API reference](xref:Vifaa.SignalR.ISignalRMessagingClient)
