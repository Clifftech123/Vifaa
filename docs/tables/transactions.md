# Submit transactions

A transaction changes up to 100 entities of one partition, all or none. This article shows how to submit one.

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

## Submit a transaction

`SubmitTransactionAsync` applies several changes to one partition, all or nothing.

```csharp
var actions = new[]
{
    new TableStorageTransactionAction(TableStorageTransactionActionType.Add, new Customer { PartitionKey = "gh", RowKey = "3" }),
    new TableStorageTransactionAction(TableStorageTransactionActionType.Upsert, new Customer { PartitionKey = "gh", RowKey = "4" })
};
await tables.SubmitTransactionAsync("customers", actions);
```

## Next steps

- [Azure Table Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ITableStorageClient` in the API reference](xref:Vifaa.Tables.ITableStorageClient)
