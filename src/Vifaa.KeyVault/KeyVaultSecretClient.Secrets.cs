namespace Vifaa.KeyVault;

public partial class KeyVaultSecretClient {
    /// <summary>
    /// The <see cref="GetSecretAsync"/> operation reads one secret. It throws if there is none.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="version">
    /// Optional. The version to read. The latest version is read when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultSecretValue"/> with the secret.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<KeyVaultSecretValue> GetSecretAsync(string secretName, string? version = null, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, version);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(
            () => _secretClient.GetSecretAsync(secretName, version, cancellationToken: cancellationToken),
            $"Failed to read secret '{secretName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultSecretValueMapper.ToKeyVaultSecretValue(response.Value);
    }

    /// <summary>
    /// The <see cref="GetSecretIfExistsAsync"/> operation reads one secret, if it exists.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="version">
    /// Optional. The version to read. The latest version is read when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultSecretValue"/>, or <c>null</c> if there is none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<KeyVaultSecretValue?> GetSecretIfExistsAsync(string secretName, string? version = null, CancellationToken cancellationToken = default) {
        try {
            return await GetSecretAsync(secretName, version, cancellationToken).ConfigureAwait(false);
        }
        // A wrong vault address also answers 404, and that must not look like a missing secret.
        catch (AzureServiceException error) when (error.StatusCode == 404 && error.ErrorCode == "SecretNotFound") {
            return null;
        }
    }
}
