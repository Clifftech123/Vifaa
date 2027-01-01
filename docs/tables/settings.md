# Manage table and service settings

This article shows how to set table access policies, and how to read and change the settings of the Table service.

## Prerequisites

- The `Vifaa.Tables` package, with `ITableStorageClient` registered as shown in the [Azure Table Storage overview](index.md). In the examples, `tables` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.Tables;        // ITableStorageClient, TableStorageFilter
using Vifaa.Tables.Models; // TableStorageEntity
using Azure.Data.Tables.Models; // TableSignedIdentifier, TableServiceProperties
using Azure.Data.Tables.Sas;        // TableAccountSasPermissions, for account links
```

## Get the access policy

`GetTableAccessPolicyAsync` reads the stored access policies of a table.

```csharp
foreach (TableSignedIdentifier identifier in await tables.GetTableAccessPolicyAsync("customers"))
    Console.WriteLine(identifier.Id);
```

## Set the access policy

`SetTableAccessPolicyAsync` replaces the stored access policies, up to 5.

```csharp
await tables.SetTableAccessPolicyAsync("customers", new[] {
    new TableSignedIdentifier("read-only", new TableAccessPolicy(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(30), "r"))
});
```

## Get service settings

`GetServicePropertiesAsync` reads the Table service settings: logging, metrics and CORS.

```csharp
TableServiceProperties settings = await tables.GetServicePropertiesAsync();
```

## Set service settings

`SetServicePropertiesAsync` replaces the Table service settings. Read them first and change what you need.

```csharp
settings.Logging.Read = true;
await tables.SetServicePropertiesAsync(settings);
```

## Get replication statistics

`GetServiceStatisticsAsync` reads the replication status of the secondary region. It needs read-access geo-redundant storage.

```csharp
TableServiceStatistics statistics = await tables.GetServiceStatisticsAsync();
```

## Next steps

- [Azure Table Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ITableStorageClient` in the API reference](xref:Vifaa.Tables.ITableStorageClient)
