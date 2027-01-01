# Add, read, update and delete entities

An entity is a row, found by its partition key and row key. This article shows how to define entities, write and read them, with optimistic concurrency.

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

## Define an entity

Derive from `TableStorageEntity`, or implement `ITableStorageEntity`.

```csharp
public sealed class Customer : TableStorageEntity
{
    public string? Name { get; set; }
    public decimal Balance { get; set; }
}
```

Vifaa converts properties itself. `decimal`, `TimeSpan` and enums are stored as text, so no digits are lost, but a filter cannot compare `decimal` or `TimeSpan` by size; smaller number types are widened. A type Table Storage cannot hold throws `ArgumentException`; mark the property `[IgnoreDataMember]` to leave it out. A `DateTime` must have a time zone. A stored value that does not fit its property throws rather than being skipped.

## Add an entity

`AddEntityAsync` adds a new entity. It fails if the keys are taken.

```csharp
await tables.AddEntityAsync("customers", new Customer { PartitionKey = "gh", RowKey = "1", Name = "Ama", Balance = 12.34m });
```

## Get an entity

`GetEntityAsync` reads one entity. It throws if there is none.

```csharp
Customer customer = await tables.GetEntityAsync<Customer>("customers", "gh", "1");
```

## Get an entity if it exists

`GetEntityIfExistsAsync` reads one entity, or returns `null`.

```csharp
Customer? customer = await tables.GetEntityIfExistsAsync<Customer>("customers", "gh", "1");
```

## Update an entity

`UpdateEntityAsync` merges changes into the stored entity. It fails with status 412 if someone else changed it since you read it. A property that is `null` is left as it was; to remove a value, use `UpsertEntityAsync`, which replaces the whole entity.

```csharp
Customer customer = await tables.GetEntityAsync<Customer>("customers", "gh", "1");
customer.Balance += 5;
await tables.UpdateEntityAsync("customers", customer);

// Overwrite whatever is there:
await tables.UpdateEntityAsync("customers", customer, "*");
```

## Add or replace an entity

`UpsertEntityAsync` adds or replaces, whatever version is stored.

```csharp
await tables.UpsertEntityAsync("customers", new Customer { PartitionKey = "gh", RowKey = "2", Name = "Kofi" });
```

## Delete an entity

`DeleteEntityAsync` deletes an entity. Returns `false` if there was none.

```csharp
bool deleted = await tables.DeleteEntityAsync("customers", "gh", "2");
```

## Next steps

- [Azure Table Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ITableStorageClient` in the API reference](xref:Vifaa.Tables.ITableStorageClient)
