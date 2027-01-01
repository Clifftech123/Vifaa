# Azure Key Vault for .NET with Vifaa

`Vifaa.KeyVault` gives your application three injectable clients for Azure Key Vault. `IKeyVaultSecretClient` reads and manages secrets without logging their values. `IKeyVaultKeyClient` manages keys and uses them for cryptography. `IKeyVaultCertificateClient` creates, imports, renews and downloads certificates. You don't need to install `Azure.Security.KeyVault.Secrets` beside it.

[Documentation](https://clifftech123.github.io/Vifaa/docs/keyvault/) | [API reference](https://clifftech123.github.io/Vifaa/api/Vifaa.KeyVault.IKeyVaultSecretClient.html) | [Source](https://github.com/Clifftech123/Vifaa/tree/main/src/Vifaa.KeyVault) | [Package](https://www.nuget.org/packages/Vifaa.KeyVault)

## Getting started

### Install the package

```sh
dotnet add package Vifaa.KeyVault
```

### Prerequisites

- .NET 8 or later, or any platform that supports .NET Standard 2.1.
- An [Azure key vault](https://learn.microsoft.com/azure/key-vault/general/quick-create-portal) that uses Azure role-based access control.

### Register the client

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultSecretClient
using Vifaa.KeyVault.Models; // KeyVaultSecretValue

builder.Services.AddVifaa()
    .AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

For keys and certificates, register their clients as well:

```csharp
builder.Services.AddVifaa()
    .AddKeyVaultKeys(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"))
    .AddKeyVaultCertificates(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

The clients sign in with the managed identity from `Vifaa.Identity`, or with the default Azure credential. Key Vault has no access keys, so there is nothing secret to store.

## Key concepts

- **Secrets, keys and certificates.** A vault holds secrets (values), keys (used for cryptography inside the vault) and certificates (a key and an X.509 certificate together).
- **Versions.** Each change creates a new version. Reads return the latest one unless you name a version.
- **Soft delete.** A deleted item can be recovered until it is purged or its retention period ends.
- **No secrets in logs.** Secret values, passwords and private keys never appear in messages, logs or `ToString()`.

## Examples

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

## Troubleshooting

Failed requests, including sign-in failures, throw `AzureServiceException`, in the `Vifaa` namespace. A failed sign-in has the error code `AuthenticationFailed`.

An invalid name or argument throws `ArgumentException` before any request is sent. See [Configuration and errors](https://clifftech123.github.io/Vifaa/docs/configuration.html).

## Next steps

- [Read and write secrets](https://clifftech123.github.io/Vifaa/docs/keyvault/secrets.html)
- [Delete, recover and back up secrets](https://clifftech123.github.io/Vifaa/docs/keyvault/secrets-lifecycle.html)
- [Create and manage keys](https://clifftech123.github.io/Vifaa/docs/keyvault/keys.html)
- [Delete, recover and back up keys](https://clifftech123.github.io/Vifaa/docs/keyvault/keys-lifecycle.html)
- [Permissions, costs and limits](https://clifftech123.github.io/Vifaa/docs/keyvault/limits.html)

Vifaa is released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).
