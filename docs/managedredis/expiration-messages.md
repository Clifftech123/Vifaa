# Expirations and messages

This article shows how to read and change when a key expires, and how to publish a message to a channel.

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

## Get the time to live

`GetTimeToLiveAsync` reads how long a key is still kept, or `null` when it is not in the cache.

```csharp
TimeSpan? left = await cache.GetTimeToLiveAsync("session:ama");
```

## Set the expiration

`SetExpirationAsync` sets a new expiration, such as to keep an active session longer. Returns `false` when the key is not there.

```csharp
bool extended = await cache.SetExpirationAsync("session:ama", TimeSpan.FromMinutes(30));
```

## Publish a message

`PublishMessageAsync` publishes a message to the subscribers of a channel. Nothing is kept: a subscriber that is not connected misses it. Subscribe with `IConnectionMultiplexer.GetSubscriber()`.

```csharp
long receivers = await cache.PublishMessageAsync("prices", "rice:12.50");
```

## Next steps

- [Azure Managed Redis overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IManagedRedisCacheClient` in the API reference](xref:Vifaa.ManagedRedis.IManagedRedisCacheClient)
