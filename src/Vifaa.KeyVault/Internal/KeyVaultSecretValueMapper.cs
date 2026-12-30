namespace Vifaa.KeyVault.Internal;

/// <summary>Turns SDK secrets into Vifaa's types.</summary>
internal static class KeyVaultSecretValueMapper {
    internal static KeyVaultSecretValue ToKeyVaultSecretValue(KeyVaultSecret secret) =>
        Fill(new KeyVaultSecretValue(secret.Value ?? string.Empty), secret.Properties);

    internal static KeyVaultSecretVersion ToKeyVaultSecretVersion(SecretProperties properties) =>
        Fill(new KeyVaultSecretVersion(), properties);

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
