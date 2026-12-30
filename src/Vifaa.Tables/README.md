# Vifaa.Tables

A small, injectable client for Azure Table Storage. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Tables
```

## Register

```csharp
using Vifaa;

builder.Services.AddVifaa(options => options.Storage.ConnectionString = connectionString)
    .AddTableStorage();
```

## Use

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

## What you can do

- Add, upsert, read, update and delete entities
- Stream query results, or one partition
- Submit several changes to one partition as a transaction
- Create, list and delete tables
- Use `decimal`, `TimeSpan` and enum properties without losing values

See the [Tables guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/tables.md) for every method with an example.

## Errors

Failed service calls throw `AzureStorageException`, in the `Vifaa` namespace. Check `StatusCode` and `ErrorCode` for the response from Azure. That includes a failed sign-in, with the error code `AuthenticationFailed`.

## Connecting

Pass any configured Azure SDK client, including one that uses managed identity. A connection string, an account key or a SAS token also work through `StorageOptions`. Keep them out of source control.

## Related packages

[Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs) · [Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues) · [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files)

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
