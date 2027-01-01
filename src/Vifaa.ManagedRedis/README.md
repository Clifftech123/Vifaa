# Vifaa.ManagedRedis

Cache values and data structures with explicit expiration in Azure Managed Redis. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.ManagedRedis
```

## Register

```csharp
using Vifaa;
using Vifaa.ManagedRedis;        // IManagedRedisCacheClient
using Vifaa.ManagedRedis.Models; // ManagedRedisCacheResult

builder.Services.AddVifaa()
    .AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
```

## Use

```csharp
using Vifaa.ManagedRedis;

public sealed record Product(string Id, string Name, decimal Price);

public sealed class ProductReader(IManagedRedisCacheClient cache, ProductDatabase database)
{
    public Task<Product> GetAsync(string id, CancellationToken cancellationToken) =>
        cache.GetOrCreateValueAsync(
            $"product:{id}",
            token => database.LoadAsync(id, token),
            expiration: TimeSpan.FromMinutes(10),
            cancellationToken);
}
```

`ProductDatabase` stands for your own data source.

## What you can do

- Store typed values as JSON, text or bytes. Every write needs an expiration, so no key stays forever by accident
- Tell a missing key from a stored `null` or zero, and create a missing value once per process
- Counters for rate limits, hashes, lists, sets and sorted sets
- Locks that only one caller holds at a time
- Read and change expirations, and publish messages to channels

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/managedredis.md) for every method with an example.

## Permissions and costs

Add the identity of the application as a Redis user on the instance, under **Authentication** in the Azure portal. Azure Managed Redis is billed for as long as the instance exists, not for each command. See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/managedredis.md#permissions-and-costs).

## Errors

Failed commands, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

## Connecting

Set `Endpoint` to sign in with `DefaultAzureCredential`, which uses managed identity in Azure, or `ConnectionString` to use an access key. The connection always uses TLS and opens on first use. A configured `IConnectionMultiplexer` of StackExchange.Redis also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
