# Vifaa.Tables

A small, injectable client for Azure Table Storage. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Tables
```

## Register

```csharp
using Azure.Data.Tables;
using Vifaa;

builder.Services.AddVifaa()
    .AddTables(_ => new TableServiceClient(connectionString));
```

## Use

```csharp
using Vifaa.Tables;
using Vifaa.Tables.Models;

public sealed class Customer : ITableEntity
{
    public string PartitionKey { get; set; }
    public string RowKey { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public string ETag { get; set; }
    public string Name { get; set; }
}

public sealed class CustomerStore(ITableClient tables)
{
    public async Task RenameAsync(string region, string id, string name, CancellationToken token)
    {
        var customer = await tables.GetEntityAsync<Customer>("customers", region, id, token);
        customer.Name = name;
        await tables.UpdateEntityAsync("customers", customer, customer.ETag, token);
    }
}
```

Passing the entity's `ETag` makes the update fail if someone else changed the row first. The default, `"*"`, overwrites it.

## What you can do

- Insert, upsert, read, update and delete entities
- Query with a filter or by partition key
- Submit several changes to one partition as a transaction
- Create, list and delete tables

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) · [Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
