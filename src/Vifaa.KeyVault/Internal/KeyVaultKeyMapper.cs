namespace Vifaa.KeyVault.Internal;

/// <summary>Turns SDK keys into <see cref="KeyVaultKeyDetails"/>, and Vifaa settings into SDK options.</summary>
internal static class KeyVaultKeyMapper {
    // The SDK has no named value for "export", which the service documents for keys with a release policy.
    private static readonly (KeyVaultKeyOperations Flag, KeyOperation Operation)[] s_operations = [
        (KeyVaultKeyOperations.Encrypt, KeyOperation.Encrypt), (KeyVaultKeyOperations.Decrypt, KeyOperation.Decrypt),
        (KeyVaultKeyOperations.Sign, KeyOperation.Sign), (KeyVaultKeyOperations.Verify, KeyOperation.Verify),
        (KeyVaultKeyOperations.WrapKey, KeyOperation.WrapKey), (KeyVaultKeyOperations.UnwrapKey, KeyOperation.UnwrapKey),
        (KeyVaultKeyOperations.Import, KeyOperation.Import), (KeyVaultKeyOperations.Export, new KeyOperation("export"))
    ];

    internal static KeyVaultKeyDetails ToKeyVaultKeyDetails(KeyVaultKey key) {
        var details = Fill(new KeyVaultKeyDetails(), key.Properties);
        Complete(details, key);
        return details;
    }

    internal static KeyVaultKeyDetails ToKeyVaultKeyDetails(KeyProperties properties) => Fill(new KeyVaultKeyDetails(), properties);

    internal static KeyVaultDeletedKey ToKeyVaultDeletedKey(DeletedKey key) {
        var deleted = Fill(new KeyVaultDeletedKey(), key.Properties);
        Complete(deleted, key);
        deleted.DeletedOn = key.DeletedOn;
        deleted.ScheduledPurgeDate = key.ScheduledPurgeDate;
        return deleted;
    }

    internal static List<KeyOperation> ToKeyOperations(KeyVaultKeyOperations operations) =>
        s_operations.Where(pair => operations.HasFlag(pair.Flag)).Select(pair => pair.Operation).ToList();

    internal static void Apply(KeyVaultKeySettings settings, KeyProperties properties) {
        if (settings.Enabled != null) properties.Enabled = settings.Enabled;
        if (settings.NotBefore != null) properties.NotBefore = settings.NotBefore;
        if (settings.ExpiresOn != null) properties.ExpiresOn = settings.ExpiresOn;
        if (settings.Tags != null) {
            properties.Tags.Clear();
            foreach (var tag in settings.Tags) properties.Tags[tag.Key] = tag.Value;
        }
    }

    internal static void Apply(KeyVaultKeySettings settings, CreateKeyOptions options) {
        options.Enabled = settings.Enabled;
        options.NotBefore = settings.NotBefore;
        options.ExpiresOn = settings.ExpiresOn;
        if (settings.Tags != null)
            foreach (var tag in settings.Tags) options.Tags[tag.Key] = tag.Value;
        if (settings.Operations is { } operations)
            foreach (var operation in ToKeyOperations(operations)) options.KeyOperations.Add(operation);
    }

    // Only the public part is kept: Key Vault never returns a private part, but a JsonWebKey can hold one.
    private static void Complete(KeyVaultKeyDetails details, KeyVaultKey key) {
        details.KeyType = key.KeyType.ToString();
        details.PublicKey = key.Key;
        var operations = KeyVaultKeyOperations.None;
        foreach (var (flag, operation) in s_operations)
            if (key.KeyOperations.Contains(operation)) operations |= flag;
        details.Operations = operations;
    }

    private static T Fill<T>(T target, KeyProperties properties) where T : KeyVaultKeyDetails {
        target.Name = properties.Name;
        target.Version = properties.Version ?? string.Empty;
        target.Id = properties.Id;
        target.Enabled = properties.Enabled;
        target.NotBefore = properties.NotBefore;
        target.ExpiresOn = properties.ExpiresOn;
        target.CreatedOn = properties.CreatedOn;
        target.UpdatedOn = properties.UpdatedOn;
        target.Exportable = properties.Exportable;
        target.Managed = properties.Managed;
        target.Tags = new Dictionary<string, string>(properties.Tags);
        return target;
    }
}
