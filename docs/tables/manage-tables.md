# Manage tables

This article shows how to create, list, check and delete tables.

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

## Create a table

`CreateTableIfNotExistsAsync` creates a table. Returns `false` if it already exists.

```csharp
bool created = await tables.CreateTableIfNotExistsAsync("customers");
```

## Check that a table exists

`TableExistsAsync` checks whether a table exists.

```csharp
bool exists = await tables.TableExistsAsync("customers");
```

## List tables

`GetTablesAsync` lists table names.

```csharp
await foreach (string name in tables.GetTablesAsync())
    Console.WriteLine(name);
```

## Delete a table

`DeleteTableAsync` deletes a table and its entities.

```csharp
bool deleted = await tables.DeleteTableAsync("oldcustomers");
```

## Next steps

- [Azure Table Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ITableStorageClient` in the API reference](xref:Vifaa.Tables.ITableStorageClient)
