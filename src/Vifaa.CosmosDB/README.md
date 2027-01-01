# Vifaa.CosmosDB

Read and write Azure Cosmos DB items, follow the change feed, and manage databases and containers. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.CosmosDB
```

## Register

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

## Use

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

## What you can do

- Read, create, upsert, replace, patch and delete items, with optimistic concurrency
- Stream query results, or read one page at a time with a continuation token
- Read many items at once, run transactional batches and delete a whole partition key
- Read the change feed page by page, or process it continuously across instances
- Create and change databases, containers, throughput, users and permissions

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/cosmosdb.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/cosmosdb.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

## Connecting

Set `DatabaseName` and either `AccountEndpoint`, to sign in with managed identity, or `ConnectionString`. A configured Azure SDK client also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
