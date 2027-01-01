# Manage users and permissions

Users and permissions give clients resource tokens for single containers or items, without sharing the account key. This article shows how to manage them.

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

## Create or replace a user

`UpsertUserAsync` creates a database user, or keeps the one that exists. Users hold permissions that give clients resource tokens.

```csharp
UserProperties user = await management.UpsertUserAsync("shop", "mobile-app");
```

## List users

`GetUsersAsync` lists the users of a database.

```csharp
await foreach (UserProperties each in management.GetUsersAsync("shop"))
    Console.WriteLine(each.Id);
```

## Delete a user

`DeleteUserAsync` deletes a user and its permissions. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeleteUserAsync("shop", "mobile-app");
```

## Create or replace a permission

`UpsertPermissionAsync` creates or replaces a permission and returns it with a resource token, which lasts up to 5 hours. Give the token to a client instead of a key.

```csharp
// The Azure SDK builds a permission from a Container, such as cosmosClient.GetContainer("shop", "orders").
PermissionProperties permission = await management.UpsertPermissionAsync("shop", "mobile-app",
    new PermissionProperties("read-orders", PermissionMode.Read, cosmosContainer, new PartitionKey("customer-7")),
    tokenLifetime: TimeSpan.FromHours(1));
string token = permission.Token;
```

## List permissions

`GetPermissionsAsync` lists the permissions of a user.

```csharp
await foreach (PermissionProperties each in management.GetPermissionsAsync("shop", "mobile-app"))
    Console.WriteLine($"{each.Id} {each.PermissionMode}");
```

## Delete a permission

`DeletePermissionAsync` deletes a permission. Returns `false` if it was not there.

```csharp
bool deleted = await management.DeletePermissionAsync("shop", "mobile-app", "read-orders");
```

## Next steps

- [Azure Cosmos DB overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ICosmosManagementClient` in the API reference](xref:Vifaa.CosmosDB.ICosmosManagementClient)
