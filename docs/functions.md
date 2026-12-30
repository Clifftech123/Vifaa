# Vifaa Functions guide

For C# function apps on the [isolated worker model](https://learn.microsoft.com/azure/azure-functions/dotnet-isolated-process-guide).

`builder.Services.AddVifaa()` and every `Add...()` method of the service packages work in a function app without this package. Add `Vifaa.Functions` to connect them with the same [connection settings](https://learn.microsoft.com/azure/azure-functions/manage-connections) that triggers and bindings use.

[Permissions and costs](#permissions-and-costs), [Connection settings](#connection-settings), [AddClientFromConnection](#addclientfromconnection), [AddVifaa](#addvifaa), [FunctionsConnection](#functionsconnection), [Limits](#limits)

## Permissions and costs

The package calls no service and adds no cost of its own. Give the identity of the app the roles of each service it uses, as that service's guide describes. A trigger can need more roles than your own code.

## Connection settings

A connection has a name. It is written in one of two ways, in application settings in Azure and in `local.settings.json` on your machine.

A connection string:

```json
{ "Values": { "OrdersBus": "<connection string>" } }
```

An identity-based connection, which has no secret:

```json
{ "Values": { "OrdersBus__fullyQualifiedNamespace": "contoso.servicebus.windows.net" } }
```

| Settings below the name | Who signs in |
| --- | --- |
| No `credential` | `DefaultAzureCredential`: your developer sign-in locally, managed identity in Azure |
| `credential` = `managedidentity` | The system-assigned identity of the app |
| and `clientId` | The user-assigned identity with that client ID |
| and `managedIdentityResourceId` | The user-assigned identity with that resource ID |

These stop the app at startup: a missing connection; both a value and settings under one name; any other `credential` value; `clientId` or `managedIdentityResourceId` without `credential`; both of them together; `clientSecret` or `tenantId`. No setting value appears in the error.

## AddClientFromConnection

Creates an Azure SDK client from a connection and registers it. The service package then uses it, so call this **before** the package's `Add...()` method.

```csharp
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;
using Vifaa;

var builder = FunctionsApplication.CreateBuilder(args);

builder.Services.AddVifaa()
    .AddClientFromConnection(builder.Configuration, "OrdersBus", connection => connection.IsIdentityBased
        ? new ServiceBusClient(connection.GetSetting("fullyQualifiedNamespace"), connection.Credential)
        : new ServiceBusClient(connection.ConnectionString))
    .AddServiceBusMessaging();

builder.Build().Run();
```

It works the same way for any client. Key Vault has no connection string, so always use the identity. `vaultUri` is a setting name you choose:

```csharp
using Azure.Security.KeyVault.Secrets;

builder.Services.AddVifaa()
    .AddClientFromConnection(builder.Configuration, "Vault",
        connection => new SecretClient(connection.GetEndpoint("vaultUri"), connection.Credential))
    .AddKeyVaultSecrets();
```

Blob Storage with an identity:

```csharp
using Azure.Storage.Blobs;

builder.Services.AddVifaa()
    .AddClientFromConnection(builder.Configuration, "Uploads", connection => connection.IsIdentityBased
        ? new BlobServiceClient(connection.GetEndpoint("blobServiceUri"), connection.Credential)
        : new BlobServiceClient(connection.ConnectionString))
    .AddBlobStorage();
```

With `HostBuilder`, call `services.AddVifaa()` inside `ConfigureServices` and pass `context.Configuration`.

## AddVifaa

`builder.AddVifaa(name)` reads a storage connection string into the shared storage settings that Blobs, Queues, Tables and Files use. The second argument sets the other shared values.

```csharp
builder.AddVifaa("StorageConnection", options => options.Retry = VifaaRetryOptions.Aggressive)
    .AddBlobStorage()
    .AddQueueStorage();
```

It needs a connection string. For an identity-based storage connection, register each SDK client with `AddClientFromConnection`.

## FunctionsConnection

What `create` receives. `ToString()` returns the name, and JSON serialization leaves out the connection string and credential.

| Member | Gives |
| --- | --- |
| `Name` | The name of the connection |
| `IsIdentityBased` | Whether to use `Credential` or `ConnectionString` |
| `ConnectionString`, `Credential` | The one that applies; the other is `null` |
| `GetSetting(key)` | A setting such as `fullyQualifiedNamespace` |
| `GetEndpoint(key)` | An HTTPS address such as `accountEndpoint`. The default key is `serviceUri`, which also stands in for `blobServiceUri`, `queueServiceUri` and `tableServiceUri` |

## Limits

- One client of each type. A second `AddClientFromConnection` for the same type is ignored. For two accounts of one service, register them yourself.
- The retry settings in `VifaaOptions` do not reach a client you create. Set them on the SDK's client options inside `create`.
- The package does not configure triggers or bindings. The Functions host reads their settings.
- `credential=managedidentity` without `clientId` or `managedIdentityResourceId` uses the system-assigned identity. The `AZURE_CLIENT_ID` setting does not change that here, although Functions applies it to its own connections.
- .NET Framework 4.8 is not supported.
