# Vifaa Key Vault guide

One section per method of `IKeyVaultSecretClient`. In the examples, `secrets` is that interface.

## Permissions and costs

Give the identity of the application the **Key Vault Secrets User** role on the vault. It allows reading and listing secrets and nothing else. A vault that uses access policies needs the secret `get` and `list` permissions.

Key Vault is billed for each operation and throttles frequent callers, so keep a value you use often instead of reading it on every request. See [Key Vault pricing](https://azure.microsoft.com/pricing/details/key-vault/).

## Setup

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultSecretClient
using Vifaa.KeyVault.Models; // KeyVaultSecretValue

builder.Services.AddVifaa()
    .AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

Failed requests throw `AzureServiceException`. The value is read with `GetValue()`; `ToString()` and serialization leave it out. Values are not cached.

The identity of the application needs permission to get and list secrets.

[GetSecretAsync](#getsecretasync), [GetSecretIfExistsAsync](#getsecretifexistsasync), [GetSecretVersionsAsync](#getsecretversionsasync)

## GetSecretAsync

Reads the latest version, or a given one. It throws if there is none.

```csharp
KeyVaultSecretValue secret = await secrets.GetSecretAsync("database-password");
string password = secret.GetValue();
Console.WriteLine(secret); // name and version only

var pinned = await secrets.GetSecretAsync("database-password", secret.Version);
```

## GetSecretIfExistsAsync

Reads a secret, or returns `null`.

```csharp
var optional = await secrets.GetSecretIfExistsAsync("feature-key");
```

## GetSecretVersionsAsync

Lists versions without values.

```csharp
await foreach (var version in secrets.GetSecretVersionsAsync("database-password"))
    Console.WriteLine($"{version.Version} {version.CreatedOn} {version.Enabled}");
```
