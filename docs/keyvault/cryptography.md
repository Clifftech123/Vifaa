# Encrypt, sign and wrap with a key

This article shows how to encrypt and decrypt, sign and verify, and wrap and unwrap other keys with a key that never leaves the vault.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultKeyClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `keys` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultKeyClient
using Vifaa.KeyVault.Models;
```

## Encrypt

`EncryptAsync` encrypts a small value with an RSA key, such as a data encryption key. RSA-OAEP-256 is the default. For larger data, encrypt it with your own AES key and wrap that key.

```csharp
KeyVaultCryptographyResult encrypted = await keys.EncryptAsync("orders-data", Encoding.UTF8.GetBytes("4111-1111"));
string keyVersionToStore = encrypted.KeyVersion;
```

## Decrypt

`DecryptAsync` decrypts with the key. Pass the version used to encrypt, because a rotated key has a new one.

```csharp
byte[] plaintext = await keys.DecryptAsync("orders-data", encrypted.Value, version: keyVersionToStore);
```

## Sign data

`SignDataAsync` hashes data and signs the hash.

```csharp
KeyVaultCryptographyResult signature = await keys.SignDataAsync("orders-signing", payload, KeyVaultSignatureAlgorithm.Es384);
```

## Verify data

`VerifyDataAsync` checks a signature of data.

```csharp
bool valid = await keys.VerifyDataAsync("orders-signing", payload, signature.Value, KeyVaultSignatureAlgorithm.Es384, signature.KeyVersion);
```

## Sign a digest

`SignDigestAsync` signs a hash you computed. Its length must match the algorithm, such as 32 bytes for RS256.

```csharp
byte[] digest = SHA256.HashData(payload);
KeyVaultCryptographyResult signature = await keys.SignDigestAsync("release-signing", digest, KeyVaultSignatureAlgorithm.Rs256);
```

## Verify a digest

`VerifyDigestAsync` checks a signature of a hash.

```csharp
bool valid = await keys.VerifyDigestAsync("release-signing", digest, signature.Value, KeyVaultSignatureAlgorithm.Rs256);
```

## Wrap a key

`WrapKeyAsync` encrypts a data encryption key with the vault key, for envelope encryption.

```csharp
byte[] dataKey = RandomNumberGenerator.GetBytes(32);
KeyVaultCryptographyResult wrapped = await keys.WrapKeyAsync("orders-kek", dataKey);
```

## Unwrap a key

`UnwrapKeyAsync` decrypts a wrapped data encryption key.

```csharp
byte[] dataKey = await keys.UnwrapKeyAsync("orders-kek", wrapped.Value, version: wrapped.KeyVersion);
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultKeyClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultKeyClient)
