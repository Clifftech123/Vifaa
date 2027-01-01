namespace Vifaa.KeyVault.Internal;

/// <summary>Turns SDK secrets into Vifaa's types.</summary>
internal static class KeyVaultSecretValueMapper {
    internal static KeyVaultSecretValue ToKeyVaultSecretValue(KeyVaultSecret secret) =>
        Fill(new KeyVaultSecretValue(secret.Value ?? string.Empty), secret.Properties);

    internal static KeyVaultSecretVersion ToKeyVaultSecretVersion(SecretProperties properties) =>
        Fill(new KeyVaultSecretVersion(), properties);

    internal static KeyVaultDeletedSecret ToKeyVaultDeletedSecret(DeletedSecret secret) {
        var deleted = Fill(new KeyVaultDeletedSecret(), secret.Properties);
        deleted.DeletedOn = secret.DeletedOn;
        deleted.ScheduledPurgeDate = secret.ScheduledPurgeDate;
        return deleted;
    }

    // Copies only what is set, so a setting left null keeps its value in the vault.
    internal static void Apply(KeyVaultSecretSettings settings, SecretProperties properties) {
        if (settings.Enabled != null) properties.Enabled = settings.Enabled;
        if (settings.ContentType != null) properties.ContentType = settings.ContentType;
        if (settings.NotBefore != null) properties.NotBefore = settings.NotBefore;
        if (settings.ExpiresOn != null) properties.ExpiresOn = settings.ExpiresOn;
        if (settings.Tags != null) {
            properties.Tags.Clear();
            foreach (var tag in settings.Tags) properties.Tags[tag.Key] = tag.Value;
        }
    }

    private static T Fill<T>(T target, SecretProperties properties) where T : KeyVaultSecretVersion {
        target.Name = properties.Name;
        target.Version = properties.Version ?? string.Empty;
        target.Enabled = properties.Enabled;
        target.ContentType = properties.ContentType;
        target.NotBefore = properties.NotBefore;
        target.ExpiresOn = properties.ExpiresOn;
        target.CreatedOn = properties.CreatedOn;
        target.Tags = new Dictionary<string, string>(properties.Tags);
        return target;
    }
}
