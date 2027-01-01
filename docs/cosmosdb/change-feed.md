# Read the change feed

The change feed lists the items of a container in the order they were created or changed. This article shows how to read it page by page or process it continuously.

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

## Read a page of changes

`GetChangesPageAsync` reads one page of changes, in order per partition key. Keep the token and pass it next time to read only newer changes. It returns the latest version of each changed item; deletes are not included.

```csharp
CosmosChangePage<Order> changes = await items.GetChangesPageAsync<Order>("orders", savedToken, CosmosChangeFeedStart.Beginning);
foreach (Order changed in changes.Items)
    Console.WriteLine(changed.Id);
savedToken = changes.ContinuationToken;
```

## Process changes continuously

`ProcessChangesAsync` reads changes continuously and passes them to a handler until the token is cancelled. Several instances share the work through a lease container, which must exist and have `/id` as its partition key.

```csharp
await items.ProcessChangesAsync<Order>("orders", "leases", processorName: "order-projections",
    instanceName: Environment.MachineName,
    async (changes, token) => await UpdateProjectionsAsync(changes, token),
    errorHandler: error => { logger.LogError(error, "Change feed failed"); return Task.CompletedTask; },
    cancellationToken: stoppingToken);
```

## Estimate the remaining changes

`GetRemainingChangesAsync` estimates how many changes a processor has still to read, for monitoring.

```csharp
long behind = await items.GetRemainingChangesAsync("orders", "leases", "order-projections");
```

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ICosmosItemClient` in the API reference](xref:Vifaa.CosmosDB.ICosmosItemClient)
