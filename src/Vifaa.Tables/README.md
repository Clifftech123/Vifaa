# Azure Table Storage for .NET with Vifaa

`Vifaa.Tables` gives your application one injectable client, `ITableStorageClient`, for Azure Table Storage and the Azure Cosmos DB for Table API. It reads, writes and queries typed entities, submits transactions, and manages tables, their settings and access links. You don't need to install `Azure.Data.Tables` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/tables/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.Tables.ITableStorageClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables) | [Package](https://www.nuget.org/packages/Vifaa.Tables)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.Tables
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure storage account](https://learn.microsoft.com/azure/storage/common/storage-account-create), or the [Azurite emulator](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) on your computer.

### Register the client

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddTableStorage();
```

In Azure, sign in with a managed identity instead, so there are no keys to store. Install `Vifaa.Identity`, set `options.Storage.AccountName`, and call `AddManagedIdentity()`. See [Authentication](https://clifftech123.github.io/Vifaa/docs/identity.html). A connection string, an account key or a SAS token also work through `StorageOptions`; keep them out of source control. If your application already registers a `TableServiceClient`, call `AddTableStorage()` with no settings and Vifaa uses it.

## Key concepts

- **Tables and entities.** A table holds entities: rows with a partition key, a row key and up to 252 properties.
- **Partitions.** Entities with the same partition key are stored together. Reading one partition, or one entity by its keys, is the fastest query.
- **Typed entities.** Derive from `TableStorageEntity`. `decimal`, `TimeSpan` and enums are stored without losing values.
- **Optimistic concurrency.** An update uses the entity's `ETag`, so it fails if someone else changed the row first. Pass `"*"` to overwrite any version.

## Examples

```csharp
using Vifaa.Tables;
using Vifaa.Tables.Models;

public sealed class Customer : TableStorageEntity
{
    public string? Name { get; set; }
    public decimal Balance { get; set; }
}

public sealed class CustomerStore(ITableStorageClient tables)
{
    public async Task RenameAsync(string region, string id, string name, CancellationToken cancellationToken)
    {
        var customer = await tables.GetEntityAsync<Customer>("customers", region, id, cancellationToken);
        customer.Name = name;
        await tables.UpdateEntityAsync("customers", customer, cancellationToken: cancellationToken);
    }
}
```

An update uses the entity's `ETag`, so it fails if someone else changed the row first. Pass `"*"` to overwrite any version.

## Troubleshooting

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Manage tables](https://clifftech123.github.io/Vifaa/docs/tables/manage-tables.html)
- [Add, read, update and delete entities](https://clifftech123.github.io/Vifaa/docs/tables/entities.html)
- [Query entities](https://clifftech123.github.io/Vifaa/docs/tables/query.html)
- [Submit transactions](https://clifftech123.github.io/Vifaa/docs/tables/transactions.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/tables/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
