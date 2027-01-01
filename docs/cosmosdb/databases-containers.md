# Manage databases and containers

This article shows how to create, read, change and delete databases and containers, and set their throughput.

## Prerequisites

- The `Vifaa.CosmosDB` package, with `ICosmosManagementClient` registered as shown in the [Azure Cosmos DB overview](index.md). In the examples, `management` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.CosmosDB;         // ICosmosManagementClient
using Vifaa.CosmosDB.Models;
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

## Set up the management client

`ICosmosManagementClient` creates and changes databases, containers, throughput, users and permissions. In the examples, `management` is that interface. Settings use the Azure SDK types `ContainerProperties` and `ThroughputProperties`.

```csharp
using Microsoft.Azure.Cosmos; // ContainerProperties, ThroughputProperties, PermissionProperties

builder.Services.AddVifaa()
    .AddCosmosManagement(options => options.AccountEndpoint = new Uri("https://contoso.documents.azure.com"));
```

With an identity, data plane roles cannot create databases or containers. Use a connection string with the primary key, or create them with Azure Resource Manager. Users and permissions need the key.

## Create a database

`CreateDatabaseIfNotExistsAsync` creates a database, with shared throughput when you give one. Returns `false` if it exists.

```csharp
bool created = await management.CreateDatabaseIfNotExistsAsync("shop", ThroughputProperties.CreateAutoscaleThroughput(4000));
```

## Check that a database exists

`DatabaseExistsAsync` checks whether a database exists.

```csharp
bool exists = await management.DatabaseExistsAsync("shop");
```

## List databases

`GetDatabasesAsync` lists the databases of the account.

```csharp
await foreach (DatabaseProperties database in management.GetDatabasesAsync())
    Console.WriteLine(database.Id);
```

## Get database throughput

`GetDatabaseThroughputAsync` reads the shared throughput of a database, or `null` when it has none.

```csharp
ThroughputProperties? throughput = await management.GetDatabaseThroughputAsync("shop");
```

## Set database throughput

`SetDatabaseThroughputAsync` changes the shared throughput of a database.

```csharp
await management.SetDatabaseThroughputAsync("shop", ThroughputProperties.CreateManualThroughput(800));
```

## Delete a database

`DeleteDatabaseAsync` deletes a database with all its containers. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteDatabaseAsync("shop");
```

## Create a container

`CreateContainerIfNotExistsAsync` creates a container with its partition key, indexing and other settings. Returns `false` if it exists; its settings are not compared.

```csharp
bool created = await management.CreateContainerIfNotExistsAsync("shop",
    new ContainerProperties("orders", "/customerId") { DefaultTimeToLive = -1 },
    ThroughputProperties.CreateAutoscaleThroughput(1000));
```

## Check that a container exists

`ContainerExistsAsync` checks whether a container exists.

```csharp
bool exists = await management.ContainerExistsAsync("shop", "orders");
```

## Get a container

`GetContainerAsync` reads the settings of a container.

```csharp
ContainerProperties container = await management.GetContainerAsync("shop", "orders");
```

## List containers

`GetContainersAsync` lists the containers of a database.

```csharp
await foreach (ContainerProperties each in management.GetContainersAsync("shop"))
    Console.WriteLine($"{each.Id} {each.PartitionKeyPath}");
```

## Change a container

`ReplaceContainerAsync` replaces the settings of a container. The partition key cannot change.

```csharp
container.IndexingPolicy.ExcludedPaths.Add(new ExcludedPath { Path = "/notes/*" });
await management.ReplaceContainerAsync("shop", container);
```

## Get container throughput

`GetContainerThroughputAsync` reads the throughput of a container, or `null` when it uses the database's.

```csharp
ThroughputProperties? throughput = await management.GetContainerThroughputAsync("shop", "orders");
```

## Set container throughput

`SetContainerThroughputAsync` changes the throughput of a container.

```csharp
await management.SetContainerThroughputAsync("shop", "orders", ThroughputProperties.CreateAutoscaleThroughput(4000));
```

## Delete a container

`DeleteContainerAsync` deletes a container and its items. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteContainerAsync("shop", "orders");
```

## Get account properties

`GetAccountPropertiesAsync` reads the regions and default consistency of the account.

```csharp
AccountProperties account = await management.GetAccountPropertiesAsync();
Console.WriteLine(account.Consistency.DefaultConsistencyLevel);
```

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ICosmosManagementClient` in the API reference](xref:Vifaa.CosmosDB.ICosmosManagementClient)
