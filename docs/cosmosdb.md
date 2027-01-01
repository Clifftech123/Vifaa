# Vifaa Cosmos DB guide

One section per method of `ICosmosItemClient` and `ICosmosManagementClient`. In the examples, `items` and `management` are those interfaces.

## Permissions and costs

With managed identity, the application needs a Cosmos DB **data plane** role, such as **Cosmos DB Built-in Data Reader** to read, or **Cosmos DB Built-in Data Contributor** to write. Azure portal roles such as Reader do not give access to items. Assign it with `az cosmosdb sql role assignment create`.

Every read and query costs request units. A query without a partition key searches every partition and costs more. See [Cosmos DB pricing](https://azure.microsoft.com/pricing/details/cosmos-db/).

## Setup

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

**Writing items:** [CreateItemAsync](#createitemasync), [UpsertItemAsync](#upsertitemasync), [ReplaceItemAsync](#replaceitemasync), [PatchItemAsync](#patchitemasync), [DeleteItemAsync](#deleteitemasync), [GetItemsAsync](#getitemsasync), [DeleteAllItemsByPartitionKeyAsync](#deleteallitemsbypartitionkeyasync), [ExecuteBatchAsync](#executebatchasync)

**Change feed:** [GetChangesPageAsync](#getchangespageasync), [ProcessChangesAsync](#processchangesasync), [GetRemainingChangesAsync](#getremainingchangesasync)

**Management: databases and containers:** [CreateDatabaseIfNotExistsAsync](#createdatabaseifnotexistsasync), [DeleteDatabaseAsync](#deletedatabaseasync), [DatabaseExistsAsync](#databaseexistsasync), [GetDatabasesAsync](#getdatabasesasync), [GetDatabaseThroughputAsync](#getdatabasethroughputasync), [SetDatabaseThroughputAsync](#setdatabasethroughputasync), [CreateContainerIfNotExistsAsync](#createcontainerifnotexistsasync), [GetContainerAsync](#getcontainerasync), [ReplaceContainerAsync](#replacecontainerasync), [DeleteContainerAsync](#deletecontainerasync), [ContainerExistsAsync](#containerexistsasync), [GetContainersAsync](#getcontainersasync), [GetContainerThroughputAsync](#getcontainerthroughputasync), [SetContainerThroughputAsync](#setcontainerthroughputasync)

**Management: users, permissions and the account:** [UpsertUserAsync](#upsertuserasync), [DeleteUserAsync](#deleteuserasync), [GetUsersAsync](#getusersasync), [UpsertPermissionAsync](#upsertpermissionasync), [GetPermissionsAsync](#getpermissionsasync), [DeletePermissionAsync](#deletepermissionasync), [GetAccountPropertiesAsync](#getaccountpropertiesasync)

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

## CreateItemAsync

Creates an item. Throws with status 409 if one with the same id and partition key exists. The partition key is read from the item when you leave it out.

```csharp
CosmosItemResult<Order> created = await items.CreateItemAsync("orders",
    new Order { Id = "42", CustomerId = "customer-7", Status = "open" });
Console.WriteLine($"{created.ETag} cost {created.RequestCharge} RU");
```

## UpsertItemAsync

Creates an item, or replaces it. With an ETag, it replaces only if nobody changed it since you read it, else throws with status 412.

```csharp
await items.UpsertItemAsync("orders", order, ifMatchETag: created.ETag);
```

## ReplaceItemAsync

Replaces an item that exists. Throws with status 404 if there is none.

```csharp
order.Status = "shipped";
await items.ReplaceItemAsync("orders", "42", order, "customer-7", ifMatchETag: created.ETag);
```

## PatchItemAsync

Changes some properties in the service, without sending the whole item. Up to 10 operations; a filter makes the patch conditional.

```csharp
await items.PatchItemAsync<Order>("orders", "42", "customer-7",
    new[] { PatchOperation.Set("/status", "shipped"), PatchOperation.Increment("/version", 1) },
    filterPredicate: "FROM c WHERE c.status = 'paid'");
```

## DeleteItemAsync

Deletes an item. Returns `false` if it was not there.

```csharp
bool deleted = await items.DeleteItemAsync("orders", "42", "customer-7");
```

## GetItemsAsync

Reads many items by id and partition key in one call, cheaper than a query. Missing items are left out.

```csharp
IReadOnlyList<Order> found = await items.GetItemsAsync<Order>("orders",
    new[] { ("42", (CosmosPartitionKey)"customer-7"), ("43", (CosmosPartitionKey)"customer-7") });
```

## DeleteAllItemsByPartitionKeyAsync

Deletes every item of one partition key. The service deletes them in the background, using spare throughput.

```csharp
await items.DeleteAllItemsByPartitionKeyAsync("orders", "customer-7");
```

## ExecuteBatchAsync

Runs up to 100 operations on one partition key as one transaction: all succeed, or none. Returns one result per operation.

```csharp
IReadOnlyList<CosmosBatchOperationResult> results = await items.ExecuteBatchAsync("orders", "customer-7", batch => batch
    .CreateItem(new Order { Id = "44", CustomerId = "customer-7", Status = "open" })
    .PatchItem("42", new[] { PatchOperation.Set("/status", "merged") })
    .DeleteItem("43"));
```

## GetChangesPageAsync

Reads one page of changes, in order per partition key. Keep the token and pass it next time to read only newer changes. It returns the latest version of each changed item; deletes are not included.

```csharp
CosmosChangePage<Order> changes = await items.GetChangesPageAsync<Order>("orders", savedToken, CosmosChangeFeedStart.Beginning);
foreach (Order changed in changes.Items)
    Console.WriteLine(changed.Id);
savedToken = changes.ContinuationToken;
```

## ProcessChangesAsync

Reads changes continuously and passes them to a handler until the token is cancelled. Several instances share the work through a lease container, which must exist and have `/id` as its partition key.

```csharp
await items.ProcessChangesAsync<Order>("orders", "leases", processorName: "order-projections",
    instanceName: Environment.MachineName,
    async (changes, token) => await UpdateProjectionsAsync(changes, token),
    errorHandler: error => { logger.LogError(error, "Change feed failed"); return Task.CompletedTask; },
    cancellationToken: stoppingToken);
```

## GetRemainingChangesAsync

Estimates how many changes a processor has still to read, for monitoring.

```csharp
long behind = await items.GetRemainingChangesAsync("orders", "leases", "order-projections");
```

## Management setup

`ICosmosManagementClient` creates and changes databases, containers, throughput, users and permissions. In the examples, `management` is that interface. Settings use the Azure SDK types `ContainerProperties` and `ThroughputProperties`.

```csharp
using Microsoft.Azure.Cosmos; // ContainerProperties, ThroughputProperties, PermissionProperties

builder.Services.AddVifaa()
    .AddCosmosManagement(options => options.AccountEndpoint = new Uri("https://contoso.documents.azure.com"));
```

With an identity, data plane roles cannot create databases or containers. Use a connection string with the primary key, or create them with Azure Resource Manager. Users and permissions need the key.

## CreateDatabaseIfNotExistsAsync

Creates a database, with shared throughput when you give one. Returns `false` if it exists.

```csharp
bool created = await management.CreateDatabaseIfNotExistsAsync("shop", ThroughputProperties.CreateAutoscaleThroughput(4000));
```

## DeleteDatabaseAsync

Deletes a database with all its containers. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteDatabaseAsync("shop");
```

## DatabaseExistsAsync

Checks whether a database exists.

```csharp
bool exists = await management.DatabaseExistsAsync("shop");
```

## GetDatabasesAsync

Lists the databases of the account.

```csharp
await foreach (DatabaseProperties database in management.GetDatabasesAsync())
    Console.WriteLine(database.Id);
```

## GetDatabaseThroughputAsync

Reads the shared throughput of a database, or `null` when it has none.

```csharp
ThroughputProperties? throughput = await management.GetDatabaseThroughputAsync("shop");
```

## SetDatabaseThroughputAsync

Changes the shared throughput of a database.

```csharp
await management.SetDatabaseThroughputAsync("shop", ThroughputProperties.CreateManualThroughput(800));
```

## CreateContainerIfNotExistsAsync

Creates a container with its partition key, indexing and other settings. Returns `false` if it exists; its settings are not compared.

```csharp
bool created = await management.CreateContainerIfNotExistsAsync("shop",
    new ContainerProperties("orders", "/customerId") { DefaultTimeToLive = -1 },
    ThroughputProperties.CreateAutoscaleThroughput(1000));
```

## GetContainerAsync

Reads the settings of a container.

```csharp
ContainerProperties container = await management.GetContainerAsync("shop", "orders");
```

## ReplaceContainerAsync

Replaces the settings of a container. The partition key cannot change.

```csharp
container.IndexingPolicy.ExcludedPaths.Add(new ExcludedPath { Path = "/notes/*" });
await management.ReplaceContainerAsync("shop", container);
```

## DeleteContainerAsync

Deletes a container and its items. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteContainerAsync("shop", "orders");
```

## ContainerExistsAsync

Checks whether a container exists.

```csharp
bool exists = await management.ContainerExistsAsync("shop", "orders");
```

## GetContainersAsync

Lists the containers of a database.

```csharp
await foreach (ContainerProperties each in management.GetContainersAsync("shop"))
    Console.WriteLine($"{each.Id} {each.PartitionKeyPath}");
```

## GetContainerThroughputAsync

Reads the throughput of a container, or `null` when it uses the database's.

```csharp
ThroughputProperties? throughput = await management.GetContainerThroughputAsync("shop", "orders");
```

## SetContainerThroughputAsync

Changes the throughput of a container.

```csharp
await management.SetContainerThroughputAsync("shop", "orders", ThroughputProperties.CreateAutoscaleThroughput(4000));
```

## UpsertUserAsync

Creates a database user, or keeps the one that exists. Users hold permissions that give clients resource tokens.

```csharp
UserProperties user = await management.UpsertUserAsync("shop", "mobile-app");
```

## DeleteUserAsync

Deletes a user and its permissions. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteUserAsync("shop", "mobile-app");
```

## GetUsersAsync

Lists the users of a database.

```csharp
await foreach (UserProperties each in management.GetUsersAsync("shop"))
    Console.WriteLine(each.Id);
```

## UpsertPermissionAsync

Creates or replaces a permission and returns it with a resource token, which lasts up to 5 hours. Give the token to a client instead of a key.

```csharp
// The Azure SDK builds a permission from a Container, such as cosmosClient.GetContainer("shop", "orders").
PermissionProperties permission = await management.UpsertPermissionAsync("shop", "mobile-app",
    new PermissionProperties("read-orders", PermissionMode.Read, cosmosContainer, new PartitionKey("customer-7")),
    tokenLifetime: TimeSpan.FromHours(1));
string token = permission.Token;
```

## GetPermissionsAsync

Lists the permissions of a user.

```csharp
await foreach (PermissionProperties each in management.GetPermissionsAsync("shop", "mobile-app"))
    Console.WriteLine($"{each.Id} {each.PermissionMode}");
```

## DeletePermissionAsync

Deletes a permission. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeletePermissionAsync("shop", "mobile-app", "read-orders");
```

## GetAccountPropertiesAsync

Reads the regions and default consistency of the account.

```csharp
AccountProperties account = await management.GetAccountPropertiesAsync();
Console.WriteLine(account.Consistency.DefaultConsistencyLevel);
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating accounts, regions, backups and role assignments | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.CosmosDB`. |
| Stored procedures, triggers and user-defined functions | Microsoft advises keeping that logic in the application; use `Container.Scripts` on your own `CosmosClient` if needed. |
| The change feed in all-versions-and-deletes mode | Still in preview in the SDK. |
| Client encryption keys (Always Encrypted) | Needs the separate `Microsoft.Azure.Cosmos.Encryption` package and its own client setup. |
