# Vifaa Tables guide

One section per method of `ITableStorageClient`. In the examples, `tables` is that interface.

## Setup

```csharp
using Vifaa;
using Vifaa.Tables;        // ITableStorageClient, TableStorageFilter
using Vifaa.Tables.Models; // TableStorageEntity

builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddTableStorage();
```

Failed requests to Azure throw `AzureStorageException`, which carries the HTTP status and the Azure error code.

Table names are 3 to 63 letters and numbers, starting with a letter.

## Entities

Derive from `TableStorageEntity`, or implement `ITableStorageEntity`.

```csharp
public sealed class Customer : TableStorageEntity
{
    public string? Name { get; set; }
    public decimal Balance { get; set; }
}
```

Vifaa converts properties itself. `decimal`, `TimeSpan` and enums are stored as text, so no digits are lost, but a filter cannot compare `decimal` or `TimeSpan` by size; smaller number types are widened. A type Table Storage cannot hold throws `ArgumentException`; mark the property `[IgnoreDataMember]` to leave it out. A `DateTime` must have a time zone. A stored value that does not fit its property throws rather than being skipped.

[CreateTableIfNotExistsAsync](#createtableifnotexistsasync), [GetTablesAsync](#gettablesasync), [TableExistsAsync](#tableexistsasync), [DeleteTableAsync](#deletetableasync), [AddEntityAsync](#addentityasync), [UpsertEntityAsync](#upsertentityasync), [GetEntityAsync](#getentityasync), [GetEntityIfExistsAsync](#getentityifexistsasync), [UpdateEntityAsync](#updateentityasync), [DeleteEntityAsync](#deleteentityasync), [QueryEntitiesAsync](#queryentitiesasync), [GetPartitionEntitiesAsync](#getpartitionentitiesasync), [SubmitTransactionAsync](#submittransactionasync)

## CreateTableIfNotExistsAsync

Creates a table. Returns `false` if it already exists.

```csharp
bool created = await tables.CreateTableIfNotExistsAsync("customers");
```

## GetTablesAsync

Lists table names.

```csharp
await foreach (string name in tables.GetTablesAsync())
    Console.WriteLine(name);
```

## TableExistsAsync

Checks whether a table exists.

```csharp
bool exists = await tables.TableExistsAsync("customers");
```

## DeleteTableAsync

Deletes a table and its entities.

```csharp
bool deleted = await tables.DeleteTableAsync("oldcustomers");
```

## AddEntityAsync

Adds a new entity. It fails if the keys are taken.

```csharp
await tables.AddEntityAsync("customers", new Customer { PartitionKey = "gh", RowKey = "1", Name = "Ama", Balance = 12.34m });
```

## UpsertEntityAsync

Adds or replaces, whatever version is stored.

```csharp
await tables.UpsertEntityAsync("customers", new Customer { PartitionKey = "gh", RowKey = "2", Name = "Kofi" });
```

## GetEntityAsync

Reads one entity. It throws if there is none.

```csharp
Customer customer = await tables.GetEntityAsync<Customer>("customers", "gh", "1");
```

## GetEntityIfExistsAsync

Reads one entity, or returns `null`.

```csharp
Customer? customer = await tables.GetEntityIfExistsAsync<Customer>("customers", "gh", "1");
```

## UpdateEntityAsync

Merges changes into the stored entity. It fails with status 412 if someone else changed it since you read it. A property that is `null` is left as it was; to remove a value, use `UpsertEntityAsync`, which replaces the whole entity.

```csharp
Customer customer = await tables.GetEntityAsync<Customer>("customers", "gh", "1");
customer.Balance += 5;
await tables.UpdateEntityAsync("customers", customer);

// Overwrite whatever is there:
await tables.UpdateEntityAsync("customers", customer, "*");
```

## DeleteEntityAsync

Deletes an entity. Returns `false` if there was none.

```csharp
bool deleted = await tables.DeleteEntityAsync("customers", "gh", "2");
```

## QueryEntitiesAsync

Streams the entities that match a filter. Always build filters with `TableStorageFilter.Create`, which quotes the values.

```csharp
string name = "Ama";
string filter = TableStorageFilter.Create($"Name eq {name}");
await foreach (Customer customer in tables.QueryEntitiesAsync<Customer>("customers", filter))
    Console.WriteLine(customer.RowKey);
```

## GetPartitionEntitiesAsync

Streams one partition.

```csharp
await foreach (Customer customer in tables.GetPartitionEntitiesAsync<Customer>("customers", "gh"))
    Console.WriteLine(customer.Name);
```

## SubmitTransactionAsync

Applies several changes to one partition, all or nothing.

```csharp
var actions = new[]
{
    new TableStorageTransactionAction(TableStorageTransactionActionType.Add, new Customer { PartitionKey = "gh", RowKey = "3" }),
    new TableStorageTransactionAction(TableStorageTransactionActionType.Upsert, new Customer { PartitionKey = "gh", RowKey = "4" })
};
await tables.SubmitTransactionAsync("customers", actions);
```
