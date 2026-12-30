# Vifaa Notification Hubs guide

One section per method of `INotificationHubsPushClient`. In the examples, `push` is that interface.

## Permissions and costs

The application signs in with the connection string of an **access policy of the hub**; a policy of the namespace cannot send. Create a policy with only the **Send** right for your backend. `DefaultFullSharedAccessSignature` also works, but it can manage the hub too. Never put a connection string that can send into a client application.

The hub also needs the credentials of each platform: a Firebase service account for FCM v1, and a token or certificate for APNs.

Notification Hubs is billed per namespace, in Free, Basic and Standard tiers with different numbers of devices and pushes. Only Standard returns a notification identifier and has per-notification telemetry. See [Notification Hubs pricing](https://azure.microsoft.com/pricing/details/notification-hubs/).

## Setup

```csharp
using Vifaa;
using Vifaa.NotificationHubs;        // INotificationHubsPushClient
using Vifaa.NotificationHubs.Models; // messages and results

builder.Services.AddVifaa()
    .AddNotificationHubsPush(options =>
    {
        options.ConnectionString = builder.Configuration["NotificationHubs:ConnectionString"];
        options.HubName = "contoso-app";
    });
```

To configure the Azure SDK client yourself, for a proxy for example, give it to Vifaa. Its retry settings then apply.

```csharp
builder.Services.AddVifaa()
    .AddNotificationHubsPush(factory: _ => new Microsoft.Azure.NotificationHubs.NotificationHubClient(connectionString, "contoso-app"));
```

Failed requests throw `AzureServiceException`. `StatusCode` is 0 when the hub could not be reached. When the hub rejects a request as malformed, the description it sent is left out, because it can quote the notification.

## Tags

Devices are registered with their tags by the Notification Hubs SDKs; this package only sends. A tag has up to 120 letters, numbers and the characters `_ @ # . : -`. `$InstallationId:{...}` and `$UserId:{...}` target one installation or one user. See [Routing and tag expressions](https://learn.microsoft.com/azure/notification-hubs/notification-hubs-tags-segment-push-message).

A client that holds a `Listen` key can register for any tag. If a tag stands for a user, register devices from your backend.

## Messages

`NotificationHubsFcmV1Message` takes the FCM v1 payload, with everything under `message`:

```csharp
var android = new NotificationHubsFcmV1Message(
    """{"message":{"notification":{"title":"Breaking news","body":"Match starts at 8"}}}""");
```

`NotificationHubsAppleMessage` takes the APNs payload and, optionally, APNs headers. Set `PushType` only if the hub uses token-based APNs authentication. A background notification is sent with the low priority that Apple requires.

```csharp
var apple = new NotificationHubsAppleMessage("""{"aps":{"alert":"Match starts at 8"}}""")
{
    PushType = NotificationHubsApplePushType.Alert,
    Priority = NotificationHubsApplePriority.Immediate,
    ExpiresOn = DateTimeOffset.UtcNow.AddHours(1),
    CollapseId = "match-42"
};

var silent = new NotificationHubsAppleMessage("""{"aps":{"content-available":1}}""")
{
    PushType = NotificationHubsApplePushType.Background
};
```

`NotificationHubsTemplateMessage` gives values to the templates that devices registered, so one send reaches every platform. Build the JSON of native payloads with a serializer, not by joining strings.

```csharp
var template = new NotificationHubsTemplateMessage(new Dictionary<string, string> { ["message"] = "Match starts at 8" });
```

[SendNotificationAsync](#sendnotificationasync), [SendNotificationToTagExpressionAsync](#sendnotificationtotagexpressionasync)

## SendNotificationAsync

Sends to every device with at least one of 1 to 20 tags. A native message reaches only its own platform, so send one for each.

```csharp
NotificationHubsPushResult result = await push.SendNotificationAsync(android, ["follows_RedSox", "follows_Cardinals"]);
await push.SendNotificationAsync(apple, ["follows_RedSox"]);
Console.WriteLine($"{result.TrackingId} {result.NotificationId}");
```

The result means the hub accepted the notification, not that a device received it. `NotificationId` is `null` outside the Standard tier.

A client that Vifaa creates never retries a send, because a repeated request could deliver the same notification twice. If a send fails with a timeout you cannot know whether the hub accepted it. An Azure SDK client that you supplied keeps its own retry settings.

## SendNotificationToTagExpressionAsync

Sends to the devices whose tags match an expression of `&&`, `||`, `!` and parentheses. It can use 20 tags with only `||`, 10 with `&&` and no `||`, and 6 otherwise. Vifaa counts a tag each time it appears.

```csharp
await push.SendNotificationToTagExpressionAsync(template, "(follows_RedSox || follows_Cardinals) && location_Boston");
```

Build expressions from tags you control. Text from a user that is joined into an expression can widen who receives it.
