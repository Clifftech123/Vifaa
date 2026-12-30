# Vifaa.KeyVault

Read versioned secrets from Azure Key Vault without logging their values. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.KeyVault
```

## Register

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultSecretClient
using Vifaa.KeyVault.Models; // KeyVaultSecretValue

builder.Services.AddVifaa()
    .AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

## Use

```csharp
using Vifaa.KeyVault;

public sealed class DatabaseSettings(IKeyVaultSecretClient secrets)
{
    public async Task<string> GetPasswordAsync(CancellationToken cancellationToken)
    {
        var secret = await secrets.GetSecretAsync("database-password", cancellationToken: cancellationToken);
        return secret.GetValue();
    }
}
```

## What you can do

- Read the latest or a given version
- List the versions of a secret without their values
- Log a secret object safely: the value is never included

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

## Connecting

Set `VaultUri`. The application signs in with `DefaultAzureCredential`, which uses managed identity in Azure. A configured Azure SDK client also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
