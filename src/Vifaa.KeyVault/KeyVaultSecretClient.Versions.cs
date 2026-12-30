namespace Vifaa.KeyVault;

public partial class KeyVaultSecretClient {
    /// <summary>
    /// The <see cref="GetSecretVersionsAsync"/> operation returns an async sequence of the versions of a
    /// secret, without their values.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultSecretVersion"/> values.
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
    public IAsyncEnumerable<KeyVaultSecretVersion> GetSecretVersionsAsync(string secretName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(secretName, null);
        return KeyVaultRequestExecutor.StreamAsync(
            _secretClient.GetPropertiesOfSecretVersionsAsync(secretName, cancellationToken),
            KeyVaultSecretValueMapper.ToKeyVaultSecretVersion,
            $"Failed to list the versions of secret '{secretName}'.",
            cancellationToken);
    }
}
