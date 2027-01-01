# Send push notifications

This article shows how to write notifications for each platform, and send them to tags, tag expressions, every device or single device tokens.

## Prerequisites

- The `Vifaa.NotificationHubs` package, with `INotificationHubsPushClient` registered as shown in the [Azure Notification Hubs overview](index.md). In the examples, `push` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.NotificationHubs;        // INotificationHubsPushClient
using Vifaa.NotificationHubs.Models; // messages and results
```

## Write a notification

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

`NotificationHubsWindowsMessage` takes a WNS toast, tile or badge XML payload. Set `isRaw` to send a raw notification, which the app handles itself. `NotificationHubsBaiduMessage` takes a Baidu Cloud Push payload.

```csharp
var toast = new NotificationHubsWindowsMessage("<toast><visual><binding template=\"ToastGeneric\"><text>Match starts at 8</text></binding></visual></toast>");
var raw = new NotificationHubsWindowsMessage("""{"matchId":42}""", isRaw: true);
```

**Installations and registrations:** see [Registering devices](installations.md#set-up-the-installation-client).

## Target devices with tags

Devices are registered with their tags by `INotificationHubsInstallationClient` from your backend, or by the Notification Hubs SDKs on the devices. A tag has up to 120 letters, numbers and the characters `_ @ # . : -`. `$InstallationId:{...}` and `$UserId:{...}` target one installation or one user. See [Routing and tag expressions](https://learn.microsoft.com/azure/notification-hubs/notification-hubs-tags-segment-push-message).

A client that holds a `Listen` key can register for any tag. If a tag stands for a user, register devices from your backend.

## Send to a tag

`SendNotificationAsync` sends to every device with at least one of 1 to 20 tags. A native message reaches only its own platform, so send one for each.

```csharp
NotificationHubsPushResult result = await push.SendNotificationAsync(android, ["follows_RedSox", "follows_Cardinals"]);
await push.SendNotificationAsync(apple, ["follows_RedSox"]);
Console.WriteLine($"{result.TrackingId} {result.NotificationId}");
```

The result means the hub accepted the notification, not that a device received it. `NotificationId` is `null` outside the Standard tier.

A client that Vifaa creates never retries a send, because a repeated request could deliver the same notification twice. If a send fails with a timeout you cannot know whether the hub accepted it. An Azure SDK client that you supplied keeps its own retry settings.

## Send to a tag expression

`SendNotificationToTagExpressionAsync` sends to the devices whose tags match an expression of `&&`, `||`, `!` and parentheses. It can use 20 tags with only `||`, 10 with `&&` and no `||`, and 6 otherwise. Vifaa counts a tag each time it appears.

```csharp
await push.SendNotificationToTagExpressionAsync(template, "(follows_RedSox || follows_Cardinals) && location_Boston");
```

Build expressions from tags you control. Text from a user that is joined into an expression can widen who receives it.

## Send to every device

`SendNotificationToAllAsync` sends to every device of the hub. A native message reaches only the devices of its platform.

```csharp
NotificationHubsPushResult result = await push.SendNotificationToAllAsync(android);
```

## Send to device tokens

`SendDirectNotificationAsync` sends straight to device tokens, without installations or tags, such as for a test device. All handles must be of the message's platform; up to 1,000, and more than one needs the Standard tier.

```csharp
await push.SendDirectNotificationAsync(apple, new[] { deviceToken });
```

## Next steps

- [Azure Notification Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`INotificationHubsPushClient` in the API reference](xref:Vifaa.NotificationHubs.INotificationHubsPushClient)
