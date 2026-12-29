# Vifaa.Core

Shared contracts, options, dependency injection and errors for [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

You rarely install this package yourself. Each service package brings it in:

- [Vifaa.Blobs](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Blobs)
- [Vifaa.Queues](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Queues)
- [Vifaa.Tables](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Tables)
- [Vifaa.Files](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.Files)

## What is in it

| Type | Use |
| --- | --- |
| `AddVifaa` | Sets up the storage account and retries once for every client |
| `StorageOptions` | A connection string, or an account name with a key or SAS token |
| `RetryOptions` | How failed requests are retried |
| `AzureStorageException` | What every client throws when a request fails, with the status and error code |

```csharp
using Vifaa;

builder.Services.AddVifaa(options => {
    options.Storage.ConnectionString = builder.Configuration.GetConnectionString("Storage");
    options.Retry.MaxRetryAttempts = 5;
});
```

Add a service package's method, such as `.AddBlobStorage()`, to get a client.

Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
