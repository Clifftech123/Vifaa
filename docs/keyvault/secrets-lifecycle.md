# Delete, recover and back up secrets

With soft delete, a deleted secret can be recovered until it is purged. This article shows how to delete, recover, purge, back up and restore secrets.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultSecretClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `secrets` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultSecretClient
using Vifaa.KeyVault.Models; // KeyVaultSecretValue, KeyVaultKeyDetails, KeyVaultCertificateDetails
```

## Delete a secret

`DeleteSecretAsync` deletes a secret with all its versions. With soft delete, which every vault has, it can be recovered until its purge date. Set `waitForCompletion` to return only when the delete is done, such as before creating it again.

```csharp
KeyVaultDeletedSecret deleted = await secrets.DeleteSecretAsync("old-api-key", waitForCompletion: true);
Console.WriteLine($"Purged on {deleted.ScheduledPurgeDate}");
```

## Get a deleted secret

`GetDeletedSecretAsync` reads a deleted secret.

```csharp
KeyVaultDeletedSecret deleted = await secrets.GetDeletedSecretAsync("old-api-key");
```

## List deleted secrets

`GetDeletedSecretsAsync` lists the deleted secrets that can still be recovered.

```csharp
await foreach (KeyVaultDeletedSecret each in secrets.GetDeletedSecretsAsync())
    Console.WriteLine(each.Name);
```

## Recover a deleted secret

`RecoverDeletedSecretAsync` brings back a deleted secret with all its versions.

```csharp
await secrets.RecoverDeletedSecretAsync("old-api-key", waitForCompletion: true);
```

## Purge a deleted secret

`PurgeDeletedSecretAsync` removes a deleted secret for good, before its purge date. A vault with purge protection refuses it.

```csharp
await secrets.PurgeDeletedSecretAsync("old-api-key");
```

## Back up a secret

`BackupSecretAsync` returns an encrypted backup of a secret with all its versions. It can be restored only in a vault of the same subscription and geography.

```csharp
byte[] backup = await secrets.BackupSecretAsync("database-password");
```

## Restore a secret backup

`RestoreSecretBackupAsync` restores a backup. The secret must not exist in the vault.

```csharp
KeyVaultSecretVersion restored = await secrets.RestoreSecretBackupAsync(backup);
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultSecretClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultSecretClient)
