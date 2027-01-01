# Query entities

This article shows how to read the entities of a partition, and how to query with a filter and choose the properties to read.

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

## Read a partition

`GetPartitionEntitiesAsync` streams one partition.

```csharp
await foreach (Customer customer in tables.GetPartitionEntitiesAsync<Customer>("customers", "gh"))
    Console.WriteLine(customer.Name);
```

## Query with a filter

`QueryEntitiesAsync` streams the entities that match a filter. Always build filters with `TableStorageFilter.Create`, which quotes the values.

```csharp
string name = "Ama";
string filter = TableStorageFilter.Create($"Name eq {name}");
await foreach (Customer customer in tables.QueryEntitiesAsync<Customer>("customers", filter))
    Console.WriteLine(customer.RowKey);
```

Pass `select` to read only some properties, which makes the response smaller. The others keep their default values.

```csharp
await foreach (Customer customer in tables.QueryEntitiesAsync<Customer>("customers", filter, select: new[] { "Name" }))
    Console.WriteLine(customer.Name);
```

## Next steps

- [Azure Table Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ITableStorageClient` in the API reference](xref:Vifaa.Tables.ITableStorageClient)
