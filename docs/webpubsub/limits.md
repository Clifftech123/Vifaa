# Web PubSub permissions, costs and limits

What Azure Web PubSub needs from Azure, what it costs, and what `Vifaa.WebPubSub` leaves to other tools.

## Permissions and costs

With a **connection string**, the access key in it signs every request and no role is needed. The key can do everything on the resource, so keep it in a secret store.

With an **Endpoint**, give the identity of the application the **Web PubSub Service Owner** role on the resource. It grants every data-plane operation. For less access, make a custom role with only the actions you use, under `Microsoft.SignalRService/WebPubSub/`:

| To | Actions |
| --- | --- |
| Add and remove group members | `group/write` |
| Broadcast to the hub or to a group | `hub/send/action`, `group/send/action` |
| Create client access addresses | `clientConnection/generateToken/action` and `clientConnection/write` |
| Send to a user or a connection | `user/send/action`, `clientConnection/send/action` |
| Check users, connections and groups | `user/read`, `clientConnection/read`, `group/read` |
| Close connections | `clientConnection/write` |

Granting and revoking connection permissions has no data action of its own in the published list, so use **Web PubSub Service Owner** for those.

Listing the connections of a group is a read operation. Check that a custom role allows it before you rely on it. See [how to authorize an application](https://learn.microsoft.com/azure/azure-web-pubsub/howto-authorize-from-application) and the [full list of actions](https://learn.microsoft.com/azure/role-based-access-control/permissions/web-and-mobile#microsoftsignalrservice).

Web PubSub is billed for the units of the resource and for outbound traffic, which counts every copy of a message that is delivered. A broadcast to many connections therefore counts many times. See [the billing model](https://learn.microsoft.com/azure/azure-web-pubsub/concept-billing-model) and [Web PubSub pricing](https://azure.microsoft.com/pricing/details/web-pubsub/).

## Your own SDK client

Set `Endpoint` to sign in with `DefaultAzureCredential`, or `ConnectionString` to use the access key. Wrong settings throw at startup. One registration works with one hub.

To configure the Azure SDK client yourself, register a `WebPubSubServiceClient`, pass a `factory` to `AddWebPubSubMessaging`, or call `WebPubSubMessagingClient.FromClient(...)`. Vifaa's retry settings then do not apply to it.

## Good to know

- **Errors.** Failed requests, including network and sign-in failures, throw `AzureServiceException`. `StatusCode` is 0 when the service was not reached and `null` when signing in failed. Cancelling your token gives an `OperationCanceledException`.
- **Retries.** A send that is retried can deliver a message twice. Turn retries off with `VifaaRetryOptions.None` when that matters.
- **Names.** Group names and user IDs cannot contain `/`, `\`, `?` or `#`. The service [cannot address a name with a slash](https://learn.microsoft.com/azure/azure-web-pubsub/reference-rest-api-data-plane#group-names-and-user-ids-in-request-paths). Map such identifiers to other values, and use the same ones in the client access address.
- **Authorization.** Vifaa does what you ask. Check that the caller may join a group before you add them, and take group names, user IDs and roles from your own data.

## Not covered

| Feature | Why |
| --- | --- |
| Creating resources, hubs and event handler settings | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.WebPubSub`. |
| Handling client events (connect, message, disconnect) | They arrive at your event handler endpoint; use `Microsoft.Azure.WebPubSub.AspNetCore`. |
| Socket.IO mode | A separate client package with its own protocol. |
