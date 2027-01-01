# Create and manage keys

A key is an RSA or elliptic curve key whose private part never leaves the vault. This article shows how to create, import, list, rotate and release keys.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultKeyClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `keys` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultKeyClient
using Vifaa.KeyVault.Models;
```

## Set up the key client

`IKeyVaultKeyClient` creates and manages keys and uses them for cryptography. The private part of a key never leaves the vault; Key Vault does the work with it.

```csharp
using Azure.Security.KeyVault.Keys; // JsonWebKey, KeyRotationPolicy

builder.Services.AddVifaa()
    .AddKeyVaultKeys(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

Operations that use only the public key, such as encrypting with RSA or verifying, run in the application when it may read the key, which saves requests. Otherwise Key Vault runs them.

## Create a key

`CreateKeyAsync` creates a key, or a new version of one. RSA keys default to 2048 bits; EC keys to the P-256 curve. The HSM types need the Premium tier.

```csharp
KeyVaultKeyDetails key = await keys.CreateKeyAsync("orders-signing", KeyVaultKeyType.Ec,
    new KeyVaultKeySettings { CurveName = "P-384", Operations = KeyVaultKeyOperations.Sign | KeyVaultKeyOperations.Verify });
```

## Import a key

`ImportKeyAsync` imports a key you hold, such as from another system. Set `hardwareProtected` to keep it in an HSM.

```csharp
using var rsa = RSA.Create(3072);
KeyVaultKeyDetails imported = await keys.ImportKeyAsync("legacy-rsa", new JsonWebKey(rsa, includePrivateParameters: true));
```

## Get a key

`GetKeyAsync` reads a key's settings and public part, the latest version or a given one.

```csharp
KeyVaultKeyDetails key = await keys.GetKeyAsync("orders-signing");
JsonWebKey publicKey = key.PublicKey;
```

## List keys

`GetKeysAsync` lists every key of the vault.

```csharp
await foreach (KeyVaultKeyDetails each in keys.GetKeysAsync())
    Console.WriteLine($"{each.Name} {each.KeyType}");
```

## List the versions of a key

`GetKeyVersionsAsync` lists the versions of a key.

```csharp
await foreach (KeyVaultKeyDetails version in keys.GetKeyVersionsAsync("orders-signing"))
    Console.WriteLine($"{version.Version} {version.CreatedOn}");
```

## Update key properties

`UpdateKeyPropertiesAsync` changes the settings of one version, such as its allowed operations or expiry. Size and curve cannot change.

```csharp
await keys.UpdateKeyPropertiesAsync("orders-signing", key.Version, new KeyVaultKeySettings { Enabled = false });
```

## Rotate a key

`RotateKeyAsync` creates a new version of a key now, with the same settings.

```csharp
KeyVaultKeyDetails rotated = await keys.RotateKeyAsync("orders-signing");
```

## Get the rotation policy

`GetKeyRotationPolicyAsync` reads when a key is rotated and when Key Vault warns before it expires.

```csharp
KeyRotationPolicy policy = await keys.GetKeyRotationPolicyAsync("orders-signing");
```

## Set the rotation policy

`SetKeyRotationPolicyAsync` has Key Vault rotate a key on its own.

```csharp
var policy = new KeyRotationPolicy { ExpiresIn = "P1Y" };
policy.LifetimeActions.Add(new KeyRotationLifetimeAction(KeyRotationPolicyAction.Rotate) { TimeBeforeExpiry = "P30D" });
await keys.SetKeyRotationPolicyAsync("orders-signing", policy);
```

## Release a key

`ReleaseKeyAsync` releases an exportable key to a confidential environment that proves itself with an attestation token. The key needs a release policy.

```csharp
string releasedKey = await keys.ReleaseKeyAsync("cvm-disk-key", attestationToken);
```

## Get random bytes

`GetRandomBytesAsync` returns 1 to 128 random bytes from a Managed HSM.

```csharp
byte[] nonce = await keys.GetRandomBytesAsync(32);
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultKeyClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultKeyClient)
