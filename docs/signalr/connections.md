# Connect clients and manage connections

This article shows how to give a client the address and token it connects with, and how to check and close connections.

## Prerequisites

- The `Vifaa.SignalR` package, with `ISignalRMessagingClient` registered as shown in the [Azure SignalR Service overview](index.md). In the examples, `signalr` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.SignalR;        // ISignalRMessagingClient
using Vifaa.SignalR.Models; // SignalRClientConnection
```

## Connect a client

`NegotiateAsync` creates what a client needs to connect as a user. Serve it from the negotiate endpoint of your application. **Require sign-in there, and take the user ID from the signed-in user**, never from the request, or anyone can receive another user's messages.

```csharp
app.MapPost("/chat/negotiate", async (ISignalRMessagingClient signalr, ClaimsPrincipal user, CancellationToken cancellationToken) => {
    SignalRClientConnection connection = await signalr.NegotiateAsync(
        user.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken: cancellationToken);
    return Results.Ok(new { url = connection.Url, accessToken = connection.GetAccessToken() });
}).RequireAuthorization();
```

A SignalR client pointed at `/chat` calls that endpoint and follows it to the service. The token is a secret; `ToString()` and serialization leave it out. It is valid for one hour unless you pass another lifetime.

## Check that a connection exists

`ConnectionExistsAsync` checks whether a connection is open.

```csharp
bool open = await signalr.ConnectionExistsAsync(connectionId);
```

## Close a connection

`CloseConnectionAsync` closes a connection, with a reason the client receives.

```csharp
await signalr.CloseConnectionAsync(connectionId, reason: "Signed out on another device.");
```

## Use your own SDK client

For a setup the options do not cover, register a `ServiceManager` from `Microsoft.Azure.SignalR.Management`, or pass a factory. You still set `HubName`. Serialization and retries are then the ones you gave that client.

```csharp
builder.Services.AddVifaa()
    .AddSignalRMessaging(options => options.HubName = "chat",
        _ => new ServiceManagerBuilder()
            .WithOptions(o => o.ConnectionString = builder.Configuration["SignalR:ConnectionString"])
            .BuildServiceManager());
```

## Next steps

- [Azure SignalR Service overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ISignalRMessagingClient` in the API reference](xref:Vifaa.SignalR.ISignalRMessagingClient)
