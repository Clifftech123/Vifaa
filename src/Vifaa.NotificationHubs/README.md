# Vifaa.NotificationHubs

Send push notifications and register devices with Azure Notification Hubs. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.NotificationHubs
```

## Register

```csharp
using Vifaa;
using Vifaa.NotificationHubs;        // INotificationHubsPushClient
using Vifaa.NotificationHubs.Models; // NotificationHubsFcmV1Message

builder.Services.AddVifaa()
    .AddNotificationHubsPush(options =>
    {
        options.ConnectionString = builder.Configuration["NotificationHubs:ConnectionString"];
        options.HubName = "contoso-app";
    });
```

## Use

```csharp
using Vifaa.NotificationHubs;
using Vifaa.NotificationHubs.Models;

public sealed class ScoreAlerts(INotificationHubsPushClient push)
{
    public async Task NotifyFansAsync(CancellationToken cancellationToken)
    {
        var android = new NotificationHubsFcmV1Message(
            """{"message":{"notification":{"title":"Goal","body":"1-0"}}}""");
        await push.SendNotificationAsync(android, ["follows_RedSox"], cancellationToken);
    }
}
```

## What you can do

- Send FCM v1, APNs, WNS, Baidu and template notifications
- Target everyone, up to 20 tags, a tag expression or device tokens, now or at a scheduled time
- Read what happened to a notification, and where rejected devices are listed
- Register devices from your backend as installations, with tags and templates
- Manage the older registrations, and export or import them in bulk

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/notificationhubs.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/notificationhubs.md#permissions-and-costs) for the access policy the application needs and how the service is billed.

## Errors

Failed requests throw `AzureServiceException`, in the `Vifaa` namespace.

## Connecting

Set `ConnectionString` and `HubName`. The Notification Hubs SDK signs in with the key of an access policy; use one with only the `Send` right. A configured Azure SDK `NotificationHubClient` also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
