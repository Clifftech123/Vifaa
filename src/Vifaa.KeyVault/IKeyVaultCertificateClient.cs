using System.Security.Cryptography.X509Certificates;

namespace Vifaa.KeyVault;

/// <summary>
/// Creates, imports, renews, reads, deletes and backs up certificates in Azure Key Vault, and manages their issuers
/// and contacts.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddKeyVaultCertificates(options => ...)</c> and inject this interface.</para>
/// <para>
/// Policies, issuers and contacts use the Azure SDK's <see cref="CertificatePolicy"/>, <see cref="CertificateIssuer"/>
/// and <see cref="CertificateContact"/>: they have many settings, and <see cref="CertificatePolicy.Default"/> makes a self-signed certificate.
/// </para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/keyvault.md">the Vifaa Key Vault guide</see>.</para>
/// </remarks>
public interface IKeyVaultCertificateClient {

    /// <summary>
    /// The <see cref="CreateCertificateAsync"/> operation creates a certificate, or a new version of one, with the
    /// key kept in the vault.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="policy">
    /// The subject, key, validity, issuer and renewal. <see cref="CertificatePolicy.Default"/> makes a self-signed
    /// certificate.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c>, the default, to wait until the certificate is issued; <c>false</c> to return once
    /// it has started. A certificate from a public CA can take a long time.
    /// </param>
    /// <param name="tags">
    /// Optional. Tags, at most 15.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateOperationDetails"/> with the state of the operation. When it completed,
    /// <see cref="KeyVaultCertificateOperationDetails.Certificate"/> holds the certificate.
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
    Task<KeyVaultCertificateOperationDetails> CreateCertificateAsync(string certificateName, CertificatePolicy policy, bool waitForCompletion = true, IDictionary<string, string>? tags = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetCertificateOperationAsync"/> operation reads the state of a certificate being created or
    /// renewed.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateOperationDetails"/> with the state of the operation.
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
    Task<KeyVaultCertificateOperationDetails> GetCertificateOperationAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CancelCertificateOperationAsync"/> operation asks Key Vault to stop creating or renewing a
    /// certificate.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateOperationDetails"/> with the state of the operation.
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
    Task<KeyVaultCertificateOperationDetails> CancelCertificateOperationAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteCertificateOperationAsync"/> operation removes the record of a finished or cancelled
    /// operation, so a new one can start. It does nothing if there is none.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the operation is removed.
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
    Task DeleteCertificateOperationAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="MergeCertificateAsync"/> operation completes a certificate made with the <c>Unknown</c>
    /// issuer, with the certificate a CA signed from its signing request.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="x509Certificates">
    /// The signed certificate first, then any chain, each as DER or PEM bytes.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateDetails"/> describing the completed certificate.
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
    Task<KeyVaultCertificateDetails> MergeCertificateAsync(string certificateName, IEnumerable<byte[]> x509Certificates, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetCertificateAsync"/> operation reads a certificate version with its public certificate, not
    /// its private key.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="version">
    /// Optional. The version to read. The latest is read when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateDetails"/>.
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
    Task<KeyVaultCertificateDetails> GetCertificateAsync(string certificateName, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DownloadCertificateAsync"/> operation downloads a certificate with its private key, when the
    /// key is exportable, ready to use for TLS or signing.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="version">
    /// Optional. The version to download. The latest is downloaded when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="X509Certificate2"/>. Dispose it when done.
    /// </returns>
    /// <remarks>
    /// It reads the certificate's secret, so the application needs permission to read secrets too. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<X509Certificate2> DownloadCertificateAsync(string certificateName, string? version = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetCertificatesAsync"/> operation lists the certificates of the vault, with the settings of
    /// each latest version.
    /// </summary>
    /// <param name="includePending">
    /// Optional. <c>true</c> to include certificates that are still being created.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultCertificateDetails"/>, without certificate bytes.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<KeyVaultCertificateDetails> GetCertificatesAsync(bool includePending = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetCertificateVersionsAsync"/> operation lists the versions of a certificate.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultCertificateDetails"/>, without certificate bytes.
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
    IAsyncEnumerable<KeyVaultCertificateDetails> GetCertificateVersionsAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetCertificatePolicyAsync"/> operation reads the policy that new versions and renewals of a
    /// certificate follow.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="CertificatePolicy"/>.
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
    Task<CertificatePolicy> GetCertificatePolicyAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateCertificatePolicyAsync"/> operation changes the policy that new versions and renewals
    /// of a certificate follow.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="policy">
    /// The new policy.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="CertificatePolicy"/> as stored.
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
    Task<CertificatePolicy> UpdateCertificatePolicyAsync(string certificateName, CertificatePolicy policy, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateCertificatePropertiesAsync"/> operation enables or disables a certificate version, or
    /// replaces its tags.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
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
    /// A <see cref="KeyVaultCertificateDetails"/> with the new settings.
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
    Task<KeyVaultCertificateDetails> UpdateCertificatePropertiesAsync(string certificateName, string version, KeyVaultCertificateSettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ImportCertificateAsync"/> operation imports a certificate with its private key, from a PFX or
    /// PEM file, as a new version.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="certificate">
    /// The PFX or PEM bytes, with the private key.
    /// </param>
    /// <param name="password">
    /// Optional. The password of the PFX. It never appears in a log or an exception.
    /// </param>
    /// <param name="policy">
    /// Optional. The policy to keep, such as for PEM content or renewal. Key Vault builds one from the certificate
    /// when this is not set.
    /// </param>
    /// <param name="settings">
    /// Optional. Whether it is enabled, and tags.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateDetails"/> describing the imported version.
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
    Task<KeyVaultCertificateDetails> ImportCertificateAsync(string certificateName, byte[] certificate, string? password = null, CertificatePolicy? policy = null, KeyVaultCertificateSettings? settings = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteCertificateAsync"/> operation deletes a certificate, its key and its secret. With soft
    /// delete, it can be recovered until it is purged.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c> to wait until Key Vault has finished; <c>false</c>, the default, to return once it
    /// has started.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultDeletedCertificate"/>.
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
    Task<KeyVaultDeletedCertificate> DeleteCertificateAsync(string certificateName, bool waitForCompletion = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedCertificateAsync"/> operation reads a deleted certificate.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultDeletedCertificate"/>.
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
    Task<KeyVaultDeletedCertificate> GetDeletedCertificateAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedCertificatesAsync"/> operation lists the deleted certificates that can still be
    /// recovered.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="KeyVaultDeletedCertificate"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<KeyVaultDeletedCertificate> GetDeletedCertificatesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PurgeDeletedCertificateAsync"/> operation deletes a deleted certificate for good.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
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
    Task PurgeDeletedCertificateAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RecoverDeletedCertificateAsync"/> operation brings a deleted certificate back, with its key
    /// and secret.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
    /// </param>
    /// <param name="waitForCompletion">
    /// Optional. <c>true</c> to wait until Key Vault has finished; <c>false</c>, the default, to return once it
    /// has started.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateDetails"/> describing the latest version.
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
    Task<KeyVaultCertificateDetails> RecoverDeletedCertificateAsync(string certificateName, bool waitForCompletion = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BackupCertificateAsync"/> operation returns an encrypted backup of a certificate and all its
    /// versions.
    /// </summary>
    /// <param name="certificateName">
    /// The name of the certificate: letters, numbers and hyphens.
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
    Task<byte[]> BackupCertificateAsync(string certificateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RestoreCertificateBackupAsync"/> operation restores a certificate from a backup. It fails
    /// when the vault already has a certificate of that name.
    /// </summary>
    /// <param name="backup">
    /// A backup made by the same kind of operation, from a vault in the same Azure geography and subscription.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="KeyVaultCertificateDetails"/> describing the latest restored version.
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
    Task<KeyVaultCertificateDetails> RestoreCertificateBackupAsync(byte[] backup, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateIssuerAsync"/> operation adds a certificate authority account, such as DigiCert or
    /// GlobalSign, that policies can name.
    /// </summary>
    /// <param name="issuer">
    /// The issuer: its name, provider and account.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="CertificateIssuer"/> as stored.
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
    Task<CertificateIssuer> CreateIssuerAsync(CertificateIssuer issuer, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetIssuerAsync"/> operation reads an issuer.
    /// </summary>
    /// <param name="issuerName">
    /// The name of the issuer.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="CertificateIssuer"/>.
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
    Task<CertificateIssuer> GetIssuerAsync(string issuerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateIssuerAsync"/> operation changes an issuer.
    /// </summary>
    /// <param name="issuer">
    /// The issuer, with the settings to change.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="CertificateIssuer"/> as stored.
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
    Task<CertificateIssuer> UpdateIssuerAsync(CertificateIssuer issuer, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteIssuerAsync"/> operation removes an issuer. It does nothing if there is none.
    /// </summary>
    /// <param name="issuerName">
    /// The name of the issuer.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the issuer is removed.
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
    Task DeleteIssuerAsync(string issuerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetIssuersAsync"/> operation lists the issuers of the vault, with their providers.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="IssuerProperties"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<IssuerProperties> GetIssuersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetContactsAsync"/> operation sets who Key Vault emails about certificates that are about to
    /// expire. It replaces the current contacts.
    /// </summary>
    /// <param name="contacts">
    /// The contacts, each with an email address.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The contacts as stored.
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
    Task<IReadOnlyList<CertificateContact>> SetContactsAsync(IEnumerable<CertificateContact> contacts, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetContactsAsync"/> operation reads who Key Vault emails about certificates.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The contacts.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    Task<IReadOnlyList<CertificateContact>> GetContactsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteContactsAsync"/> operation removes every certificate contact. It does nothing if there are none.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the contacts are removed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    Task DeleteContactsAsync(CancellationToken cancellationToken = default);
}
