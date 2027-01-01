# Schedule notifications and read outcomes

This article shows how to schedule a notification for later, cancel it, and read what happened to a notification that was sent.

## Prerequisites

- The `Vifaa.NotificationHubs` package, with `INotificationHubsPushClient` registered as shown in the [Azure Notification Hubs overview](index.md). In the examples, `push` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.NotificationHubs;        // INotificationHubsPushClient
using Vifaa.NotificationHubs.Models; // messages and results
```

## Schedule a notification

`ScheduleNotificationAsync` has the hub send a notification later, to every device or to a tag expression. It needs the Standard tier, and is sent within minutes of the time.

```csharp
NotificationHubsScheduledNotification scheduled = await push.ScheduleNotificationAsync(
    template, DateTimeOffset.UtcNow.AddHours(2), tagExpression: "sports && !muted");
```

## Cancel a scheduled notification

`CancelScheduledNotificationAsync` cancels a scheduled notification that has not been sent.

```csharp
await push.CancelScheduledNotificationAsync(scheduled.ScheduledNotificationId);
```

## Read the outcome

`GetNotificationOutcomeAsync` reads what happened to a sent notification: its state and, per platform, how many deliveries ended each way. Standard tier only; kept for 30 minutes after it is final.

```csharp
NotificationHubsNotificationOutcome outcome = await push.GetNotificationOutcomeAsync(result.NotificationId!);
foreach (var (platform, counts) in outcome.Outcomes)
    Console.WriteLine($"{platform}: {string.Join(", ", counts.Select(count => $"{count.Key}={count.Value}"))}");
```

## Get platform feedback

`GetFeedbackContainerUriAsync` returns a read-only address of the Blob container where the hub lists the devices that push services rejected, so you can remove them. Standard tier only.

```csharp
Uri feedback = await push.GetFeedbackContainerUriAsync();
```

## Next steps

- [Azure Notification Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`INotificationHubsPushClient` in the API reference](xref:Vifaa.NotificationHubs.INotificationHubsPushClient)
