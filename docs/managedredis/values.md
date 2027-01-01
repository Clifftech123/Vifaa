# Cache values, text and bytes

This article shows how to cache typed values, text and bytes with an expiration, create a missing value once, and check and delete values.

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

## Get or create a value

`GetOrCreateValueAsync` reads a value, or creates and stores it.

```csharp
Product product = await cache.GetOrCreateValueAsync(
    "product:42",
    token => database.LoadProductAsync("42", token),
    expiration: TimeSpan.FromMinutes(10),
    cancellationToken);
```

- Callers of one client that ask for the same key and type at the same time share one run of the factory and its result. Several processes can still each create the value once.
- If the factory fails, the callers that were waiting get the same error and nothing is stored. The next call runs it again.
- If the caller that runs the factory is cancelled, a waiting caller takes over.
- A `null` result is stored too, so a lookup that finds nothing is not repeated until it expires.
- A stored value that is not JSON for the type, for example after a change to the class, is created again and replaced.
- If Redis cannot be reached, the call fails and the factory does not run. If the value was created but could not be stored, the call fails too. To go on without the cache, catch the exception and load the value yourself.
- The factory must not ask for the same key, because it would wait for itself.

## Get a value

`GetValueIfExistsAsync` reads a value stored as JSON. `HasValue` tells a missing key from a stored `null` or zero.

```csharp
ManagedRedisCacheResult<Product> result = await cache.GetValueIfExistsAsync<Product>("product:42");
if (result.HasValue)
    Console.WriteLine(result.Value.Name);

int visits = (await cache.GetValueIfExistsAsync<int>("visits")).GetValueOrDefault();
```

## Set a value

`SetValueAsync` stores a value as JSON with camelCase names. It replaces the value and the expiration that the key had.

```csharp
await cache.SetValueAsync("product:42", product, TimeSpan.FromMinutes(10));
```

The expiration is required on every write. It must be at least one millisecond, and `TimeSpan.MaxValue` is refused because it would keep the key forever. A value can leave the cache earlier: by default Azure Managed Redis removes the least recently used keys that have an expiration when memory runs out.

## Get text

`GetTextIfExistsAsync` reads text, or returns `null` if the key is not in the cache.

```csharp
string? banner = await cache.GetTextIfExistsAsync("banner");
```

## Set text

`SetTextAsync` stores text as UTF-8, without turning it into JSON.

```csharp
await cache.SetTextAsync("banner", "Open until 6 pm", TimeSpan.FromHours(1));
```

## Get bytes

`GetBytesIfExistsAsync` reads bytes, or returns `null` if the key is not in the cache.

```csharp
byte[]? thumbnail = await cache.GetBytesIfExistsAsync("thumbnail:42");
```

## Set bytes

`SetBytesAsync` stores bytes as they are.

```csharp
await cache.SetBytesAsync("thumbnail:42", thumbnail, TimeSpan.FromDays(1));
```

## Check that a value exists

`ValueExistsAsync` checks whether a key is in the cache. The value can expire right after the check, so read it if you need it.

```csharp
bool cached = await cache.ValueExistsAsync("product:42");
```

## Delete a value

`DeleteValueAsync` removes a value. It returns `false` if the key was not in the cache.

```csharp
bool removed = await cache.DeleteValueAsync("product:42");
```

## Next steps

- [Azure Managed Redis overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IManagedRedisCacheClient` in the API reference](xref:Vifaa.ManagedRedis.IManagedRedisCacheClient)
