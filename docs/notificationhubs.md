# Vifaa Notification Hubs guide

One section per method of `INotificationHubsPushClient` and `INotificationHubsInstallationClient`. In the examples, `push` and `installations` are those interfaces.

## Permissions and costs

The application signs in with the connection string of an **access policy of the hub**; a policy of the namespace cannot send. Create a policy with only the **Send** right for sending, and one with the **Manage** right for the installation client, which registers devices. `DefaultFullSharedAccessSignature` also works, but it can manage the hub too. Never put a connection string that can send into a client application.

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

Devices are registered with their tags by `INotificationHubsInstallationClient` from your backend, or by the Notification Hubs SDKs on the devices. A tag has up to 120 letters, numbers and the characters `_ @ # . : -`. `$InstallationId:{...}` and `$UserId:{...}` target one installation or one user. See [Routing and tag expressions](https://learn.microsoft.com/azure/notification-hubs/notification-hubs-tags-segment-push-message).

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

`NotificationHubsWindowsMessage` takes a WNS toast, tile or badge XML payload. Set `isRaw` to send a raw notification, which the app handles itself. `NotificationHubsBaiduMessage` takes a Baidu Cloud Push payload.

```csharp
var toast = new NotificationHubsWindowsMessage("<toast><visual><binding template=\"ToastGeneric\"><text>Match starts at 8</text></binding></visual></toast>");
var raw = new NotificationHubsWindowsMessage("""{"matchId":42}""", isRaw: true);
```

[SendNotificationAsync](#sendnotificationasync), [SendNotificationToTagExpressionAsync](#sendnotificationtotagexpressionasync), [SendNotificationToAllAsync](#sendnotificationtoallasync), [SendDirectNotificationAsync](#senddirectnotificationasync), [ScheduleNotificationAsync](#schedulenotificationasync), [CancelScheduledNotificationAsync](#cancelschedulednotificationasync), [GetNotificationOutcomeAsync](#getnotificationoutcomeasync), [GetFeedbackContainerUriAsync](#getfeedbackcontaineruriasync)

**Installations and registrations:** see [Registering devices](#registering-devices).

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

## SendNotificationToAllAsync

Sends to every device of the hub. A native message reaches only the devices of its platform.

```csharp
NotificationHubsPushResult result = await push.SendNotificationToAllAsync(android);
```

## SendDirectNotificationAsync

Sends straight to device tokens, without installations or tags, such as for a test device. All handles must be of the message's platform; up to 1,000, and more than one needs the Standard tier.

```csharp
await push.SendDirectNotificationAsync(apple, new[] { deviceToken });
```

## ScheduleNotificationAsync

Has the hub send a notification later, to every device or to a tag expression. It needs the Standard tier, and is sent within minutes of the time.

```csharp
NotificationHubsScheduledNotification scheduled = await push.ScheduleNotificationAsync(
    template, DateTimeOffset.UtcNow.AddHours(2), tagExpression: "sports && !muted");
```

## CancelScheduledNotificationAsync

Cancels a scheduled notification that has not been sent.

```csharp
await push.CancelScheduledNotificationAsync(scheduled.ScheduledNotificationId);
```

## GetNotificationOutcomeAsync

Reads what happened to a sent notification: its state and, per platform, how many deliveries ended each way. Standard tier only; kept for 30 minutes after it is final.

```csharp
NotificationHubsNotificationOutcome outcome = await push.GetNotificationOutcomeAsync(result.NotificationId!);
foreach (var (platform, counts) in outcome.Outcomes)
    Console.WriteLine($"{platform}: {string.Join(", ", counts.Select(count => $"{count.Key}={count.Value}"))}");
```

## GetFeedbackContainerUriAsync

Returns a read-only address of the Blob container where the hub lists the devices that push services rejected, so you can remove them. Standard tier only.

```csharp
Uri feedback = await push.GetFeedbackContainerUriAsync();
```

## Registering devices

`INotificationHubsInstallationClient` registers devices from your backend, which Microsoft recommends over registering from the device: the app sends its push token to your API, and the API keeps the tags. It needs a policy with the **Manage** right. Installations are the recommended model; registrations are the older one, with the SDK's `RegistrationDescription` types.

```csharp
using Microsoft.Azure.NotificationHubs; // RegistrationDescription, NotificationHubJob, PartialUpdateOperation

builder.Services.AddVifaa()
    .AddNotificationHubsInstallations(options =>
    {
        options.ConnectionString = builder.Configuration["NotificationHubs:ManageConnectionString"];
        options.HubName = "contoso-app";
    });
```

A change to an installation can take a few seconds to reach sends.

[SetInstallationAsync](#setinstallationasync), [GetInstallationAsync](#getinstallationasync), [InstallationExistsAsync](#installationexistsasync), [DeleteInstallationAsync](#deleteinstallationasync), [AddInstallationTagsAsync](#addinstallationtagsasync), [RemoveInstallationTagAsync](#removeinstallationtagasync), [UpdateInstallationPushChannelAsync](#updateinstallationpushchannelasync), [SetInstallationTemplateAsync](#setinstallationtemplateasync), [RemoveInstallationTemplateAsync](#removeinstallationtemplateasync), [PatchInstallationAsync](#patchinstallationasync)

**Registrations and jobs:** [SetRegistrationAsync](#setregistrationasync), [GetRegistrationAsync](#getregistrationasync), [RegistrationExistsAsync](#registrationexistsasync), [GetRegistrationsAsync](#getregistrationsasync), [GetRegistrationsByTagAsync](#getregistrationsbytagasync), [GetRegistrationsByChannelAsync](#getregistrationsbychannelasync), [DeleteRegistrationAsync](#deleteregistrationasync), [DeleteRegistrationsByChannelAsync](#deleteregistrationsbychannelasync), [SubmitJobAsync](#submitjobasync), [GetJobAsync](#getjobasync), [GetJobsAsync](#getjobsasync)

## SetInstallationAsync

Creates or replaces the installation of one app on one device, with up to 60 tags and its templates.

```csharp
await installations.SetInstallationAsync(new NotificationHubsInstallation
{
    InstallationId = request.InstallationId,
    Platform = NotificationHubsPlatform.FcmV1,
    PushChannel = request.PushToken,
    UserId = user.Id,
    Tags = { "sports", "lang:en" },
    Templates = { ["score"] = new NotificationHubsInstallationTemplate { Body = """{"message":{"notification":{"body":"$(message)"}}}""" } }
});
```

## GetInstallationAsync

Reads an installation.

```csharp
NotificationHubsInstallation installation = await installations.GetInstallationAsync(installationId);
```

## InstallationExistsAsync

Checks whether an installation exists.

```csharp
bool exists = await installations.InstallationExistsAsync(installationId);
```

## DeleteInstallationAsync

Deletes an installation, such as when the user signs out.

```csharp
await installations.DeleteInstallationAsync(installationId);
```

## AddInstallationTagsAsync

Adds tags, keeping the ones there.

```csharp
await installations.AddInstallationTagsAsync(installationId, new[] { "team:accra-hearts" });
```

## RemoveInstallationTagAsync

Removes one tag.

```csharp
await installations.RemoveInstallationTagAsync(installationId, "team:accra-hearts");
```

## UpdateInstallationPushChannelAsync

Replaces the push token after the platform gave the app a new one.

```csharp
await installations.UpdateInstallationPushChannelAsync(installationId, newToken);
```

## SetInstallationTemplateAsync

Adds or replaces one template.

```csharp
await installations.SetInstallationTemplateAsync(installationId, "score",
    new NotificationHubsInstallationTemplate { Body = """{"aps":{"alert":"$(message)"}}""" });
```

## RemoveInstallationTemplateAsync

Removes one template.

```csharp
await installations.RemoveInstallationTemplateAsync(installationId, "score");
```

## PatchInstallationAsync

Applies several changes in one request, as JSON Patch operations.

```csharp
await installations.PatchInstallationAsync(installationId, new[]
{
    new PartialUpdateOperation { Operation = UpdateOperationType.Replace, Path = "/userId", Value = newUserId },
    new PartialUpdateOperation { Operation = UpdateOperationType.Add, Path = "/tags", Value = "premium" }
});
```

## SetRegistrationAsync

Creates or replaces a registration. Without an id, the hub gives it one.

```csharp
FcmV1RegistrationDescription registration = await installations.SetRegistrationAsync(
    new FcmV1RegistrationDescription(pushToken, new[] { "sports" }));
```

## GetRegistrationAsync

Reads a registration.

```csharp
RegistrationDescription registration = await installations.GetRegistrationAsync(registrationId);
```

## RegistrationExistsAsync

Checks whether a registration exists.

```csharp
bool exists = await installations.RegistrationExistsAsync(registrationId);
```

## GetRegistrationsAsync

Lists every registration, page by page.

```csharp
await foreach (RegistrationDescription each in installations.GetRegistrationsAsync())
    Console.WriteLine($"{each.RegistrationId} {string.Join(",", each.Tags ?? new HashSet<string>())}");
```

## GetRegistrationsByTagAsync

Lists the registrations with a tag.

```csharp
await foreach (RegistrationDescription each in installations.GetRegistrationsByTagAsync("sports"))
    Console.WriteLine(each.RegistrationId);
```

## GetRegistrationsByChannelAsync

Lists the registrations of one device token.

```csharp
await foreach (RegistrationDescription each in installations.GetRegistrationsByChannelAsync(pushToken))
    Console.WriteLine(each.RegistrationId);
```

## DeleteRegistrationAsync

Deletes a registration. It does nothing if there is none.

```csharp
await installations.DeleteRegistrationAsync(registrationId);
```

## DeleteRegistrationsByChannelAsync

Deletes every registration of a device token, such as one the feedback container lists.

```csharp
await installations.DeleteRegistrationsByChannelAsync(rejectedToken);
```

## SubmitJobAsync

Starts exporting every registration to Blob Storage, or importing registrations from a file there. Give a writable SAS address of the output container. Standard tier only, and never retried, so one call starts one job.

```csharp
NotificationHubJob job = await installations.SubmitJobAsync(new NotificationHubJob
{
    JobType = NotificationHubJobType.ExportRegistrations,
    OutputContainerUri = outputContainerSasUri
});
```

## GetJobAsync

Reads the progress of a job.

```csharp
NotificationHubJob progress = await installations.GetJobAsync(job.JobId);
Console.WriteLine($"{progress.Status} {progress.Progress}%");
```

## GetJobsAsync

Lists the jobs of the hub.

```csharp
foreach (NotificationHubJob each in await installations.GetJobsAsync())
    Console.WriteLine($"{each.JobId} {each.JobType} {each.Status}");
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating namespaces and hubs, and setting platform credentials | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.NotificationHubs`. |
| The retired legacy FCM, MPNS and ADM platforms | Microsoft no longer delivers to them. |
| Browser (Web Push) notifications | Still in preview. |

