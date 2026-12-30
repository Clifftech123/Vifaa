# Vifaa.Functions

Connect Vifaa in Azure Functions (isolated worker) with the connection settings your triggers already use. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Functions
dotnet add package Vifaa.ServiceBus # and any other service you use
```

## Register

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

For Blobs, Queues, Tables and Files with a connection string:

```csharp
builder.AddVifaa("StorageConnection").AddBlobStorage();
```

## What you can do

- Use one connection name for a trigger and for your own code
- Sign in with the system-assigned or a user-assigned managed identity, and with your own sign-in locally
- Stop the app at startup when a connection setting is missing or wrong

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/functions.md) for the settings and every method.

## Permissions and costs

The package calls no service itself. The identity of the app needs the roles of the services you use; see [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/functions.md#permissions-and-costs).

Targets .NET 8, .NET 9, .NET 10 and .NET 11. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
