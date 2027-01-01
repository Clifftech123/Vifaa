# Azure Notification Hubs for .NET with Vifaa

`Vifaa.NotificationHubs` gives your application two injectable clients for Azure Notification Hubs. `INotificationHubsPushClient` sends FCM v1, APNs, WNS, Baidu and template notifications to tags, everyone or device tokens, schedules them and reads their outcome. `INotificationHubsInstallationClient` registers devices from your backend. You don't need to install `Microsoft.Azure.NotificationHubs` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/notificationhubs/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.NotificationHubs.INotificationHubsPushClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.NotificationHubs) | [Package](https://www.nuget.org/packages/Vifaa.NotificationHubs)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.NotificationHubs
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure Notification Hubs namespace and hub](https://learn.microsoft.com/azure/notification-hubs/create-notification-hub-portal), set up with the credentials of each push platform you use.

### Register the client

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

To register devices from your backend, register the installation client with a policy that has the **Manage** right:

```csharp
builder.Services.AddVifaa()
    .AddNotificationHubsInstallations(options =>
    {
        options.ConnectionString = builder.Configuration["NotificationHubs:ManageConnectionString"];
        options.HubName = "contoso-app";
    });
```

Notification Hubs connects with a connection string of a hub access policy; it doesn't use a managed identity. Sending needs the **Send** right. Keep the connection string out of source control.

## Key concepts

- **Hubs and platforms.** A hub sends through each push platform it has credentials for: Firebase (FCM v1), Apple (APNs), Windows (WNS) and Baidu.
- **Installations.** Each device has an installation with its push channel and tags. Your backend keeps them, from the token the app sends it.
- **Tags.** Send to a tag, or to an expression such as `sports && !football`, to reach the devices that have those tags.
- **Sent once.** A send is not retried, so a notification is never delivered twice.

## Examples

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

## Troubleshooting

Failed requests throw `AzureServiceException`, in the `Vifaa` namespace.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Send push notifications](https://clifftech123.github.io/Vifaa/docs/notificationhubs/send.html)
- [Schedule notifications and read outcomes](https://clifftech123.github.io/Vifaa/docs/notificationhubs/schedule.html)
- [Register devices with installations](https://clifftech123.github.io/Vifaa/docs/notificationhubs/installations.html)
- [Registrations and jobs](https://clifftech123.github.io/Vifaa/docs/notificationhubs/registrations.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/notificationhubs/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
