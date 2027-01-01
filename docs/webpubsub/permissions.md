# Manage connection permissions

A connection can be allowed to send to a group or join it. This article shows how to grant, revoke and check those permissions.

## Prerequisites

- The `Vifaa.WebPubSub` package, with `IWebPubSubMessagingClient` registered as shown in the [Azure Web PubSub overview](index.md). In the examples, `webPubSub` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.WebPubSub;        // IWebPubSubMessagingClient
using Vifaa.WebPubSub.Models; // WebPubSubOutgoingMessage
```

## Grant a permission

`GrantPermissionAsync` lets a connection send to a group, or join and leave one, without a new token. Leave out the group to grant it for every group.

```csharp
await webPubSub.GrantPermissionAsync(connectionId, WebPubSubConnectionPermission.SendToGroup, "room-7");
```

## Revoke a permission

`RevokePermissionAsync` takes a permission back.

```csharp
await webPubSub.RevokePermissionAsync(connectionId, WebPubSubConnectionPermission.SendToGroup, "room-7");
```

## Check a permission

`HasPermissionAsync` checks whether a connection has a permission.

```csharp
bool canSend = await webPubSub.HasPermissionAsync(connectionId, WebPubSubConnectionPermission.SendToGroup, "room-7");
```

## Next steps

- [Azure Web PubSub overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IWebPubSubMessagingClient` in the API reference](xref:Vifaa.WebPubSub.IWebPubSubMessagingClient)
