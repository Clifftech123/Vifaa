# SignalR Service permissions, costs and limits

What Azure SignalR Service needs from Azure, what it costs, and what `Vifaa.SignalR` leaves to other tools.

## Permissions and costs

With managed identity, give the identity of the application a role on the SignalR resource:

- **SignalR REST API Owner** to send messages, manage groups and check users.
- **SignalR Service Owner** when it also calls `NegotiateAsync`, which needs to create client tokens too.

A connection string holds an access key, which allows everything.

Azure SignalR Service is billed by units and messages. Only messages that leave the service count, and each 2 KB of a message counts as one. A Free unit allows 20 connections and 20,000 messages a day. A Standard or Premium unit allows 1,000 connections and includes 1,000,000 messages a day. See [Azure SignalR Service pricing](https://azure.microsoft.com/pricing/details/signalr-service/).

## Service mode and messages

When no hub server of yours is connected to the service, set the service mode to **Serverless**.

Messages are sent as JSON with camel case property names, so `new { OrderId = 7 }` arrives as `orderId`. Set `SerializerOptions` to change that.

A send is tried once, so that a message is not delivered twice; other requests follow your retry settings. `StatusCode` is 0 when the service did not answer, and `null` when the SDK does not report it, which happens after retries of a server error, and for some errors on .NET Standard.

## Names

User IDs and group names cannot contain `/`, `\`, `?` or `#`, or be `.` or `..`.

## Not covered

| Feature | Why |
| --- | --- |
| Creating SignalR resources, scaling units and upstream settings | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.SignalR`. |
| Receiving messages from clients | Clients call hub methods on your ASP.NET Core server, or an upstream endpoint; this client only sends. |
| Streaming and client results | They need a persistent server connection, not the REST API. |
