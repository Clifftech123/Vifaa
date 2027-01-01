namespace Vifaa.KeyVault;

public partial class KeyVaultKeyClient {
    /// <inheritdoc/>
    public async Task<KeyVaultDeletedKey> DeleteKeyAsync(string keyName, bool waitForCompletion = false, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        var failure = $"Failed to delete key '{keyName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.StartDeleteKeyAsync(keyName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultDeletedKey(operation.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultDeletedKey> GetDeletedKeyAsync(string keyName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.GetDeletedKeyAsync(keyName, cancellationToken),
            $"Failed to read deleted key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultDeletedKey(response.Value);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultDeletedKey> GetDeletedKeysAsync(CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_keyClient.GetDeletedKeysAsync(cancellationToken),
            KeyVaultKeyMapper.ToKeyVaultDeletedKey, "Failed to list the deleted keys.", cancellationToken);

    /// <inheritdoc/>
    public Task PurgeDeletedKeyAsync(string keyName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        return KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.PurgeDeletedKeyAsync(keyName, cancellationToken),
            $"Failed to purge deleted key '{keyName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> RecoverDeletedKeyAsync(string keyName, bool waitForCompletion = false, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        var failure = $"Failed to recover deleted key '{keyName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.StartRecoverDeletedKeyAsync(keyName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(operation.Value);
    }

    /// <inheritdoc/>
    public async Task<byte[]> BackupKeyAsync(string keyName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.BackupKeyAsync(keyName, cancellationToken),
            $"Failed to back up key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> RestoreKeyBackupAsync(byte[] backup, CancellationToken cancellationToken = default) {
        KeyVaultNames.RequireBackup(backup);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.RestoreKeyBackupAsync(backup, cancellationToken),
            "Failed to restore a key backup.", cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(response.Value);
    }
}
