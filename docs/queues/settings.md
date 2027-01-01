# Manage queue and service settings

This article shows how to set queue metadata and access policies, and how to read and change the settings of the Queue service.

## Prerequisites

- The `Vifaa.Queues` package, with `IQueueStorageClient` registered as shown in the [Azure Queue Storage overview](index.md). In the examples, `queues` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.Queues;        // IQueueStorageClient
using Vifaa.Queues.Models; // QueueMessageDetails
using Azure.Storage.Queues.Models; // QueueSignedIdentifier, QueueServiceProperties
using Azure.Storage.Sas;          // AccountSasPermissions, for account links
```

## Get queue metadata

`GetQueueMetadataAsync` reads the metadata of a queue.

```csharp
IDictionary<string, string> metadata = await queues.GetQueueMetadataAsync("orders");
```

## Set queue metadata

`SetQueueMetadataAsync` replaces the metadata of a queue.

```csharp
await queues.SetQueueMetadataAsync("orders", new Dictionary<string, string> { ["owner"] = "shop" });
```

## Get the access policy

`GetQueueAccessPolicyAsync` reads the stored access policies of a queue.

```csharp
foreach (QueueSignedIdentifier identifier in await queues.GetQueueAccessPolicyAsync("orders"))
    Console.WriteLine(identifier.Id);
```

## Set the access policy

`SetQueueAccessPolicyAsync` replaces the stored access policies, up to 5. Removing a policy cancels every link signed against it.

```csharp
await queues.SetQueueAccessPolicyAsync("orders", new[] {
    new QueueSignedIdentifier {
        Id = "add-only",
        AccessPolicy = new QueueAccessPolicy { PolicyExpiresOn = DateTimeOffset.UtcNow.AddDays(30), Permissions = "a" }
    }
});
```

## Get service settings

`GetServicePropertiesAsync` reads the Queue service settings: logging, metrics and CORS.

```csharp
QueueServiceProperties settings = await queues.GetServicePropertiesAsync();
```

## Set service settings

`SetServicePropertiesAsync` replaces the Queue service settings. Read them first and change what you need.

```csharp
settings.Logging.Delete = true;
await queues.SetServicePropertiesAsync(settings);
```

## Get replication statistics

`GetServiceStatisticsAsync` reads the replication status of the secondary region. It needs read-access geo-redundant storage.

```csharp
QueueServiceStatistics statistics = await queues.GetServiceStatisticsAsync();
Console.WriteLine($"{statistics.GeoReplication.Status} {statistics.GeoReplication.LastSyncedOn}");
```

## Next steps

- [Azure Queue Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IQueueStorageClient` in the API reference](xref:Vifaa.Queues.IQueueStorageClient)
