# Vifaa SignalR guide

One section per method of `ISignalRMessagingClient`. In the examples, `signalr` is that interface.

## Permissions and costs

With managed identity, give the identity of the application a role on the SignalR resource:

- **SignalR REST API Owner** to send messages, manage groups and check users.
- **SignalR Service Owner** when it also calls `NegotiateAsync`, which needs to create client tokens too.

A connection string holds an access key, which allows everything.

Azure SignalR Service is billed by units and messages. Only messages that leave the service count, and each 2 KB of a message counts as one. A Free unit allows 20 connections and 20,000 messages a day. A Standard or Premium unit allows 1,000 connections and includes 1,000,000 messages a day. See [Azure SignalR Service pricing](https://azure.microsoft.com/pricing/details/signalr-service/).

## Setup

```csharp
using Vifaa;
using Vifaa.SignalR;        // ISignalRMessagingClient
using Vifaa.SignalR.Models; // SignalRClientConnection

builder.Services.AddVifaa()
    .AddSignalRMessaging(options => {
        options.HubName = "chat";
        options.Endpoint = new Uri("https://contoso.service.signalr.net");
    });
```

Set `ConnectionString` in place of `Endpoint` to sign in with an access key.

When no hub server of yours is connected to the service, set the service mode to **Serverless**.

Messages are sent as JSON with camel case property names, so `new { OrderId = 7 }` arrives as `orderId`. Set `SerializerOptions` to change that.

Failed requests throw `AzureServiceException`, including failed sign-ins and network failures. A send is tried once, so that a message is not delivered twice; other requests follow your retry settings. Cancelling a call throws `OperationCanceledException`. `StatusCode` is 0 when the service did not answer, and `null` when the SDK does not report it, which happens after retries of a server error, and for some errors on .NET Standard.

User IDs and group names cannot contain `/`, `\`, `?` or `#`, or be `.` or `..`.

[SendToUserAsync](#sendtouserasync), [SendToUsersAsync](#sendtousersasync), [SendToGroupAsync](#sendtogroupasync), [SendToGroupsAsync](#sendtogroupsasync), [SendToAllAsync](#sendtoallasync), [AddUserToGroupAsync](#addusertogroupasync), [RemoveUserFromGroupAsync](#removeuserfromgroupasync), [RemoveUserFromAllGroupsAsync](#removeuserfromallgroupsasync), [IsUserInGroupAsync](#isuseringroupasync), [UserExistsAsync](#userexistsasync), [NegotiateAsync](#negotiateasync)

## SendToUserAsync

Sends a message to every connection of one user. `orderChanged` is the method the clients listen on. The service does not say whether anyone received it.

```csharp
await signalr.SendToUserAsync("user-42", "orderChanged", new { OrderId = 7, Status = "shipped" });
```

## SendToUsersAsync

Sends to several users, with one request for each. When one fails, the others may still be delivered.

```csharp
await signalr.SendToUsersAsync(new[] { "user-42", "user-43" }, "announcement", "We are back.");
```

## SendToGroupAsync

Sends a message to every connection in a group.

```csharp
await signalr.SendToGroupAsync("sales", "stockChanged", new { Item = "rice", Count = 12 });
```

## SendToGroupsAsync

Sends to several groups, with one request for each. A connection in two of them receives the message twice.

```csharp
await signalr.SendToGroupsAsync(new[] { "sales", "support" }, "announcement", "Meeting at noon.");
```

## SendToAllAsync

Sends a message to every connection of the hub.

```csharp
await signalr.SendToAllAsync("announcement", "Maintenance starts in five minutes.");
```

## AddUserToGroupAsync

Puts a user in a group. Without a time to live, the membership lasts at most one year and the service keeps only the 100 groups the user joined last. With one, it lasts that long (up to 365 days). `TimeSpan.Zero` adds only the connections open now.

```csharp
await signalr.AddUserToGroupAsync("sales", "user-42");
await signalr.AddUserToGroupAsync("flash-sale", "user-42", TimeSpan.FromHours(1));
```

Groups are not a security check by themselves: remove a user who loses access.

## RemoveUserFromGroupAsync

```csharp
await signalr.RemoveUserFromGroupAsync("sales", "user-42");
```

## RemoveUserFromAllGroupsAsync

```csharp
await signalr.RemoveUserFromAllGroupsAsync("user-42");
```

## IsUserInGroupAsync

```csharp
bool isMember = await signalr.IsUserInGroupAsync("sales", "user-42");
```

## UserExistsAsync

Says whether the user has a connection to the hub now.

```csharp
bool isOnline = await signalr.UserExistsAsync("user-42");
```

## NegotiateAsync

Creates what a client needs to connect as a user. Serve it from the negotiate endpoint of your application. **Require sign-in there, and take the user ID from the signed-in user**, never from the request, or anyone can receive another user's messages.

```csharp
app.MapPost("/chat/negotiate", async (ISignalRMessagingClient signalr, ClaimsPrincipal user, CancellationToken cancellationToken) => {
    SignalRClientConnection connection = await signalr.NegotiateAsync(
        user.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken: cancellationToken);
    return Results.Ok(new { url = connection.Url, accessToken = connection.GetAccessToken() });
}).RequireAuthorization();
```

A SignalR client pointed at `/chat` calls that endpoint and follows it to the service. The token is a secret; `ToString()` and serialization leave it out. It is valid for one hour unless you pass another lifetime.

## Your own SDK client

For a setup the options do not cover, register a `ServiceManager` from `Microsoft.Azure.SignalR.Management`, or pass a factory. You still set `HubName`. Serialization and retries are then the ones you gave that client.

```csharp
builder.Services.AddVifaa()
    .AddSignalRMessaging(options => options.HubName = "chat",
        _ => new ServiceManagerBuilder()
            .WithOptions(o => o.ConnectionString = builder.Configuration["SignalR:ConnectionString"])
            .BuildServiceManager());
```
