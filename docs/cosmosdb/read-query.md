# Read and query items

This article shows how to read an item by its ID and partition key, read many at once, and query items page by page.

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

## Get an item

`GetItemAsync` reads one item. It throws if there is none.

```csharp
Order order = await items.GetItemAsync<Order>("orders", "42", partitionKey: "customer-7");
```

## Get an item if it exists

`GetItemIfExistsAsync` reads one item, or returns `null`.

```csharp
Order? order = await items.GetItemIfExistsAsync<Order>("orders", "42", "customer-7");
```

## Get several items

`GetItemsAsync` reads many items by id and partition key in one call, cheaper than a query. Missing items are left out.

```csharp
IReadOnlyList<Order> found = await items.GetItemsAsync<Order>("orders",
    new[] { ("42", (CosmosPartitionKey)"customer-7"), ("43", (CosmosPartitionKey)"customer-7") });
```

## Query items

`QueryItemsAsync` streams every match. Pass values as parameters.

```csharp
var query = new CosmosItemQuery("SELECT * FROM c WHERE c.status = @status");
query.Parameters["@status"] = "open";
await foreach (Order order in items.QueryItemsAsync<Order>("orders", query, partitionKey: "customer-7"))
    Console.WriteLine(order.Id);
```

## Query one page

`GetItemsPageAsync` reads one page. Keep the token to read the next one later.

```csharp
var all = new CosmosItemQuery("SELECT * FROM c");
string? token = null;
do
{
    CosmosItemPage<Order> page = await items.GetItemsPageAsync<Order>("orders", all, pageSize: 20, continuationToken: token);
    Console.WriteLine($"{page.Items.Count} items, {page.RequestCharge} RU");
    token = page.ContinuationToken;
} while (token is not null);
```

A query with `GROUP BY`, or with `DISTINCT` and no `ORDER BY`, cannot be continued with a token. Use `QueryItemsAsync` for those.

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ICosmosItemClient` in the API reference](xref:Vifaa.CosmosDB.ICosmosItemClient)
