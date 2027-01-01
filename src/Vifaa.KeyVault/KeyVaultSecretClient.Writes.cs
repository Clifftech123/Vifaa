namespace Vifaa.KeyVault;

public partial class KeyVaultSecretClient {
    // Key Vault allows at most 15 tags on an object.
    private const int MaxTags = 15;

    /// <inheritdoc/>
    public async Task<KeyVaultSecretVersion> SetSecretAsync(string secretName, string value, KeyVaultSecretSettings? settings = null, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        if (value == null) throw new ArgumentNullException(nameof(value));
        RequireSettings(settings);
        var secret = new KeyVaultSecret(secretName, value);
        if (settings != null) KeyVaultSecretValueMapper.Apply(settings, secret.Properties);
        // The message names the secret only: the value never reaches an exception.
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.SetSecretAsync(secret, cancellationToken),
            $"Failed to set secret '{secretName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultSecretVersion(response.Value.Properties);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultSecretVersion> UpdateSecretPropertiesAsync(string secretName, string version, KeyVaultSecretSettings settings, CancellationToken cancellationToken = default) {
        Guard.NotBlank(version, nameof(version));
        KeyVaultNames.Require(secretName, version);
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        RequireSettings(settings);
        // The SDK finds the secret by its id, which must name the version.
        var properties = new SecretProperties(new Uri(_secretClient.VaultUri, $"secrets/{secretName}/{version}"));
        KeyVaultSecretValueMapper.Apply(settings, properties);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.UpdateSecretPropertiesAsync(properties, cancellationToken),
            $"Failed to update secret '{secretName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultSecretVersion(response.Value);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultSecretVersion> GetSecretsAsync(CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_secretClient.GetPropertiesOfSecretsAsync(cancellationToken),
            KeyVaultSecretValueMapper.ToKeyVaultSecretVersion, "Failed to list the secrets.", cancellationToken);

    /// <inheritdoc/>
    public async Task<KeyVaultDeletedSecret> DeleteSecretAsync(string secretName, bool waitForCompletion = false, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        var failure = $"Failed to delete secret '{secretName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.StartDeleteSecretAsync(secretName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultDeletedSecret(operation.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultDeletedSecret> GetDeletedSecretAsync(string secretName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.GetDeletedSecretAsync(secretName, cancellationToken),
            $"Failed to read deleted secret '{secretName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultDeletedSecret(response.Value);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultDeletedSecret> GetDeletedSecretsAsync(CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_secretClient.GetDeletedSecretsAsync(cancellationToken),
            KeyVaultSecretValueMapper.ToKeyVaultDeletedSecret, "Failed to list the deleted secrets.", cancellationToken);

    /// <inheritdoc/>
    public Task PurgeDeletedSecretAsync(string secretName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        return KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.PurgeDeletedSecretAsync(secretName, cancellationToken),
            $"Failed to purge deleted secret '{secretName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultSecretVersion> RecoverDeletedSecretAsync(string secretName, bool waitForCompletion = false, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        var failure = $"Failed to recover deleted secret '{secretName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.StartRecoverDeletedSecretAsync(secretName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultSecretVersion(operation.Value);
    }

    /// <inheritdoc/>
    public async Task<byte[]> BackupSecretAsync(string secretName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.BackupSecretAsync(secretName, cancellationToken),
            $"Failed to back up secret '{secretName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultSecretVersion> RestoreSecretBackupAsync(byte[] backup, CancellationToken cancellationToken = default) {
        KeyVaultNames.RequireBackup(backup);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _secretClient.RestoreSecretBackupAsync(backup, cancellationToken),
            "Failed to restore a secret backup.", cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultSecretVersion(response.Value);
    }

    private static void RequireSettings(KeyVaultSecretSettings? settings) {
        if (settings?.Tags is { } tags && tags.Count > MaxTags)
            throw new ArgumentException($"A secret has at most {MaxTags} tags.", nameof(settings));
        if (settings is { NotBefore: { } notBefore, ExpiresOn: { } expiresOn } && expiresOn <= notBefore)
            throw new ArgumentException("ExpiresOn must be after NotBefore.", nameof(settings));
    }
}
