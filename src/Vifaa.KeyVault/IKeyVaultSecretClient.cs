namespace Vifaa.KeyVault;

/// <summary>Reads, writes, deletes, recovers and backs up secrets in Azure Key Vault.</summary>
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

    /// <summary>
    /// The <see cref="SetSecretAsync"/> operation stores a value as a new version of a secret, creating the secret
    /// if needed.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="value">
    /// The value, at most 25 KB. It never appears in a log or an exception.
    /// </param>
    /// <param name="settings">
    /// Optional. The content type, dates, tags and whether it is enabled.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultSecretVersion"/> describing the new version, without the value.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<KeyVaultSecretVersion> SetSecretAsync(string secretName, string value, KeyVaultSecretSettings? settings = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateSecretPropertiesAsync"/> operation changes the settings of a secret version, not its
    /// value. A setting left <c>null</c> keeps its value.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="version">
    /// The version to change. The versions listing method names them; the latest comes back from the Get method.
    /// </param>
    /// <param name="settings">
    /// The settings to change.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultSecretVersion"/> with the new settings.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<KeyVaultSecretVersion> UpdateSecretPropertiesAsync(string secretName, string version, KeyVaultSecretSettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSecretsAsync"/> operation lists the secrets of the vault, with the settings of each latest
    /// version but no values.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultSecretVersion"/>, read page by page.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<KeyVaultSecretVersion> GetSecretsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteSecretAsync"/> operation deletes a secret and all its versions. With soft delete, it
    /// can be recovered until it is purged.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c> to wait until Key Vault has finished; <c>false</c>, the default, to return once it
    /// has started.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultDeletedSecret"/> describing the deleted secret.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<KeyVaultDeletedSecret> DeleteSecretAsync(string secretName, bool waitForCompletion = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedSecretAsync"/> operation reads a deleted secret, without its value.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultDeletedSecret"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<KeyVaultDeletedSecret> GetDeletedSecretAsync(string secretName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedSecretsAsync"/> operation lists the deleted secrets that can still be recovered.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultDeletedSecret"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<KeyVaultDeletedSecret> GetDeletedSecretsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PurgeDeletedSecretAsync"/> operation deletes a deleted secret for good. It cannot be
    /// recovered afterwards.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when Key Vault accepts the purge.
    /// </returns>
    /// <remarks>
    /// Purging needs its own permission. A vault with purge protection refuses it until the retention period ends.
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task PurgeDeletedSecretAsync(string secretName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RecoverDeletedSecretAsync"/> operation brings a deleted secret back, with all its versions.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c> to wait until Key Vault has finished; <c>false</c>, the default, to return once it
    /// has started.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultSecretVersion"/> describing the latest version.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<KeyVaultSecretVersion> RecoverDeletedSecretAsync(string secretName, bool waitForCompletion = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BackupSecretAsync"/> operation returns an encrypted backup of a secret and all its versions.
    /// </summary>
    /// <param name="secretName">
    /// The name of the secret: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The backup, which only Key Vault can read.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<byte[]> BackupSecretAsync(string secretName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RestoreSecretBackupAsync"/> operation restores a secret from a backup. It fails when the
    /// vault already has a secret of that name.
    /// </summary>
    /// <param name="backup">
    /// A backup made by the same kind of operation, from a vault in the same Azure geography and subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultSecretVersion"/> describing the latest restored version.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<KeyVaultSecretVersion> RestoreSecretBackupAsync(byte[] backup, CancellationToken cancellationToken = default);
}
