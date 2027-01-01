# Register devices with installations

An installation describes one device: its push channel, tags and templates. This article shows how to create, read, change and delete installations from your backend.

## Prerequisites

- The `Vifaa.NotificationHubs` package, with `INotificationHubsInstallationClient` registered as shown in the [Azure Notification Hubs overview](index.md). In the examples, `installations` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.NotificationHubs;        // INotificationHubsInstallationClient
using Vifaa.NotificationHubs.Models;
```

## Set up the installation client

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

## Create or replace an installation

`SetInstallationAsync` creates or replaces the installation of one app on one device, with up to 60 tags and its templates.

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

## Get an installation

`GetInstallationAsync` reads an installation.

```csharp
NotificationHubsInstallation installation = await installations.GetInstallationAsync(installationId);
```

## Check that an installation exists

`InstallationExistsAsync` checks whether an installation exists.

```csharp
bool exists = await installations.InstallationExistsAsync(installationId);
```

## Add tags

`AddInstallationTagsAsync` adds tags, keeping the ones there.

```csharp
await installations.AddInstallationTagsAsync(installationId, new[] { "team:accra-hearts" });
```

## Remove a tag

`RemoveInstallationTagAsync` removes one tag.

```csharp
await installations.RemoveInstallationTagAsync(installationId, "team:accra-hearts");
```

## Update the push channel

`UpdateInstallationPushChannelAsync` replaces the push token after the platform gave the app a new one.

```csharp
await installations.UpdateInstallationPushChannelAsync(installationId, newToken);
```

## Set a template

`SetInstallationTemplateAsync` adds or replaces one template.

```csharp
await installations.SetInstallationTemplateAsync(installationId, "score",
    new NotificationHubsInstallationTemplate { Body = """{"aps":{"alert":"$(message)"}}""" });
```

## Remove a template

`RemoveInstallationTemplateAsync` removes one template.

```csharp
await installations.RemoveInstallationTemplateAsync(installationId, "score");
```

## Apply several changes

`PatchInstallationAsync` applies several changes in one request, as JSON Patch operations.

```csharp
await installations.PatchInstallationAsync(installationId, new[]
{
    new PartialUpdateOperation { Operation = UpdateOperationType.Replace, Path = "/userId", Value = newUserId },
    new PartialUpdateOperation { Operation = UpdateOperationType.Add, Path = "/tags", Value = "premium" }
});
```

## Delete an installation

`DeleteInstallationAsync` deletes an installation, such as when the user signs out.

```csharp
await installations.DeleteInstallationAsync(installationId);
```

## Next steps

- [Azure Notification Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`INotificationHubsInstallationClient` in the API reference](xref:Vifaa.NotificationHubs.INotificationHubsInstallationClient)
