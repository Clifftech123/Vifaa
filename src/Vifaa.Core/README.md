# Vifaa.Core

Shared options, dependency injection and errors for [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

This is the main package that every Vifaa service is built on. It has no client of its own, so add it together with the [service packages](https://github.com/Clifftech123/Vifaa#packages) you need.

## Install

```sh
dotnet add package Vifaa.Core
```

## What is in it

| Type | Use |
| --- | --- |
| `AddVifaa` | Sets the storage account and retry settings once for the clients |
| `StorageOptions` | A connection string, or an account name with a key or SAS token |
| `VifaaRetryOptions` | How failed requests are retried |
| `AzureStorageException` | What the storage clients throw when a request fails, with the status and error code |
| `AzureServiceException` | What the other clients throw when a request fails |

```csharp
using Vifaa;

builder.Services.AddVifaa(options => {
    options.Storage.ConnectionString = builder.Configuration.GetConnectionString("Storage");
    options.Retry.MaxRetryAttempts = 5;
});
```

Add a service package's method, such as `.AddBlobStorage()`, to get a client.

Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
