# Vifaa Managed Redis guide

One section per method of `IManagedRedisCacheClient`. In the examples, `cache` is that interface.

## Permissions and costs

Add the identity of the application as a Redis user: open the instance in the Azure portal, select **Authentication**, then **User or service principal**, and select the member. Microsoft Entra groups are not supported. A Redis user gets full access to all commands and keys by default. Azure can limit that with a [custom access string](https://learn.microsoft.com/azure/redis/configure-access-permissions), which is in preview. For local development, add your own user and run `az login`.

An access key also works, if access keys are enabled on the instance. It gives full access, so prefer the identity.

Azure Managed Redis is billed per minute from the creation of the instance until its deletion, however little it is used, and it cannot be paused. The price depends on the tier, the size and high availability. See [Azure Managed Redis pricing](https://azure.microsoft.com/pricing/details/managed-redis/).

Each size has a limit on client connections, so register one client for the whole application. Redis works best with small values; Microsoft calls 100 KB large.

## Setup

```csharp
using Vifaa;
using Vifaa.ManagedRedis;        // IManagedRedisCacheClient
using Vifaa.ManagedRedis.Models; // ManagedRedisCacheResult

builder.Services.AddVifaa()
    .AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
```

The endpoint is on the **Overview** page of the instance. Port 10000 is used when you give none, which is the port of every Azure Managed Redis instance.

`Endpoint` signs in with `DefaultAzureCredential`, and the token is renewed before it expires. To choose the managed identity yourself, add [Vifaa.Identity](identity.md). To use an access key, set `ConnectionString` instead and keep it out of source control:

```csharp
builder.Services.AddVifaa()
    .AddManagedRedisCache(options => options.ConnectionString = builder.Configuration["Redis:ConnectionString"]);
// contoso.eastus.redis.azure.net:10000,password=...
```

Any other setup works with a StackExchange.Redis connection of your own. Vifaa uses it as it is and does not close it:

```csharp
IConnectionMultiplexer multiplexer = await ConnectionMultiplexer.ConnectAsync(configuration);
IManagedRedisCacheClient cache = ManagedRedisCacheClient.FromClient(multiplexer);
```

An `IConnectionMultiplexer` in the application's services wins over the settings. If the application registers one for another Redis server, create the cache client with its constructor and register that instead.

### Connection

- The first operation opens the connection, and all operations share it. If that fails, the next operation tries again. After that, a lost connection is restored in the background.
- The connection always uses TLS. An instance that is set to non-TLS access only is not supported.
- The OSS, Enterprise and non-clustered policies all work without a setting. With the OSS policy the application also connects to ports in the 85XX range, so a firewall must allow them.

### Retries

The settings in `VifaaOptions.Retry` apply to connecting and to commands that failed for a passing reason, such as a timeout. The wait between attempts is `InitialDelay` and up to half a second more, and never longer than `MaxDelay`. It does not grow.

One attempt can take 5 seconds, so with the default of 3 retries a call can take over 20 seconds while Redis does not answer. Use fewer retries when the application should go on quickly without the cache:

```csharp
builder.Services.AddVifaa(options => options.Retry = VifaaRetryOptions.None)
    .AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
```

`VifaaOptions.Retry` is shared by every client added to the same registration.

### Cancellation

Redis commands cannot be called back. A token that is cancelled before the command is sent stops it. After that, cancelling only ends the wait, and a write or delete may still happen.

### Errors

Failures throw `AzureServiceException`, and the original error is the inner exception. `StatusCode` is always `null`, because Redis has no HTTP status. Useful values of `ErrorCode`:

| Error code | Meaning |
| --- | --- |
| `AuthenticationFailed` | No token could be obtained, or Redis refused the token or access key |
| `NoPermission` | The identity may not use this command or key |
| `UnableToConnect` | The instance could not be reached |
| `TlsFailure` | The secure connection failed, for example because of the certificate |
| `Timeout` | Redis did not answer in time |
| `OutOfMemory` | The instance is full and could not make room |
| `WrongType` | The key holds another Redis type, such as a list |
| `InvalidValue` | The stored value is not JSON for the requested type |

Other codes are the names StackExchange.Redis gives to the failure. Vifaa does not write keys or values to its messages. For `InvalidValue`, the inner exception of System.Text.Json names the place in the JSON, which can include property names.

[GetOrCreateValueAsync](#getorcreatevalueasync), [GetValueIfExistsAsync](#getvalueifexistsasync), [SetValueAsync](#setvalueasync), [GetTextIfExistsAsync](#gettextifexistsasync), [SetTextAsync](#settextasync), [GetBytesIfExistsAsync](#getbytesifexistsasync), [SetBytesAsync](#setbytesasync), [DeleteValueAsync](#deletevalueasync), [ValueExistsAsync](#valueexistsasync)

**Expiration and messages:** [GetTimeToLiveAsync](#gettimetoliveasync), [SetExpirationAsync](#setexpirationasync), [PublishMessageAsync](#publishmessageasync)

**Counters:** [IncrementCounterAsync](#incrementcounterasync), [GetCounterIfExistsAsync](#getcounterifexistsasync)

**Hashes:** [SetHashFieldsAsync](#sethashfieldsasync), [GetHashFieldIfExistsAsync](#gethashfieldifexistsasync), [GetHashFieldsAsync](#gethashfieldsasync), [HashFieldExistsAsync](#hashfieldexistsasync), [DeleteHashFieldsAsync](#deletehashfieldsasync), [IncrementHashFieldAsync](#incrementhashfieldasync)

**Lists:** [AddListItemsAsync](#addlistitemsasync), [RemoveFirstListItemAsync](#removefirstlistitemasync), [RemoveLastListItemAsync](#removelastlistitemasync), [GetListItemsAsync](#getlistitemsasync), [GetListLengthAsync](#getlistlengthasync), [TrimListAsync](#trimlistasync)

**Sets:** [AddSetMembersAsync](#addsetmembersasync), [RemoveSetMembersAsync](#removesetmembersasync), [GetSetMembersAsync](#getsetmembersasync), [SetMemberExistsAsync](#setmemberexistsasync), [GetSetLengthAsync](#getsetlengthasync)

**Sorted sets:** [AddSortedSetMembersAsync](#addsortedsetmembersasync), [IncrementSortedSetScoreAsync](#incrementsortedsetscoreasync), [GetSortedSetMembersByRankAsync](#getsortedsetmembersbyrankasync), [GetSortedSetMembersByScoreAsync](#getsortedsetmembersbyscoreasync), [GetSortedSetRankAsync](#getsortedsetrankasync), [GetSortedSetScoreAsync](#getsortedsetscoreasync), [RemoveSortedSetMembersAsync](#removesortedsetmembersasync), [GetSortedSetLengthAsync](#getsortedsetlengthasync)

**Locks:** [AcquireLockAsync](#acquirelockasync)

The examples use this type:

```csharp
public sealed record Product(string Id, string Name, decimal Price);
```

## GetOrCreateValueAsync

Reads a value, or creates and stores it.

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

## GetValueIfExistsAsync

Reads a value stored as JSON. `HasValue` tells a missing key from a stored `null` or zero.

```csharp
ManagedRedisCacheResult<Product> result = await cache.GetValueIfExistsAsync<Product>("product:42");
if (result.HasValue)
    Console.WriteLine(result.Value.Name);

int visits = (await cache.GetValueIfExistsAsync<int>("visits")).GetValueOrDefault();
```

## SetValueAsync

Stores a value as JSON with camelCase names. It replaces the value and the expiration that the key had.

```csharp
await cache.SetValueAsync("product:42", product, TimeSpan.FromMinutes(10));
```

The expiration is required on every write. It must be at least one millisecond, and `TimeSpan.MaxValue` is refused because it would keep the key forever. A value can leave the cache earlier: by default Azure Managed Redis removes the least recently used keys that have an expiration when memory runs out.

## GetTextIfExistsAsync

Reads text, or returns `null` if the key is not in the cache.

```csharp
string? banner = await cache.GetTextIfExistsAsync("banner");
```

## SetTextAsync

Stores text as UTF-8, without turning it into JSON.

```csharp
await cache.SetTextAsync("banner", "Open until 6 pm", TimeSpan.FromHours(1));
```

## GetBytesIfExistsAsync

Reads bytes, or returns `null` if the key is not in the cache.

```csharp
byte[]? thumbnail = await cache.GetBytesIfExistsAsync("thumbnail:42");
```

## SetBytesAsync

Stores bytes as they are.

```csharp
await cache.SetBytesAsync("thumbnail:42", thumbnail, TimeSpan.FromDays(1));
```

## DeleteValueAsync

Removes a value. It returns `false` if the key was not in the cache.

```csharp
bool removed = await cache.DeleteValueAsync("product:42");
```

## ValueExistsAsync

Checks whether a key is in the cache. The value can expire right after the check, so read it if you need it.

```csharp
bool cached = await cache.ValueExistsAsync("product:42");
```

## Data structures

Every write to a hash, list, set or sorted set also sets the expiration of the whole key, in the same transaction, so no key stays forever. A key holds one kind of data: using a hash key as a list fails with the error code `WrongType`. Each call takes up to 10,000 items.

## GetTimeToLiveAsync

Reads how long a key is still kept, or `null` when it is not in the cache.

```csharp
TimeSpan? left = await cache.GetTimeToLiveAsync("session:ama");
```

## SetExpirationAsync

Sets a new expiration, such as to keep an active session longer. Returns `false` when the key is not there.

```csharp
bool extended = await cache.SetExpirationAsync("session:ama", TimeSpan.FromMinutes(30));
```

## PublishMessageAsync

Publishes a message to the subscribers of a channel. Nothing is kept: a subscriber that is not connected misses it. Subscribe with `IConnectionMultiplexer.GetSubscriber()`.

```csharp
long receivers = await cache.PublishMessageAsync("prices", "rice:12.50");
```

## IncrementCounterAsync

Adds to a counter, safe when many callers count at once. The expiration is set when the counter is created and kept by later increments, so it counts within a fixed window, as a rate limit needs.

```csharp
long calls = await cache.IncrementCounterAsync($"rate:{clientId}:{DateTime.UtcNow:yyyyMMddHHmm}", TimeSpan.FromMinutes(1));
if (calls > 100) return Results.StatusCode(429);
```

## GetCounterIfExistsAsync

Reads a counter, or `null`.

```csharp
long? visits = await cache.GetCounterIfExistsAsync("visits:home");
```

## SetHashFieldsAsync

Sets fields of a hash, keeping the others, such as a user's profile fields.

```csharp
await cache.SetHashFieldsAsync("user:ama", new Dictionary<string, string> { ["name"] = "Ama", ["city"] = "Accra" }, TimeSpan.FromHours(1));
```

## GetHashFieldIfExistsAsync

Reads one field, or `null`.

```csharp
string? city = await cache.GetHashFieldIfExistsAsync("user:ama", "city");
```

## GetHashFieldsAsync

Reads every field. Empty when the key is not there.

```csharp
IReadOnlyDictionary<string, string> profile = await cache.GetHashFieldsAsync("user:ama");
```

## HashFieldExistsAsync

Checks whether a field is there.

```csharp
bool hasCity = await cache.HashFieldExistsAsync("user:ama", "city");
```

## DeleteHashFieldsAsync

Deletes fields and returns how many were there.

```csharp
long removed = await cache.DeleteHashFieldsAsync("user:ama", new[] { "city" });
```

## IncrementHashFieldAsync

Adds to a whole-number field, such as counts per product in one key.

```csharp
long inCart = await cache.IncrementHashFieldAsync("cart:ama", "rice", TimeSpan.FromDays(1));
```

## AddListItemsAsync

Adds items to the end of a list, or to the start, and returns the new length.

```csharp
await cache.AddListItemsAsync("jobs", new[] { "resize:17", "resize:18" }, TimeSpan.FromHours(1));
```

## RemoveFirstListItemAsync

Takes the first item, so a list filled at the end works as a queue. `null` when empty.

```csharp
string? job = await cache.RemoveFirstListItemAsync("jobs");
```

## RemoveLastListItemAsync

Takes the last item, so the list works as a stack.

```csharp
string? latest = await cache.RemoveLastListItemAsync("undo:ama");
```

## GetListItemsAsync

Reads items by position without removing them. Negative positions count from the end.

```csharp
IReadOnlyList<string> lastTen = await cache.GetListItemsAsync("activity:ama", start: -10);
```

## GetListLengthAsync

Reads the number of items.

```csharp
long waiting = await cache.GetListLengthAsync("jobs");
```

## TrimListAsync

Keeps only the items between two positions, such as the latest 100 after adding to the start.

```csharp
await cache.AddListItemsAsync("activity:ama", new[] { "signed-in" }, TimeSpan.FromDays(7), addToStart: true);
await cache.TrimListAsync("activity:ama", 0, 99);
```

## AddSetMembersAsync

Adds members, each kept once, and returns how many were new.

```csharp
long added = await cache.AddSetMembersAsync("online", new[] { "ama", "kofi" }, TimeSpan.FromMinutes(5));
```

## RemoveSetMembersAsync

Removes members.

```csharp
await cache.RemoveSetMembersAsync("online", new[] { "kofi" });
```

## GetSetMembersAsync

Reads every member, in no particular order.

```csharp
IReadOnlyList<string> online = await cache.GetSetMembersAsync("online");
```

## SetMemberExistsAsync

Checks whether a member is in the set.

```csharp
bool isOnline = await cache.SetMemberExistsAsync("online", "ama");
```

## GetSetLengthAsync

Reads the number of members.

```csharp
long count = await cache.GetSetLengthAsync("online");
```

## AddSortedSetMembersAsync

Adds members with scores, or replaces the scores of members there.

```csharp
await cache.AddSortedSetMembersAsync("leaderboard", new Dictionary<string, double> { ["ama"] = 120, ["kofi"] = 95 }, TimeSpan.FromDays(7));
```

## IncrementSortedSetScoreAsync

Adds to a member's score.

```csharp
double score = await cache.IncrementSortedSetScoreAsync("leaderboard", "kofi", 10, TimeSpan.FromDays(7));
```

## GetSortedSetMembersByRankAsync

Reads members by position in score order, such as a top 10.

```csharp
foreach (ManagedRedisSortedSetEntry entry in await cache.GetSortedSetMembersByRankAsync("leaderboard", 0, 9, descending: true))
    Console.WriteLine($"{entry.Member}: {entry.Score}");
```

## GetSortedSetMembersByScoreAsync

Reads members whose scores are in a range, such as events in a time window scored by Unix time, with paging.

```csharp
var lastHour = await cache.GetSortedSetMembersByScoreAsync("events",
    minimum: DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds(), take: 50);
```

## GetSortedSetRankAsync

Reads a member's position, from 0, or `null`.

```csharp
long? place = await cache.GetSortedSetRankAsync("leaderboard", "ama", descending: true);
```

## GetSortedSetScoreAsync

Reads a member's score, or `null`.

```csharp
double? points = await cache.GetSortedSetScoreAsync("leaderboard", "ama");
```

## RemoveSortedSetMembersAsync

Removes members.

```csharp
await cache.RemoveSortedSetMembersAsync("leaderboard", new[] { "kofi" });
```

## GetSortedSetLengthAsync

Reads the number of members.

```csharp
long players = await cache.GetSortedSetLengthAsync("leaderboard");
```

## AcquireLockAsync

Takes a lock so only one caller at a time does some work, such as a nightly job on several servers. It does not wait: it returns `null` when someone else holds the lock. The lock ends on its own at its expiration, so extend it for long work. Only its holder can extend or release it.

```csharp
await using ManagedRedisLock? held = await cache.AcquireLockAsync("lock:nightly-report", TimeSpan.FromMinutes(5));
if (held is null) return; // another server is doing it
await BuildReportAsync();
```

The lock lives on one node. If that node fails over before the lock is copied, another caller can take it, so do not rely on it where two holders at once would lose data.

## Not covered

| Feature | Why |
| --- | --- |
| Creating instances, databases and access policies | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.RedisEnterprise`. |
| Subscribing to channels | A long-lived connection; use `GetSubscriber()` on your `IConnectionMultiplexer`. |
| Streams, geospatial indexes, HyperLogLog and the RediSearch, RedisJSON, RedisBloom and RedisTimeSeries modules | Use the `IDatabase` of StackExchange.Redis, or NRedisStack for the modules, on the same connection. |
| Lua scripts and multi-key transactions | Keys of one transaction must share a hash slot in a clustered cache; use `IDatabase` directly where you control the keys. |
