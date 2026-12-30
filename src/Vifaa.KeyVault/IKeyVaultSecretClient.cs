namespace Vifaa.KeyVault;

/// <summary>Reads secrets, and their versions, from Azure Key Vault.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddKeyVaultSecrets(...)</c> and inject this interface.</para>
/// <para>Vifaa never writes a secret's value to a log or an exception, and the value is read with <see cref="KeyVaultSecretValue.GetValue"/> so that loggers which read properties do not pick it up.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md">the Vifaa Key Vault guide</see>.</para>
/// </remarks>
public interface IKeyVaultSecretClient {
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
    Task<KeyVaultSecretValue> GetSecretAsync(string secretName, string? version = null, CancellationToken cancellationToken = default);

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
    Task<KeyVaultSecretValue?> GetSecretIfExistsAsync(string secretName, string? version = null, CancellationToken cancellationToken = default);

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
    IAsyncEnumerable<KeyVaultSecretVersion> GetSecretVersionsAsync(string secretName, CancellationToken cancellationToken = default);
}
