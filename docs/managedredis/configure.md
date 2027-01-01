# Connect and configure Managed Redis

This article shows how to connect to Azure Managed Redis, how the connection, retries and cancellation behave, and which error codes to expect.

## Register the client

```csharp
using Vifaa;
using Vifaa.ManagedRedis;        // IManagedRedisCacheClient
using Vifaa.ManagedRedis.Models; // ManagedRedisCacheResult

builder.Services.AddVifaa()
    .AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
```

The endpoint is on the **Overview** page of the instance. Port 10000 is used when you give none, which is the port of every Azure Managed Redis instance.

`Endpoint` signs in with `DefaultAzureCredential`, and the token is renewed before it expires. To choose the managed identity yourself, add [Vifaa.Identity](../identity.md). To use an access key, set `ConnectionString` instead and keep it out of source control:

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

## Connection

- The first operation opens the connection, and all operations share it. If that fails, the next operation tries again. After that, a lost connection is restored in the background.
- The connection always uses TLS. An instance that is set to non-TLS access only is not supported.
- The OSS, Enterprise and non-clustered policies all work without a setting. With the OSS policy the application also connects to ports in the 85XX range, so a firewall must allow them.

## Retries

The settings in `VifaaOptions.Retry` apply to connecting and to commands that failed for a passing reason, such as a timeout. The wait between attempts is `InitialDelay` and up to half a second more, and never longer than `MaxDelay`. It does not grow.

One attempt can take 5 seconds, so with the default of 3 retries a call can take over 20 seconds while Redis does not answer. Use fewer retries when the application should go on quickly without the cache:

```csharp
builder.Services.AddVifaa(options => options.Retry = VifaaRetryOptions.None)
    .AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
```

`VifaaOptions.Retry` is shared by every client added to the same registration.

## Cancellation

Redis commands cannot be called back. A token that is cancelled before the command is sent stops it. After that, cancelling only ends the wait, and a write or delete may still happen.

## Errors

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

## Next steps

- [Azure Managed Redis overview](index.md)
- [Permissions, costs and limits](limits.md)
