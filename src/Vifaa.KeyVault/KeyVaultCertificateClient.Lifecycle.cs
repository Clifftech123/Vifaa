namespace Vifaa.KeyVault;

public partial class KeyVaultCertificateClient {
    /// <inheritdoc/>
    public async Task<KeyVaultDeletedCertificate> DeleteCertificateAsync(string certificateName, bool waitForCompletion = false, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var failure = $"Failed to delete certificate '{certificateName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.StartDeleteCertificateAsync(certificateName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultDeletedCertificate(operation.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultDeletedCertificate> GetDeletedCertificateAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetDeletedCertificateAsync(certificateName, cancellationToken),
            $"Failed to read deleted certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultDeletedCertificate(response.Value);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultDeletedCertificate> GetDeletedCertificatesAsync(CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_certificateClient.GetDeletedCertificatesAsync(false, cancellationToken),
            KeyVaultCertificateMapper.ToKeyVaultDeletedCertificate, "Failed to list the deleted certificates.", cancellationToken);

    /// <inheritdoc/>
    public Task PurgeDeletedCertificateAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        return KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.PurgeDeletedCertificateAsync(certificateName, cancellationToken),
            $"Failed to purge deleted certificate '{certificateName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateDetails> RecoverDeletedCertificateAsync(string certificateName, bool waitForCompletion = false, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var failure = $"Failed to recover deleted certificate '{certificateName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.StartRecoverDeletedCertificateAsync(certificateName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateDetails(operation.Value);
    }

    /// <inheritdoc/>
    public async Task<byte[]> BackupCertificateAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.BackupCertificateAsync(certificateName, cancellationToken),
            $"Failed to back up certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateDetails> RestoreCertificateBackupAsync(byte[] backup, CancellationToken cancellationToken = default) {
        KeyVaultNames.RequireBackup(backup);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.RestoreCertificateBackupAsync(backup, cancellationToken),
            "Failed to restore a certificate backup.", cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateDetails(response.Value);
    }
}
