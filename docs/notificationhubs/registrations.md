# Registrations and jobs

Registrations are the older way to register devices, with the SDK's registration types. Jobs import or export registrations in bulk. This article shows how to manage both.

## Prerequisites

- The `Vifaa.NotificationHubs` package, with `INotificationHubsInstallationClient` registered as shown in the [Azure Notification Hubs overview](index.md). In the examples, `installations` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.NotificationHubs;        // INotificationHubsInstallationClient
using Vifaa.NotificationHubs.Models;
```

## Create or replace a registration

`SetRegistrationAsync` creates or replaces a registration. Without an id, the hub gives it one.

```csharp
FcmV1RegistrationDescription registration = await installations.SetRegistrationAsync(
    new FcmV1RegistrationDescription(pushToken, new[] { "sports" }));
```

## Get a registration

`GetRegistrationAsync` reads a registration.

```csharp
RegistrationDescription registration = await installations.GetRegistrationAsync(registrationId);
```

## Check that a registration exists

`RegistrationExistsAsync` checks whether a registration exists.

```csharp
bool exists = await installations.RegistrationExistsAsync(registrationId);
```

## List registrations

`GetRegistrationsAsync` lists every registration, page by page.

```csharp
await foreach (RegistrationDescription each in installations.GetRegistrationsAsync())
    Console.WriteLine($"{each.RegistrationId} {string.Join(",", each.Tags ?? new HashSet<string>())}");
```

## List registrations by tag

`GetRegistrationsByTagAsync` lists the registrations with a tag.

```csharp
await foreach (RegistrationDescription each in installations.GetRegistrationsByTagAsync("sports"))
    Console.WriteLine(each.RegistrationId);
```

## List registrations by channel

`GetRegistrationsByChannelAsync` lists the registrations of one device token.

```csharp
await foreach (RegistrationDescription each in installations.GetRegistrationsByChannelAsync(pushToken))
    Console.WriteLine(each.RegistrationId);
```

## Delete a registration

`DeleteRegistrationAsync` deletes a registration. It does nothing if there is none.

```csharp
await installations.DeleteRegistrationAsync(registrationId);
```

## Delete the registrations of a channel

`DeleteRegistrationsByChannelAsync` deletes every registration of a device token, such as one the feedback container lists.

```csharp
await installations.DeleteRegistrationsByChannelAsync(rejectedToken);
```

## Submit an import or export job

`SubmitJobAsync` starts exporting every registration to Blob Storage, or importing registrations from a file there. Give a writable SAS address of the output container. Standard tier only, and never retried, so one call starts one job.

```csharp
NotificationHubJob job = await installations.SubmitJobAsync(new NotificationHubJob
{
    JobType = NotificationHubJobType.ExportRegistrations,
    OutputContainerUri = outputContainerSasUri
});
```

## Get a job

`GetJobAsync` reads the progress of a job.

```csharp
NotificationHubJob progress = await installations.GetJobAsync(job.JobId);
Console.WriteLine($"{progress.Status} {progress.Progress}%");
```

## List jobs

`GetJobsAsync` lists the jobs of the hub.

```csharp
foreach (NotificationHubJob each in await installations.GetJobsAsync())
    Console.WriteLine($"{each.JobId} {each.JobType} {each.Status}");
```

## Next steps

- [Azure Notification Hubs overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`INotificationHubsInstallationClient` in the API reference](xref:Vifaa.NotificationHubs.INotificationHubsInstallationClient)
