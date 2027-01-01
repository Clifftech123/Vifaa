# Vifaa.KeyVault

Manage secrets, keys and certificates in Azure Key Vault, and use keys for cryptography, without logging secret values. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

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

- Read, set, list, delete, recover, purge, back up and restore secrets
- Log a secret object safely: the value is never included
- Create, import, rotate and release keys, and set rotation policies
- Encrypt, decrypt, sign, verify, wrap and unwrap with a key that never leaves the vault
- Create, import, renew and download certificates, with issuers and contacts

See the [guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md) for every method with an example.

## Permissions and costs

See [the guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md#permissions-and-costs) for the roles the application needs and how the service is billed.

## Errors

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

## Connecting

Set `VaultUri`. The application signs in with `DefaultAzureCredential`, which uses managed identity in Azure. A configured Azure SDK client also works.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
