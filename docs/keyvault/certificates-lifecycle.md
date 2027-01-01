# Delete, recover and back up certificates

This article shows how to delete, recover, purge, back up and restore certificates.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultCertificateClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `certificates` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultCertificateClient
using Vifaa.KeyVault.Models;
```

## Delete a certificate

`DeleteCertificateAsync` deletes a certificate with its key and secret. It can be recovered until its purge date.

```csharp
await certificates.DeleteCertificateAsync("old-tls", waitForCompletion: true);
```

## Get a deleted certificate

`GetDeletedCertificateAsync` reads a deleted certificate.

```csharp
KeyVaultDeletedCertificate deleted = await certificates.GetDeletedCertificateAsync("old-tls");
```

## List deleted certificates

`GetDeletedCertificatesAsync` lists the deleted certificates that can still be recovered.

```csharp
await foreach (KeyVaultDeletedCertificate each in certificates.GetDeletedCertificatesAsync())
    Console.WriteLine(each.Name);
```

## Recover a deleted certificate

`RecoverDeletedCertificateAsync` brings back a deleted certificate.

```csharp
await certificates.RecoverDeletedCertificateAsync("old-tls", waitForCompletion: true);
```

## Purge a deleted certificate

`PurgeDeletedCertificateAsync` removes a deleted certificate for good.

```csharp
await certificates.PurgeDeletedCertificateAsync("old-tls");
```

## Back up a certificate

`BackupCertificateAsync` returns an encrypted backup of a certificate with all its versions.

```csharp
byte[] backup = await certificates.BackupCertificateAsync("api-tls");
```

## Restore a certificate backup

`RestoreCertificateBackupAsync` restores a certificate backup. The certificate must not exist in the vault.

```csharp
KeyVaultCertificateDetails restored = await certificates.RestoreCertificateBackupAsync(backup);
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultCertificateClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultCertificateClient)
