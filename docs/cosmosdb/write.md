# Create, update and delete items

This article shows how to create, upsert, replace, patch and delete items, with optimistic concurrency.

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

## Create an item

`CreateItemAsync` creates an item. Throws with status 409 if one with the same id and partition key exists. The partition key is read from the item when you leave it out.

```csharp
CosmosItemResult<Order> created = await items.CreateItemAsync("orders",
    new Order { Id = "42", CustomerId = "customer-7", Status = "open" });
Console.WriteLine($"{created.ETag} cost {created.RequestCharge} RU");
```

## Create or replace an item

`UpsertItemAsync` creates an item, or replaces it. With an ETag, it replaces only if nobody changed it since you read it, else throws with status 412.

```csharp
await items.UpsertItemAsync("orders", order, ifMatchETag: created.ETag);
```

## Replace an item

`ReplaceItemAsync` replaces an item that exists. Throws with status 404 if there is none.

```csharp
order.Status = "shipped";
await items.ReplaceItemAsync("orders", "42", order, "customer-7", ifMatchETag: created.ETag);
```

## Patch an item

`PatchItemAsync` changes some properties in the service, without sending the whole item. Up to 10 operations; a filter makes the patch conditional.

```csharp
await items.PatchItemAsync<Order>("orders", "42", "customer-7",
    new[] { PatchOperation.Set("/status", "shipped"), PatchOperation.Increment("/version", 1) },
    filterPredicate: "FROM c WHERE c.status = 'paid'");
```

## Delete an item

`DeleteItemAsync` deletes an item. Returns `false` if it was not there.

```csharp
bool deleted = await items.DeleteItemAsync("orders", "42", "customer-7");
```

## Delete every item of a partition

`DeleteAllItemsByPartitionKeyAsync` deletes every item of one partition key. The service deletes them in the background, using spare throughput.

```csharp
await items.DeleteAllItemsByPartitionKeyAsync("orders", "customer-7");
```

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ICosmosItemClient` in the API reference](xref:Vifaa.CosmosDB.ICosmosItemClient)
