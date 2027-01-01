# Connect and configure Cosmos DB

This article shows how to register the Cosmos DB clients, how items are serialized, and how throttled requests are retried.

## Register the client

```csharp
using Vifaa;
using Vifaa.CosmosDB;        // ICosmosItemClient
using Vifaa.CosmosDB.Models; // CosmosItemQuery, CosmosItemPage
using Microsoft.Azure.Cosmos; // PatchOperation, TransactionalBatch

builder.Services.AddVifaa()
    .AddCosmosItems(options =>
    {
        options.AccountEndpoint = new Uri("https://contoso.documents.azure.com");
        options.DatabaseName = "shop";
    });
```

Failed requests throw `AzureServiceException` with the HTTP status. When Vifaa connects, items are read with System.Text.Json and camelCase names; a `CosmosClient` that you configured keeps its own serializer. The database and container must already exist; create them with `ICosmosManagementClient` or in a deployment. For throttled requests, `MaxRetryAttempts` applies; the total wait is limited to `MaxDelay` times the attempts, and `InitialDelay` is not used because Azure says how long to wait. For a container with a hierarchical partition key, pass `CosmosPartitionKey.Hierarchical("tenant-1", "user-7")`.

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
