# Azure Managed Redis for .NET with Vifaa

`Vifaa.ManagedRedis` gives your application one injectable client, `IManagedRedisCacheClient`, for Azure Managed Redis. It caches typed values, text and bytes with a required expiration, creates missing values once per process, and works with counters, hashes, lists, sets, sorted sets, locks and published messages. You don't need to install `StackExchange.Redis` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/managedredis/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.ManagedRedis.IManagedRedisCacheClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.ManagedRedis) | [Package](https://www.nuget.org/packages/Vifaa.ManagedRedis)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.ManagedRedis
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure Managed Redis](https://learn.microsoft.com/azure/redis/quickstart-create-managed-redis) instance, or Redis on your computer for development.

### Register the client

```csharp
using Vifaa;
using Vifaa.ManagedRedis;        // IManagedRedisCacheClient
using Vifaa.ManagedRedis.Models; // ManagedRedisCacheResult

builder.Services.AddVifaa()
    .AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
```

The client signs in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. A connection string also works; keep it out of source control.

## Key concepts

- **Keys and values.** Redis keeps each value under a key. Values are serialized as JSON, text or bytes.
- **Required expiration.** Every write sets an expiration, so no key stays in the cache forever.
- **Cache-aside.** `GetOrCreateValueAsync` reads a value, or creates it once per process when it is missing.
- **One kind per key.** A key holds one kind of data; using a hash key as a list fails with the error code `WrongType`.

## Examples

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

## Troubleshooting

Failed commands, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Cache values, text and bytes](https://clifftech123.github.io/Vifaa/docs/managedredis/values.html)
- [Expirations and messages](https://clifftech123.github.io/Vifaa/docs/managedredis/expiration-messages.html)
- [Counters and hashes](https://clifftech123.github.io/Vifaa/docs/managedredis/counters-hashes.html)
- [Lists, sets and sorted sets](https://clifftech123.github.io/Vifaa/docs/managedredis/lists-sets.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/managedredis/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
