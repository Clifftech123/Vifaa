# Vifaa Web PubSub guide

One section per method of `IWebPubSubMessagingClient`. In the examples, `webPubSub` is that interface.

## Permissions and costs

With a **connection string**, the access key in it signs every request and no role is needed. The key can do everything on the resource, so keep it in a secret store.

With an **Endpoint**, give the identity of the application the **Web PubSub Service Owner** role on the resource. It grants every data-plane operation. For less access, make a custom role with only the actions you use, under `Microsoft.SignalRService/WebPubSub/`:

| To | Actions |
| --- | --- |
| Add and remove group members | `group/write` |
| Broadcast to the hub or to a group | `hub/send/action`, `group/send/action` |
| Create client access addresses | `clientConnection/generateToken/action` and `clientConnection/write` |

Listing the connections of a group is a read operation. Check that a custom role allows it before you rely on it. See [how to authorize an application](https://learn.microsoft.com/azure/azure-web-pubsub/howto-authorize-from-application) and the [full list of actions](https://learn.microsoft.com/azure/role-based-access-control/permissions/web-and-mobile#microsoftsignalrservice).

Web PubSub is billed for the units of the resource and for outbound traffic, which counts every copy of a message that is delivered. A broadcast to many connections therefore counts many times. See [the billing model](https://learn.microsoft.com/azure/azure-web-pubsub/concept-billing-model) and [Web PubSub pricing](https://azure.microsoft.com/pricing/details/web-pubsub/).

## Setup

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

Set `Endpoint` to sign in with `DefaultAzureCredential`, or `ConnectionString` to use the access key. Wrong settings throw at startup. One registration works with one hub.

To configure the Azure SDK client yourself, register a `WebPubSubServiceClient`, pass a `factory` to `AddWebPubSubMessaging`, or call `WebPubSubMessagingClient.FromClient(...)`. Vifaa's retry settings then do not apply to it.

## Good to know

- **Errors.** Failed requests, including network and sign-in failures, throw `AzureServiceException`. `StatusCode` is 0 when the service was not reached and `null` when signing in failed. Cancelling your token gives an `OperationCanceledException`.
- **Retries.** A send that is retried can deliver a message twice. Turn retries off with `VifaaRetryOptions.None` when that matters.
- **Names.** Group names and user IDs cannot contain `/`, `\`, `?` or `#`. The service [cannot address a name with a slash](https://learn.microsoft.com/azure/azure-web-pubsub/reference-rest-api-data-plane#group-names-and-user-ids-in-request-paths). Map such identifiers to other values, and use the same ones in the client access address.
- **Authorization.** Vifaa does what you ask. Check that the caller may join a group before you add them, and take group names, user IDs and roles from your own data.

[GetClientAccessUriAsync](#getclientaccessuriasync), [AddUserToGroupAsync](#addusertogroupasync), [RemoveUserFromGroupAsync](#removeuserfromgroupasync), [RemoveUserFromAllGroupsAsync](#removeuserfromallgroupsasync), [AddConnectionToGroupAsync](#addconnectiontogroupasync), [RemoveConnectionFromGroupAsync](#removeconnectionfromgroupasync), [RemoveConnectionFromAllGroupsAsync](#removeconnectionfromallgroupsasync), [GetGroupConnectionsAsync](#getgroupconnectionsasync), [SendToAllAsync](#sendtoallasync), [SendToGroupAsync](#sendtogroupasync)

## GetClientAccessUriAsync

Creates the address a client uses to open its WebSocket connection. **The address is a secret**: anyone who has it can connect as that client until it expires. Give it only to a signed-in user, over HTTPS, and do not log it. `ToString()` and serialization leave it out, so read it with `GetUri()`.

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

## AddUserToGroupAsync

Puts the connections of a user in a group. To have a new connection in a group from the start, list the group in its client access address.

```csharp
await webPubSub.AddUserToGroupAsync("room-7", "user-42");
```

## RemoveUserFromGroupAsync

Takes a user out of a group.

```csharp
await webPubSub.RemoveUserFromGroupAsync("room-7", "user-42");
```

## RemoveUserFromAllGroupsAsync

Takes a user out of every group of the hub.

```csharp
await webPubSub.RemoveUserFromAllGroupsAsync("user-42");
```

## AddConnectionToGroupAsync

Puts one connection in a group. It fails if the service does not know the connection. The service gives each connection its ID; get it from `GetGroupConnectionsAsync` or from your event handler.

```csharp
await webPubSub.AddConnectionToGroupAsync("room-7", connectionId);
```

## RemoveConnectionFromGroupAsync

Takes one connection out of a group.

```csharp
await webPubSub.RemoveConnectionFromGroupAsync("room-7", connectionId);
```

## RemoveConnectionFromAllGroupsAsync

Takes one connection out of every group.

```csharp
await webPubSub.RemoveConnectionFromAllGroupsAsync(connectionId);
```

## GetGroupConnectionsAsync

Lists the connections in a group, page by page. The sequence is empty when the group has none.

```csharp
await foreach (var connection in webPubSub.GetGroupConnectionsAsync("room-7"))
    Console.WriteLine($"{connection.ConnectionId} {connection.UserId}");
```

## SendToAllAsync

Broadcasts to every connection of the hub. A message is text, JSON or bytes, up to 1 MB. Success means the service accepted it, not that a client received it.

```csharp
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromText("The shop opens at 9."));
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromJson(new { orderId = "A-17", status = "Shipped" }));
await webPubSub.SendToAllAsync(WebPubSubOutgoingMessage.FromBytes(new byte[] { 1, 2, 3 }), excludedConnectionIds: new[] { connectionId });
```

## SendToGroupAsync

Broadcasts to every connection in a group.

```csharp
await webPubSub.SendToGroupAsync("room-7", WebPubSubOutgoingMessage.FromText("Welcome!"),
    excludedConnectionIds: new[] { connectionId });
```
