# Use distributed locks

A lock lets one instance of your application do a piece of work at a time. This article shows how to take, extend and release one.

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

## Acquire a lock

`AcquireLockAsync` takes a lock so only one caller at a time does some work, such as a nightly job on several servers. It does not wait: it returns `null` when someone else holds the lock. The lock ends on its own at its expiration, so extend it for long work. Only its holder can extend or release it.

```csharp
await using ManagedRedisLock? held = await cache.AcquireLockAsync("lock:nightly-report", TimeSpan.FromMinutes(5));
if (held is null) return; // another server is doing it
await BuildReportAsync();
```

The lock lives on one node. If that node fails over before the lock is copied, another caller can take it, so do not rely on it where two holders at once would lose data.

## Next steps

- [Azure Managed Redis overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IManagedRedisCacheClient` in the API reference](xref:Vifaa.ManagedRedis.IManagedRedisCacheClient)
