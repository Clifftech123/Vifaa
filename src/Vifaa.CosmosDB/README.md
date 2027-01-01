# Azure Cosmos DB for .NET with Vifaa

`Vifaa.CosmosDB` gives your application two injectable clients for Azure Cosmos DB for NoSQL. `ICosmosItemClient` reads, queries, writes, patches and batches items, and follows the change feed. `ICosmosManagementClient` manages databases, containers, throughput, users and permissions. You don't need to install `Microsoft.Azure.Cosmos` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/cosmosdb/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.CosmosDB.ICosmosItemClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.CosmosDB) | [Package](https://www.nuget.org/packages/Vifaa.CosmosDB)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.CosmosDB
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure Cosmos DB for NoSQL account](https://learn.microsoft.com/azure/cosmos-db/nosql/quickstart-portal), or the [Cosmos DB emulator](https://learn.microsoft.com/azure/cosmos-db/emulator).

### Register the client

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

To manage databases, containers, throughput, users and permissions, register the management client as well:

```csharp
builder.Services.AddVifaa()
    .AddCosmosManagement(options => options.AccountEndpoint = new Uri("https://contoso.documents.azure.com"));
```

The clients sign in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. A connection string also works; keep it out of source control. With an identity, data plane roles cannot create databases or containers, so the management client usually needs the key.

## Key concepts

- **Databases, containers and items.** An account holds databases, a database holds containers, and a container holds JSON items.
- **Partition keys.** Each item belongs to a logical partition. Reading one item by its ID and partition key is the cheapest request.
- **Request units.** Every request costs request units (RUs). Throughput sets how many RUs a container or database can use each second.
- **Optimistic concurrency.** Writes can pass the item's `ETag`, so they fail if someone else changed the item first.

## Examples

```csharp
using Vifaa.CosmosDB;

public sealed class Order
{
    public string Id { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "";
}

public sealed class OrderReader(ICosmosItemClient items)
{
    public Task<Order> GetAsync(string customerId, string orderId, CancellationToken cancellationToken) =>
        items.GetItemAsync<Order>("orders", orderId, customerId, cancellationToken);
}
```

## Troubleshooting

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Read and query items](https://clifftech123.github.io/Vifaa/docs/cosmosdb/read-query.html)
- [Create, update and delete items](https://clifftech123.github.io/Vifaa/docs/cosmosdb/write.html)
- [Run transactional batches](https://clifftech123.github.io/Vifaa/docs/cosmosdb/batches.html)
- [Read the change feed](https://clifftech123.github.io/Vifaa/docs/cosmosdb/change-feed.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/cosmosdb/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
