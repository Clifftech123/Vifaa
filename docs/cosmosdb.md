# Vifaa Cosmos DB guide

One section per method of `ICosmosItemClient`. In the examples, `items` is that interface.

## Permissions and costs

With managed identity, the application needs a Cosmos DB **data plane** role, such as **Cosmos DB Built-in Data Reader**. Azure portal roles such as Reader do not give access to items. Assign it with `az cosmosdb sql role assignment create`.

Every read and query costs request units. A query without a partition key searches every partition and costs more. See [Cosmos DB pricing](https://azure.microsoft.com/pricing/details/cosmos-db/).

## Setup

```csharp
using Vifaa;
using Vifaa.CosmosDB;        // ICosmosItemClient
using Vifaa.CosmosDB.Models; // CosmosItemQuery, CosmosItemPage

builder.Services.AddVifaa()
    .AddCosmosItems(options =>
    {
        options.AccountEndpoint = new Uri("https://contoso.documents.azure.com");
        options.DatabaseName = "shop";
    });
```

Failed requests throw `AzureServiceException` with the HTTP status. When Vifaa connects, items are read with System.Text.Json and camelCase names; a `CosmosClient` that you configured keeps its own serializer. The database and container must already exist. For throttled requests, `MaxRetryAttempts` applies; the total wait is limited to `MaxDelay` times the attempts, and `InitialDelay` is not used because Azure says how long to wait. Hierarchical partition keys are not supported.

The examples use this type:

```csharp
public sealed class Order
{
    public string Id { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "";
}
```

[GetItemAsync](#getitemasync), [GetItemIfExistsAsync](#getitemifexistsasync), [QueryItemsAsync](#queryitemsasync), [GetItemsPageAsync](#getitemspageasync)

## GetItemAsync

Reads one item. It throws if there is none.

```csharp
Order order = await items.GetItemAsync<Order>("orders", "42", partitionKey: "customer-7");
```

## GetItemIfExistsAsync

Reads one item, or returns `null`.

```csharp
Order? order = await items.GetItemIfExistsAsync<Order>("orders", "42", "customer-7");
```

## QueryItemsAsync

Streams every match. Pass values as parameters.

```csharp
var query = new CosmosItemQuery("SELECT * FROM c WHERE c.status = @status");
query.Parameters["@status"] = "open";
await foreach (Order order in items.QueryItemsAsync<Order>("orders", query, partitionKey: "customer-7"))
    Console.WriteLine(order.Id);
```

## GetItemsPageAsync

Reads one page. Keep the token to read the next one later.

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
