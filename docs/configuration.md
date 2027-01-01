# Configure Vifaa and handle errors

This article shows how to load Vifaa settings from configuration, set retries, use Azure SDK clients you already have, and handle errors.

## Load settings from configuration

`AddVifaa()` takes the settings shared by every client: the storage connection and the retries. Bind them from *appsettings.json*:

```csharp
builder.Services.AddVifaa(options => builder.Configuration.GetSection("Vifaa").Bind(options))
    .AddBlobStorage()
    .AddQueueStorage();
```

```json
{
  "Vifaa": {
    "Storage": { "AccountName": "contoso" },
    "Retry": { "MaxRetryAttempts": 5 }
  }
}
```

Settings for one service go in its own `Add...()` method, such as `AddKeyVaultSecrets(options => options.VaultUri = ...)`.

Keep connection strings and keys in user secrets, environment variables or Key Vault, not in source control. A missing or invalid setting throws `ArgumentException` at startup.

## Storage settings

Blob, Queue, Table, Files and Data Lake storage share `options.Storage`. Set one way to connect:

| Setting | Use |
| --- | --- |
| `AccountName` | With [Vifaa.Identity](identity.md): sign in with a managed identity. |
| `AccountName` and `AccountKey` | The account key. |
| `ConnectionString` | A connection string, for example for Azurite. |
| `ServiceUri` and `SasToken` | A SAS token with the rights your application needs. |

## Retries

The Azure SDK retries a request that failed for a passing reason, such as a timeout or status 503, and waits longer after each attempt. `options.Retry` sets this for every client:

| Setting | Default | Meaning |
| --- | --- | --- |
| `MaxRetryAttempts` | 3 | Attempts after the first one. |
| `InitialDelay` | 1 second | The wait before the first retry. |
| `MaxDelay` | 30 seconds | The longest wait between attempts. |
| `Enabled` | `true` | `false` turns retries off. |

```csharp
builder.Services.AddVifaa(options => options.Retry = VifaaRetryOptions.Aggressive);
```

`VifaaRetryOptions.Default`, `None` and `Aggressive` are ready to use. Operations that must not run twice, such as sending a push notification, are never retried.

## Use Azure SDK clients you already have

If your application registers Azure SDK clients itself, call the `Add...()` method without settings and Vifaa uses them:

```csharp
builder.Services.AddSingleton(new BlobServiceClient(serviceUri, credential));
builder.Services.AddVifaa().AddBlobStorage();
```

Every client also has `FromClient(...)`, to wrap an SDK client without dependency injection.

## Handle errors

A failed call throws `AzureServiceException`. Storage clients throw `AzureStorageException`, which derives from it.

| Property | Holds |
| --- | --- |
| `StatusCode` | The HTTP status, such as 404 or 409. `0` if the request never reached Azure. |
| `ErrorCode` | The error code of the service, such as `BlobNotFound`. |
| `Message` | What failed, with the names involved. Never secrets or keys. |

```csharp
try
{
    await blobs.UploadBlobAsync("reports", name, content, overwrite: false, cancellationToken: cancellationToken);
}
catch (AzureStorageException error) when (error.StatusCode == 409)
{
    // A blob with that name already exists.
}
```

Invalid arguments throw `ArgumentException` or `ArgumentNullException` before any request is sent. Cancellation throws `OperationCanceledException`.

## Next steps

- [Authentication](identity.md)
- The guide of each service lists its permissions, limits and error codes.
