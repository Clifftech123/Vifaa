# Vifaa Key Vault guide

One section per method of `IKeyVaultSecretClient`, `IKeyVaultKeyClient` and `IKeyVaultCertificateClient`. In the examples, `secrets`, `keys` and `certificates` are those interfaces.

## Permissions and costs

Give the identity of the application only the role it needs, on the vault:

| To | Role |
| --- | --- |
| Read and list secrets | **Key Vault Secrets User** |
| Also set, delete, recover, back up and restore secrets | **Key Vault Secrets Officer** |
| Encrypt, decrypt, sign, verify, wrap and unwrap | **Key Vault Crypto User** |
| Create, rotate, import, delete and back up keys | **Key Vault Crypto Officer** |
| Read certificates | **Key Vault Certificate User** |
| Create, import and manage certificates, issuers and contacts | **Key Vault Certificates Officer** |
| Purge deleted items | The **Officer** role of that kind, on a vault without purge protection |
| Release a key | **Key Vault Crypto Service Release User** |

A vault that uses access policies needs the matching permissions instead, such as secret `get` and `list`.

Key Vault is billed for each operation and throttles frequent callers, so keep a value you use often instead of reading it on every request. See [Key Vault pricing](https://azure.microsoft.com/pricing/details/key-vault/).

## Setup

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultSecretClient
using Vifaa.KeyVault.Models; // KeyVaultSecretValue, KeyVaultKeyDetails, KeyVaultCertificateDetails

builder.Services.AddVifaa()
    .AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

Failed requests throw `AzureServiceException`. The value is read with `GetValue()`; `ToString()` and serialization leave it out. Values are not cached.


**Secrets:** [GetSecretAsync](#getsecretasync), [GetSecretIfExistsAsync](#getsecretifexistsasync), [GetSecretVersionsAsync](#getsecretversionsasync), [SetSecretAsync](#setsecretasync), [UpdateSecretPropertiesAsync](#updatesecretpropertiesasync), [GetSecretsAsync](#getsecretsasync), [DeleteSecretAsync](#deletesecretasync), [GetDeletedSecretAsync](#getdeletedsecretasync), [GetDeletedSecretsAsync](#getdeletedsecretsasync), [PurgeDeletedSecretAsync](#purgedeletedsecretasync), [RecoverDeletedSecretAsync](#recoverdeletedsecretasync), [BackupSecretAsync](#backupsecretasync), [RestoreSecretBackupAsync](#restoresecretbackupasync)

**Keys:** see [Keys](#keys). **Certificates:** see [Certificates](#certificates).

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

## SetSecretAsync

Stores a new version of a secret, creating the secret if needed. The settings are optional: up to 15 tags, a content type, and the times it becomes valid and expires.

```csharp
KeyVaultSecretVersion stored = await secrets.SetSecretAsync("database-password", newPassword,
    new KeyVaultSecretSettings { ContentType = "text/plain", ExpiresOn = DateTimeOffset.UtcNow.AddDays(90) });
```

## UpdateSecretPropertiesAsync

Changes the settings of one version without changing its value, such as to turn it off. The version is required: Key Vault changes one version at a time.

```csharp
await secrets.UpdateSecretPropertiesAsync("database-password", stored.Version, new KeyVaultSecretSettings { Enabled = false });
```

## GetSecretsAsync

Lists every secret of the vault, with the settings of its latest version and no values.

```csharp
await foreach (KeyVaultSecretVersion secret in secrets.GetSecretsAsync())
    Console.WriteLine($"{secret.Name} expires {secret.ExpiresOn}");
```

## DeleteSecretAsync

Deletes a secret with all its versions. With soft delete, which every vault has, it can be recovered until its purge date. Set `waitForCompletion` to return only when the delete is done, such as before creating it again.

```csharp
KeyVaultDeletedSecret deleted = await secrets.DeleteSecretAsync("old-api-key", waitForCompletion: true);
Console.WriteLine($"Purged on {deleted.ScheduledPurgeDate}");
```

## GetDeletedSecretAsync

Reads a deleted secret.

```csharp
KeyVaultDeletedSecret deleted = await secrets.GetDeletedSecretAsync("old-api-key");
```

## GetDeletedSecretsAsync

Lists the deleted secrets that can still be recovered.

```csharp
await foreach (KeyVaultDeletedSecret each in secrets.GetDeletedSecretsAsync())
    Console.WriteLine(each.Name);
```

## PurgeDeletedSecretAsync

Removes a deleted secret for good, before its purge date. A vault with purge protection refuses it.

```csharp
await secrets.PurgeDeletedSecretAsync("old-api-key");
```

## RecoverDeletedSecretAsync

Brings back a deleted secret with all its versions.

```csharp
await secrets.RecoverDeletedSecretAsync("old-api-key", waitForCompletion: true);
```

## BackupSecretAsync

Returns an encrypted backup of a secret with all its versions. It can be restored only in a vault of the same subscription and geography.

```csharp
byte[] backup = await secrets.BackupSecretAsync("database-password");
```

## RestoreSecretBackupAsync

Restores a backup. The secret must not exist in the vault.

```csharp
KeyVaultSecretVersion restored = await secrets.RestoreSecretBackupAsync(backup);
```

## Keys

`IKeyVaultKeyClient` creates and manages keys and uses them for cryptography. The private part of a key never leaves the vault; Key Vault does the work with it.

```csharp
using Azure.Security.KeyVault.Keys; // JsonWebKey, KeyRotationPolicy

builder.Services.AddVifaa()
    .AddKeyVaultKeys(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

Operations that use only the public key, such as encrypting with RSA or verifying, run in the application when it may read the key, which saves requests. Otherwise Key Vault runs them.

[CreateKeyAsync](#createkeyasync), [GetKeyAsync](#getkeyasync), [GetKeysAsync](#getkeysasync), [GetKeyVersionsAsync](#getkeyversionsasync), [UpdateKeyPropertiesAsync](#updatekeypropertiesasync), [ImportKeyAsync](#importkeyasync), [RotateKeyAsync](#rotatekeyasync), [GetKeyRotationPolicyAsync](#getkeyrotationpolicyasync), [SetKeyRotationPolicyAsync](#setkeyrotationpolicyasync), [ReleaseKeyAsync](#releasekeyasync), [GetRandomBytesAsync](#getrandombytesasync), [DeleteKeyAsync](#deletekeyasync), [GetDeletedKeyAsync](#getdeletedkeyasync), [GetDeletedKeysAsync](#getdeletedkeysasync), [PurgeDeletedKeyAsync](#purgedeletedkeyasync), [RecoverDeletedKeyAsync](#recoverdeletedkeyasync), [BackupKeyAsync](#backupkeyasync), [RestoreKeyBackupAsync](#restorekeybackupasync)

**Cryptography:** [EncryptAsync](#encryptasync), [DecryptAsync](#decryptasync), [SignDataAsync](#signdataasync), [VerifyDataAsync](#verifydataasync), [SignDigestAsync](#signdigestasync), [VerifyDigestAsync](#verifydigestasync), [WrapKeyAsync](#wrapkeyasync), [UnwrapKeyAsync](#unwrapkeyasync)

## CreateKeyAsync

Creates a key, or a new version of one. RSA keys default to 2048 bits; EC keys to the P-256 curve. The HSM types need the Premium tier.

```csharp
KeyVaultKeyDetails key = await keys.CreateKeyAsync("orders-signing", KeyVaultKeyType.Ec,
    new KeyVaultKeySettings { CurveName = "P-384", Operations = KeyVaultKeyOperations.Sign | KeyVaultKeyOperations.Verify });
```

## GetKeyAsync

Reads a key's settings and public part, the latest version or a given one.

```csharp
KeyVaultKeyDetails key = await keys.GetKeyAsync("orders-signing");
JsonWebKey publicKey = key.PublicKey;
```

## GetKeysAsync

Lists every key of the vault.

```csharp
await foreach (KeyVaultKeyDetails each in keys.GetKeysAsync())
    Console.WriteLine($"{each.Name} {each.KeyType}");
```

## GetKeyVersionsAsync

Lists the versions of a key.

```csharp
await foreach (KeyVaultKeyDetails version in keys.GetKeyVersionsAsync("orders-signing"))
    Console.WriteLine($"{version.Version} {version.CreatedOn}");
```

## UpdateKeyPropertiesAsync

Changes the settings of one version, such as its allowed operations or expiry. Size and curve cannot change.

```csharp
await keys.UpdateKeyPropertiesAsync("orders-signing", key.Version, new KeyVaultKeySettings { Enabled = false });
```

## ImportKeyAsync

Imports a key you hold, such as from another system. Set `hardwareProtected` to keep it in an HSM.

```csharp
using var rsa = RSA.Create(3072);
KeyVaultKeyDetails imported = await keys.ImportKeyAsync("legacy-rsa", new JsonWebKey(rsa, includePrivateParameters: true));
```

## RotateKeyAsync

Creates a new version of a key now, with the same settings.

```csharp
KeyVaultKeyDetails rotated = await keys.RotateKeyAsync("orders-signing");
```

## GetKeyRotationPolicyAsync

Reads when a key is rotated and when Key Vault warns before it expires.

```csharp
KeyRotationPolicy policy = await keys.GetKeyRotationPolicyAsync("orders-signing");
```

## SetKeyRotationPolicyAsync

Has Key Vault rotate a key on its own.

```csharp
var policy = new KeyRotationPolicy { ExpiresIn = "P1Y" };
policy.LifetimeActions.Add(new KeyRotationLifetimeAction(KeyRotationPolicyAction.Rotate) { TimeBeforeExpiry = "P30D" });
await keys.SetKeyRotationPolicyAsync("orders-signing", policy);
```

## ReleaseKeyAsync

Releases an exportable key to a confidential environment that proves itself with an attestation token. The key needs a release policy.

```csharp
string releasedKey = await keys.ReleaseKeyAsync("cvm-disk-key", attestationToken);
```

## GetRandomBytesAsync

Returns 1 to 128 random bytes from a Managed HSM.

```csharp
byte[] nonce = await keys.GetRandomBytesAsync(32);
```

## DeleteKeyAsync

Deletes a key with all its versions. It can be recovered until its purge date.

```csharp
await keys.DeleteKeyAsync("old-key", waitForCompletion: true);
```

## GetDeletedKeyAsync

Reads a deleted key.

```csharp
KeyVaultDeletedKey deleted = await keys.GetDeletedKeyAsync("old-key");
```

## GetDeletedKeysAsync

Lists the deleted keys that can still be recovered.

```csharp
await foreach (KeyVaultDeletedKey each in keys.GetDeletedKeysAsync())
    Console.WriteLine(each.Name);
```

## PurgeDeletedKeyAsync

Removes a deleted key for good. Anything encrypted with it can no longer be decrypted.

```csharp
await keys.PurgeDeletedKeyAsync("old-key");
```

## RecoverDeletedKeyAsync

Brings back a deleted key.

```csharp
await keys.RecoverDeletedKeyAsync("old-key", waitForCompletion: true);
```

## BackupKeyAsync

Returns an encrypted backup of a key with all its versions.

```csharp
byte[] backup = await keys.BackupKeyAsync("orders-signing");
```

## RestoreKeyBackupAsync

Restores a key backup. The key must not exist in the vault.

```csharp
KeyVaultKeyDetails restored = await keys.RestoreKeyBackupAsync(backup);
```

## EncryptAsync

Encrypts a small value with an RSA key, such as a data encryption key. RSA-OAEP-256 is the default. For larger data, encrypt it with your own AES key and wrap that key.

```csharp
KeyVaultCryptographyResult encrypted = await keys.EncryptAsync("orders-data", Encoding.UTF8.GetBytes("4111-1111"));
string keyVersionToStore = encrypted.KeyVersion;
```

## DecryptAsync

Decrypts with the key. Pass the version used to encrypt, because a rotated key has a new one.

```csharp
byte[] plaintext = await keys.DecryptAsync("orders-data", encrypted.Value, version: keyVersionToStore);
```

## SignDataAsync

Hashes data and signs the hash.

```csharp
KeyVaultCryptographyResult signature = await keys.SignDataAsync("orders-signing", payload, KeyVaultSignatureAlgorithm.Es384);
```

## VerifyDataAsync

Checks a signature of data.

```csharp
bool valid = await keys.VerifyDataAsync("orders-signing", payload, signature.Value, KeyVaultSignatureAlgorithm.Es384, signature.KeyVersion);
```

## SignDigestAsync

Signs a hash you computed. Its length must match the algorithm, such as 32 bytes for RS256.

```csharp
byte[] digest = SHA256.HashData(payload);
KeyVaultCryptographyResult signature = await keys.SignDigestAsync("release-signing", digest, KeyVaultSignatureAlgorithm.Rs256);
```

## VerifyDigestAsync

Checks a signature of a hash.

```csharp
bool valid = await keys.VerifyDigestAsync("release-signing", digest, signature.Value, KeyVaultSignatureAlgorithm.Rs256);
```

## WrapKeyAsync

Encrypts a data encryption key with the vault key, for envelope encryption.

```csharp
byte[] dataKey = RandomNumberGenerator.GetBytes(32);
KeyVaultCryptographyResult wrapped = await keys.WrapKeyAsync("orders-kek", dataKey);
```

## UnwrapKeyAsync

Decrypts a wrapped data encryption key.

```csharp
byte[] dataKey = await keys.UnwrapKeyAsync("orders-kek", wrapped.Value, version: wrapped.KeyVersion);
```

## Certificates

`IKeyVaultCertificateClient` creates, imports, renews and downloads certificates. Policies, issuers and contacts use the Azure SDK types.

```csharp
using Azure.Security.KeyVault.Certificates; // CertificatePolicy, CertificateIssuer, CertificateContact

builder.Services.AddVifaa()
    .AddKeyVaultCertificates(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

[CreateCertificateAsync](#createcertificateasync), [GetCertificateOperationAsync](#getcertificateoperationasync), [CancelCertificateOperationAsync](#cancelcertificateoperationasync), [DeleteCertificateOperationAsync](#deletecertificateoperationasync), [MergeCertificateAsync](#mergecertificateasync), [GetCertificateAsync](#getcertificateasync), [DownloadCertificateAsync](#downloadcertificateasync), [GetCertificatesAsync](#getcertificatesasync), [GetCertificateVersionsAsync](#getcertificateversionsasync), [GetCertificatePolicyAsync](#getcertificatepolicyasync), [UpdateCertificatePolicyAsync](#updatecertificatepolicyasync), [UpdateCertificatePropertiesAsync](#updatecertificatepropertiesasync), [ImportCertificateAsync](#importcertificateasync), [DeleteCertificateAsync](#deletecertificateasync), [GetDeletedCertificateAsync](#getdeletedcertificateasync), [GetDeletedCertificatesAsync](#getdeletedcertificatesasync), [PurgeDeletedCertificateAsync](#purgedeletedcertificateasync), [RecoverDeletedCertificateAsync](#recoverdeletedcertificateasync), [BackupCertificateAsync](#backupcertificateasync), [RestoreCertificateBackupAsync](#restorecertificatebackupasync)

**Issuers and contacts:** [CreateIssuerAsync](#createissuerasync), [GetIssuerAsync](#getissuerasync), [UpdateIssuerAsync](#updateissuerasync), [DeleteIssuerAsync](#deleteissuerasync), [GetIssuersAsync](#getissuersasync), [SetContactsAsync](#setcontactsasync), [GetContactsAsync](#getcontactsasync), [DeleteContactsAsync](#deletecontactsasync)

## CreateCertificateAsync

Creates a certificate, or a new version of one. A self-signed one is ready in seconds; one from a certificate authority can take much longer. By default it waits until the operation ends.

```csharp
var policy = new CertificatePolicy(WellKnownIssuerNames.Self, "CN=api.contoso.com") { ValidityInMonths = 12 };
KeyVaultCertificateOperationDetails operation = await certificates.CreateCertificateAsync("api-tls", policy);
Console.WriteLine(operation.Status);
```

## GetCertificateOperationAsync

Reads the operation that is creating a certificate, such as after calling `CreateCertificateAsync` without waiting.

```csharp
KeyVaultCertificateOperationDetails operation = await certificates.GetCertificateOperationAsync("api-tls");
```

## CancelCertificateOperationAsync

Asks to stop creating a certificate.

```csharp
await certificates.CancelCertificateOperationAsync("api-tls");
```

## DeleteCertificateOperationAsync

Deletes the operation of a certificate once it is no longer needed. It does nothing if there is none.

```csharp
await certificates.DeleteCertificateOperationAsync("api-tls");
```

## MergeCertificateAsync

Completes a certificate created with an `Unknown` issuer: send the CSR from the operation to your authority, then merge the certificate it returns.

```csharp
byte[] signedByAuthority = await File.ReadAllBytesAsync("api-tls.cer");
KeyVaultCertificateDetails merged = await certificates.MergeCertificateAsync("api-tls", new[] { signedByAuthority });
```

## GetCertificateAsync

Reads a certificate's settings and public part, the latest version or a given one.

```csharp
KeyVaultCertificateDetails certificate = await certificates.GetCertificateAsync("api-tls");
Console.WriteLine($"{certificate.Thumbprint} expires {certificate.ExpiresOn}");
```

## DownloadCertificateAsync

Downloads a certificate with its private key, when the policy allows export. It needs permission to read the secret of the certificate, such as **Key Vault Secrets User**. Dispose it when done.

```csharp
using X509Certificate2 tls = await certificates.DownloadCertificateAsync("api-tls");
```

## GetCertificatesAsync

Lists the certificates of the vault. Include the ones still being created with `includePending`.

```csharp
await foreach (KeyVaultCertificateDetails each in certificates.GetCertificatesAsync())
    Console.WriteLine($"{each.Name} {each.ExpiresOn}");
```

## GetCertificateVersionsAsync

Lists the versions of a certificate.

```csharp
await foreach (KeyVaultCertificateDetails version in certificates.GetCertificateVersionsAsync("api-tls"))
    Console.WriteLine(version.Version);
```

## GetCertificatePolicyAsync

Reads the policy used for the next version.

```csharp
CertificatePolicy policy = await certificates.GetCertificatePolicyAsync("api-tls");
```

## UpdateCertificatePolicyAsync

Changes the policy, such as when to renew. It applies to the next version.

```csharp
policy.LifetimeActions.Clear();
policy.LifetimeActions.Add(new LifetimeAction(CertificatePolicyAction.AutoRenew) { DaysBeforeExpiry = 30 });
await certificates.UpdateCertificatePolicyAsync("api-tls", policy);
```

## UpdateCertificatePropertiesAsync

Turns one version on or off, or changes its tags.

```csharp
await certificates.UpdateCertificatePropertiesAsync("api-tls", certificate.Version, new KeyVaultCertificateSettings { Enabled = false });
```

## ImportCertificateAsync

Imports a PFX or PEM certificate with its private key.

```csharp
byte[] pfx = await File.ReadAllBytesAsync("api-tls.pfx");
KeyVaultCertificateDetails imported = await certificates.ImportCertificateAsync("api-tls", pfx, password: pfxPassword);
```

## DeleteCertificateAsync

Deletes a certificate with its key and secret. It can be recovered until its purge date.

```csharp
await certificates.DeleteCertificateAsync("old-tls", waitForCompletion: true);
```

## GetDeletedCertificateAsync

Reads a deleted certificate.

```csharp
KeyVaultDeletedCertificate deleted = await certificates.GetDeletedCertificateAsync("old-tls");
```

## GetDeletedCertificatesAsync

Lists the deleted certificates that can still be recovered.

```csharp
await foreach (KeyVaultDeletedCertificate each in certificates.GetDeletedCertificatesAsync())
    Console.WriteLine(each.Name);
```

## PurgeDeletedCertificateAsync

Removes a deleted certificate for good.

```csharp
await certificates.PurgeDeletedCertificateAsync("old-tls");
```

## RecoverDeletedCertificateAsync

Brings back a deleted certificate.

```csharp
await certificates.RecoverDeletedCertificateAsync("old-tls", waitForCompletion: true);
```

## BackupCertificateAsync

Returns an encrypted backup of a certificate with all its versions.

```csharp
byte[] backup = await certificates.BackupCertificateAsync("api-tls");
```

## RestoreCertificateBackupAsync

Restores a certificate backup. The certificate must not exist in the vault.

```csharp
KeyVaultCertificateDetails restored = await certificates.RestoreCertificateBackupAsync(backup);
```

## CreateIssuerAsync

Stores the account details of a certificate authority that Key Vault works with, such as DigiCert or GlobalSign.

```csharp
var issuer = new CertificateIssuer("digicert", "DigiCert") { AccountId = accountId, Password = apiKey };
await certificates.CreateIssuerAsync(issuer);
```

## GetIssuerAsync

Reads an issuer.

```csharp
CertificateIssuer issuer = await certificates.GetIssuerAsync("digicert");
```

## UpdateIssuerAsync

Changes an issuer, such as its credentials.

```csharp
issuer.Password = newApiKey;
await certificates.UpdateIssuerAsync(issuer);
```

## DeleteIssuerAsync

Deletes an issuer. It does nothing if there is none.

```csharp
await certificates.DeleteIssuerAsync("digicert");
```

## GetIssuersAsync

Lists the issuers of the vault.

```csharp
await foreach (IssuerProperties each in certificates.GetIssuersAsync())
    Console.WriteLine($"{each.Name} {each.Provider}");
```

## SetContactsAsync

Replaces the people Key Vault emails about expiring certificates.

```csharp
await certificates.SetContactsAsync(new[] { new CertificateContact { Name = "Platform team", Email = "platform@contoso.com" } });
```

## GetContactsAsync

Reads the contacts.

```csharp
IReadOnlyList<CertificateContact> contacts = await certificates.GetContactsAsync();
```

## DeleteContactsAsync

Removes every contact.

```csharp
await certificates.DeleteContactsAsync();
```

## Not covered

| Feature | Why |
| --- | --- |
| Creating vaults, networking and role assignments | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.KeyVault`. |
| AES-GCM and AES-CBC encryption, and AES key wrap, with Managed HSM `oct` keys | They need the initialization vector and authentication tag options; use the Azure SDK `CryptographyClient` for them. |
| Managed HSM administration: security domain, full backups and local role assignments | The separate `Azure.Security.KeyVault.Administration` package. |

