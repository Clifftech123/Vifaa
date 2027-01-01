# Counters and hashes

A counter is a number that is changed in one step. A hash holds named fields under one key. This article shows how to use both.

## Prerequisites

- The `Vifaa.ManagedRedis` package, with `IManagedRedisCacheClient` registered as shown in the [Azure Managed Redis overview](index.md). In the examples, `cache` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ManagedRedis;        // IManagedRedisCacheClient
using Vifaa.ManagedRedis.Models; // ManagedRedisCacheResult
```

- This type, which the examples cache:

```csharp
public sealed record Product(string Id, string Name, decimal Price);
```

## How data structures expire

Every write to a hash, list, set or sorted set also sets the expiration of the whole key, in the same transaction, so no key stays forever. A key holds one kind of data: using a hash key as a list fails with the error code `WrongType`. Each call takes up to 10,000 items.

## Increment a counter

`IncrementCounterAsync` adds to a counter, safe when many callers count at once. The expiration is set when the counter is created and kept by later increments, so it counts within a fixed window, as a rate limit needs.

```csharp
long calls = await cache.IncrementCounterAsync($"rate:{clientId}:{DateTime.UtcNow:yyyyMMddHHmm}", TimeSpan.FromMinutes(1));
if (calls > 100) return Results.StatusCode(429);
```

## Get a counter

`GetCounterIfExistsAsync` reads a counter, or `null`.

```csharp
long? visits = await cache.GetCounterIfExistsAsync("visits:home");
```

## Set hash fields

`SetHashFieldsAsync` sets fields of a hash, keeping the others, such as a user's profile fields.

```csharp
await cache.SetHashFieldsAsync("user:ama", new Dictionary<string, string> { ["name"] = "Ama", ["city"] = "Accra" }, TimeSpan.FromHours(1));
```

## Get a hash field

`GetHashFieldIfExistsAsync` reads one field, or `null`.

```csharp
string? city = await cache.GetHashFieldIfExistsAsync("user:ama", "city");
```

## Get every hash field

`GetHashFieldsAsync` reads every field. Empty when the key is not there.

```csharp
IReadOnlyDictionary<string, string> profile = await cache.GetHashFieldsAsync("user:ama");
```

## Check that a hash field exists

`HashFieldExistsAsync` checks whether a field is there.

```csharp
bool hasCity = await cache.HashFieldExistsAsync("user:ama", "city");
```

## Delete hash fields

`DeleteHashFieldsAsync` deletes fields and returns how many were there.

```csharp
long removed = await cache.DeleteHashFieldsAsync("user:ama", new[] { "city" });
```

## Increment a hash field

`IncrementHashFieldAsync` adds to a whole-number field, such as counts per product in one key.

```csharp
long inCart = await cache.IncrementHashFieldAsync("cart:ama", "rice", TimeSpan.FromDays(1));
```

## Next steps

- [Azure Managed Redis overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IManagedRedisCacheClient` in the API reference](xref:Vifaa.ManagedRedis.IManagedRedisCacheClient)
