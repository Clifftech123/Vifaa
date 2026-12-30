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
