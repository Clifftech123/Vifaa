namespace Vifaa.KeyVault;

/// <summary>
/// Creates, reads, rotates, deletes and backs up keys in Azure Key Vault or a Managed HSM, and uses them to encrypt,
/// sign and wrap. Private keys never leave the vault.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddKeyVaultKeys(options => ...)</c> and inject this interface.</para>
/// <para>
/// Encrypting and verifying with an RSA or elliptic curve key may run locally with the public key, when the
/// application may read it; decrypting, signing and unwrapping always run in the vault.
/// </para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md">the Vifaa Key Vault guide</see>.</para>
/// </remarks>
public interface IKeyVaultKeyClient {

    /// <summary>
    /// The <see cref="CreateKeyAsync"/> operation creates a key, or a new version of one, inside the vault. The
    /// private part never leaves it.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="keyType">
    /// Optional. The kind of key. The default is <see cref="KeyVaultKeyType.Rsa"/>.
    /// </param>
    /// <param name="settings">
    /// Optional. The size or curve, the allowed operations, dates and tags.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultKeyDetails"/> with the new version and its public part.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="keyType"/> is not one of the defined values.
    /// </exception>
    Task<KeyVaultKeyDetails> CreateKeyAsync(string keyName, KeyVaultKeyType keyType = KeyVaultKeyType.Rsa, KeyVaultKeySettings? settings = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetKeyAsync"/> operation reads a key version and its public part.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="version">
    /// Optional. The version to read. The latest is read when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultKeyDetails"/>.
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
    Task<KeyVaultKeyDetails> GetKeyAsync(string keyName, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetKeysAsync"/> operation lists the keys of the vault, with the settings of each latest
    /// version.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultKeyDetails"/>, without key material.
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
    IAsyncEnumerable<KeyVaultKeyDetails> GetKeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetKeyVersionsAsync"/> operation lists the versions of a key.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultKeyDetails"/>, without key material.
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
    IAsyncEnumerable<KeyVaultKeyDetails> GetKeyVersionsAsync(string keyName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateKeyPropertiesAsync"/> operation changes the settings of a key version. A setting left
    /// <c>null</c> keeps its value; the size and curve cannot change.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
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
    /// A <see cref="KeyVaultKeyDetails"/> with the new settings.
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
    Task<KeyVaultKeyDetails> UpdateKeyPropertiesAsync(string keyName, string version, KeyVaultKeySettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ImportKeyAsync"/> operation imports a key made elsewhere, with its private part, as a new
    /// version.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="key">
    /// The key, as a JSON Web Key with its private part.
    /// </param>
    /// <param name="hardwareProtected">
    /// Optional. <c>true</c> to keep it in a hardware security module.
    /// </param>
    /// <param name="settings">
    /// Optional. Dates, tags and whether it is enabled. Size and curve come from the key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultKeyDetails"/> describing the imported version.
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
    Task<KeyVaultKeyDetails> ImportKeyAsync(string keyName, JsonWebKey key, bool hardwareProtected = false, KeyVaultKeySettings? settings = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RotateKeyAsync"/> operation creates a new version of a key now, with the settings of its
    /// rotation policy.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultKeyDetails"/> describing the new version.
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
    Task<KeyVaultKeyDetails> RotateKeyAsync(string keyName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetKeyRotationPolicyAsync"/> operation reads when a key rotates by itself and when Key Vault
    /// warns before it expires.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="KeyRotationPolicy"/> of the key.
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
    Task<KeyRotationPolicy> GetKeyRotationPolicyAsync(string keyName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetKeyRotationPolicyAsync"/> operation sets when a key rotates by itself and when Key Vault
    /// warns before it expires.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="policy">
    /// The policy. Key Vault needs at least 7 days between rotations.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="KeyRotationPolicy"/> as stored.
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
    Task<KeyRotationPolicy> SetKeyRotationPolicyAsync(string keyName, KeyRotationPolicy policy, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseKeyAsync"/> operation releases an exportable key to a trusted environment whose
    /// attestation matches the key's release policy.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="targetAttestationToken">
    /// The attestation token of the environment that receives the key.
    /// </param>
    /// <param name="version">
    /// Optional. The version to release. The latest is released when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The signed release response, with the key encrypted for the target environment.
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
    Task<string> ReleaseKeyAsync(string keyName, string targetAttestationToken, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRandomBytesAsync"/> operation returns random bytes from the hardware security module.
    /// Managed HSM only.
    /// </summary>
    /// <param name="count">
    /// How many bytes: 1 to 128.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The random bytes.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="count"/> is not from 1 to 128.
    /// </exception>
    Task<byte[]> GetRandomBytesAsync(int count, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteKeyAsync"/> operation deletes a key and all its versions. With soft delete, it can be
    /// recovered until it is purged.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c> to wait until Key Vault has finished; <c>false</c>, the default, to return once it
    /// has started.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultDeletedKey"/> describing the deleted key.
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
    Task<KeyVaultDeletedKey> DeleteKeyAsync(string keyName, bool waitForCompletion = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedKeyAsync"/> operation reads a deleted key.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultDeletedKey"/>.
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
    Task<KeyVaultDeletedKey> GetDeletedKeyAsync(string keyName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedKeysAsync"/> operation lists the deleted keys that can still be recovered.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultDeletedKey"/>.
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
    IAsyncEnumerable<KeyVaultDeletedKey> GetDeletedKeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PurgeDeletedKeyAsync"/> operation deletes a deleted key for good. Data it encrypted can no
    /// longer be decrypted.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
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
    Task PurgeDeletedKeyAsync(string keyName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RecoverDeletedKeyAsync"/> operation brings a deleted key back, with all its versions.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c> to wait until Key Vault has finished; <c>false</c>, the default, to return once it
    /// has started.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultKeyDetails"/> describing the latest version.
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
    Task<KeyVaultKeyDetails> RecoverDeletedKeyAsync(string keyName, bool waitForCompletion = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BackupKeyAsync"/> operation returns an encrypted backup of a key and all its versions.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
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
    Task<byte[]> BackupKeyAsync(string keyName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RestoreKeyBackupAsync"/> operation restores a key from a backup. It fails when the vault
    /// already has a key of that name.
    /// </summary>
    /// <param name="backup">
    /// A backup made by the same kind of operation, from a vault in the same Azure geography and subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultKeyDetails"/> describing the latest restored version.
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
    Task<KeyVaultKeyDetails> RestoreKeyBackupAsync(byte[] backup, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="EncryptAsync"/> operation encrypts a small value, such as a data key, with an RSA key. RSA
    /// takes at most a few hundred bytes.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="plaintext">
    /// The value to encrypt.
    /// </param>
    /// <param name="algorithm">
    /// Optional. The algorithm. The default is <see cref="KeyVaultEncryptionAlgorithm.RsaOaep256"/>.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set; decrypting needs the version that
    /// encrypted.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCryptographyResult"/> with the ciphertext and the key version used.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<KeyVaultCryptographyResult> EncryptAsync(string keyName, byte[] plaintext, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DecryptAsync"/> operation decrypts a value encrypted with an RSA key. It always runs in the
    /// vault.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="ciphertext">
    /// The ciphertext.
    /// </param>
    /// <param name="algorithm">
    /// Optional. The algorithm. The default is <see cref="KeyVaultEncryptionAlgorithm.RsaOaep256"/>.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set; decrypting needs the version that
    /// encrypted.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The plaintext.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<byte[]> DecryptAsync(string keyName, byte[] ciphertext, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SignDataAsync"/> operation hashes data with the hash of the algorithm, then signs the hash in
    /// the vault.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="data">
    /// The data to sign.
    /// </param>
    /// <param name="algorithm">
    /// The algorithm, which must match the key: RS or PS for RSA, the ES of the curve for elliptic curve keys.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCryptographyResult"/> with the signature and the key version used.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<KeyVaultCryptographyResult> SignDataAsync(string keyName, byte[] data, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="VerifyDataAsync"/> operation checks a signature of data.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="data">
    /// The data that was signed.
    /// </param>
    /// <param name="signature">
    /// The signature.
    /// </param>
    /// <param name="algorithm">
    /// The algorithm, which must match the key: RS or PS for RSA, the ES of the curve for elliptic curve keys.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when the signature is valid; otherwise <c>false</c>.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<bool> VerifyDataAsync(string keyName, byte[] data, byte[] signature, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SignDigestAsync"/> operation signs a hash the application already computed, with the hash of
    /// the algorithm.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="digest">
    /// The hash, such as 32 bytes of SHA-256 for RS256.
    /// </param>
    /// <param name="algorithm">
    /// The algorithm, which must match the key: RS or PS for RSA, the ES of the curve for elliptic curve keys.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCryptographyResult"/> with the signature and the key version used.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<KeyVaultCryptographyResult> SignDigestAsync(string keyName, byte[] digest, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="VerifyDigestAsync"/> operation checks a signature of a hash.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="digest">
    /// The hash that was signed.
    /// </param>
    /// <param name="signature">
    /// The signature.
    /// </param>
    /// <param name="algorithm">
    /// The algorithm, which must match the key: RS or PS for RSA, the ES of the curve for elliptic curve keys.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when the signature is valid; otherwise <c>false</c>.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<bool> VerifyDigestAsync(string keyName, byte[] digest, byte[] signature, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="WrapKeyAsync"/> operation encrypts another key, such as an AES data key, with an RSA key
    /// (envelope encryption).
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="key">
    /// The key to wrap.
    /// </param>
    /// <param name="algorithm">
    /// Optional. The algorithm. The default is <see cref="KeyVaultEncryptionAlgorithm.RsaOaep256"/>.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set; decrypting needs the version that
    /// encrypted.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCryptographyResult"/> with the wrapped key and the key version used.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<KeyVaultCryptographyResult> WrapKeyAsync(string keyName, byte[] key, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UnwrapKeyAsync"/> operation decrypts a wrapped key. It always runs in the vault.
    /// </summary>
    /// <param name="keyName">
    /// The name of the key: letters, numbers and hyphens.
    /// </param>
    /// <param name="wrappedKey">
    /// The wrapped key.
    /// </param>
    /// <param name="algorithm">
    /// Optional. The algorithm. The default is <see cref="KeyVaultEncryptionAlgorithm.RsaOaep256"/>.
    /// </param>
    /// <param name="version">
    /// Optional. The key version. The latest is used when this is not set; decrypting needs the version that
    /// encrypted.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The unwrapped key.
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
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not one of the defined values.
    /// </exception>
    Task<byte[]> UnwrapKeyAsync(string keyName, byte[] wrappedKey, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default);
}
