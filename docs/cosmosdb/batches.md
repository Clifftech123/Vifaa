# Run transactional batches

A batch runs up to 100 operations on one partition key, all or none. This article shows how.

## Prerequisites

- The `Vifaa.CosmosDB` package, with `ICosmosItemClient` registered as shown in the [Azure Cosmos DB overview](index.md). In the examples, `items` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.CosmosDB;        // ICosmosItemClient
using Vifaa.CosmosDB.Models; // CosmosItemQuery, CosmosItemPage
using Microsoft.Azure.Cosmos; // PatchOperation, TransactionalBatch
```

- This type, which the examples read and write:

```csharp
public sealed class Order
{
    public string Id { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "";
}
```

## Run a batch

`ExecuteBatchAsync` runs up to 100 operations on one partition key as one transaction: all succeed, or none. Returns one result per operation.

```csharp
IReadOnlyList<CosmosBatchOperationResult> results = await items.ExecuteBatchAsync("orders", "customer-7", batch => batch
    .CreateItem(new Order { Id = "44", CustomerId = "customer-7", Status = "open" })
    .PatchItem("42", new[] { PatchOperation.Set("/status", "merged") })
    .DeleteItem("43"));
```

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ICosmosItemClient` in the API reference](xref:Vifaa.CosmosDB.ICosmosItemClient)
