# Read and write secrets

A secret is a value such as a password or connection string, kept with every version. This article shows how to read secrets and their versions, set them and change their properties.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultSecretClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `secrets` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultSecretClient
using Vifaa.KeyVault.Models; // KeyVaultSecretValue, KeyVaultKeyDetails, KeyVaultCertificateDetails
```

## Get a secret

`GetSecretAsync` reads the latest version, or a given one. It throws if there is none.

```csharp
KeyVaultSecretValue secret = await secrets.GetSecretAsync("database-password");
string password = secret.GetValue();
Console.WriteLine(secret); // name and version only

var pinned = await secrets.GetSecretAsync("database-password", secret.Version);
```

## Get a secret if it exists

`GetSecretIfExistsAsync` reads a secret, or returns `null`.

```csharp
var optional = await secrets.GetSecretIfExistsAsync("feature-key");
```

## List the versions of a secret

`GetSecretVersionsAsync` lists versions without values.

```csharp
await foreach (var version in secrets.GetSecretVersionsAsync("database-password"))
    Console.WriteLine($"{version.Version} {version.CreatedOn} {version.Enabled}");
```

## List secrets

`GetSecretsAsync` lists every secret of the vault, with the settings of its latest version and no values.

```csharp
await foreach (KeyVaultSecretVersion secret in secrets.GetSecretsAsync())
    Console.WriteLine($"{secret.Name} expires {secret.ExpiresOn}");
```

## Set a secret

`SetSecretAsync` stores a new version of a secret, creating the secret if needed. The settings are optional: up to 15 tags, a content type, and the times it becomes valid and expires.

```csharp
KeyVaultSecretVersion stored = await secrets.SetSecretAsync("database-password", newPassword,
    new KeyVaultSecretSettings { ContentType = "text/plain", ExpiresOn = DateTimeOffset.UtcNow.AddDays(90) });
```

## Update secret properties

`UpdateSecretPropertiesAsync` changes the settings of one version without changing its value, such as to turn it off. The version is required: Key Vault changes one version at a time.

```csharp
await secrets.UpdateSecretPropertiesAsync("database-password", stored.Version, new KeyVaultSecretSettings { Enabled = false });
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultSecretClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultSecretClient)
