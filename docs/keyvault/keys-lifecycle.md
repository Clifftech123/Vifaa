# Delete, recover and back up keys

This article shows how to delete, recover, purge, back up and restore keys.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultKeyClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `keys` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultKeyClient
using Vifaa.KeyVault.Models;
```

## Delete a key

`DeleteKeyAsync` deletes a key with all its versions. It can be recovered until its purge date.

```csharp
await keys.DeleteKeyAsync("old-key", waitForCompletion: true);
```

## Get a deleted key

`GetDeletedKeyAsync` reads a deleted key.

```csharp
KeyVaultDeletedKey deleted = await keys.GetDeletedKeyAsync("old-key");
```

## List deleted keys

`GetDeletedKeysAsync` lists the deleted keys that can still be recovered.

```csharp
await foreach (KeyVaultDeletedKey each in keys.GetDeletedKeysAsync())
    Console.WriteLine(each.Name);
```

## Recover a deleted key

`RecoverDeletedKeyAsync` brings back a deleted key.

```csharp
await keys.RecoverDeletedKeyAsync("old-key", waitForCompletion: true);
```

## Purge a deleted key

`PurgeDeletedKeyAsync` removes a deleted key for good. Anything encrypted with it can no longer be decrypted.

```csharp
await keys.PurgeDeletedKeyAsync("old-key");
```

## Back up a key

`BackupKeyAsync` returns an encrypted backup of a key with all its versions.

```csharp
byte[] backup = await keys.BackupKeyAsync("orders-signing");
```

## Restore a key backup

`RestoreKeyBackupAsync` restores a key backup. The key must not exist in the vault.

```csharp
KeyVaultKeyDetails restored = await keys.RestoreKeyBackupAsync(backup);
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultKeyClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultKeyClient)
