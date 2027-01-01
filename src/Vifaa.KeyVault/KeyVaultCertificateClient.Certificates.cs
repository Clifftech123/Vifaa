using System.Security.Cryptography.X509Certificates;

namespace Vifaa.KeyVault;

public partial class KeyVaultCertificateClient {
    /// <inheritdoc/>
    public async Task<KeyVaultCertificateOperationDetails> CreateCertificateAsync(string certificateName, CertificatePolicy policy, bool waitForCompletion = true, IDictionary<string, string>? tags = null, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        if (policy == null) throw new ArgumentNullException(nameof(policy));
        RequireTags(tags, nameof(tags));
        var failure = $"Failed to create certificate '{certificateName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(
            () => _certificateClient.StartCreateCertificateAsync(certificateName, policy, enabled: null, tags, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        // A certificate from a public CA can take days; a self-signed one takes seconds.
        if (waitForCompletion)
            await KeyVaultRequestExecutor.ExecuteAsync(async () => await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false),
                failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateOperationDetails(operation);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateOperationDetails> GetCertificateOperationAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetCertificateOperationAsync(certificateName, cancellationToken),
            $"Failed to read the pending operation of certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateOperationDetails(operation);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateOperationDetails> CancelCertificateOperationAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var failure = $"Failed to cancel the pending operation of certificate '{certificateName}'.";
        var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetCertificateOperationAsync(certificateName, cancellationToken),
            failure, cancellationToken).ConfigureAwait(false);
        await KeyVaultRequestExecutor.ExecuteAsync(() => operation.CancelAsync(cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateOperationDetails(operation);
    }

    /// <inheritdoc/>
    public async Task DeleteCertificateOperationAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var failure = $"Failed to delete the pending operation of certificate '{certificateName}'.";
        await IgnoreMissingAsync(async () => {
            var operation = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetCertificateOperationAsync(certificateName, cancellationToken),
                failure, cancellationToken).ConfigureAwait(false);
            await KeyVaultRequestExecutor.ExecuteAsync(() => operation.DeleteAsync(cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateDetails> MergeCertificateAsync(string certificateName, IEnumerable<byte[]> x509Certificates, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        if (x509Certificates == null) throw new ArgumentNullException(nameof(x509Certificates));
        var chain = x509Certificates.ToList();
        if (chain.Count == 0 || chain.Any(certificate => certificate == null || certificate.Length == 0))
            throw new ArgumentException("Give the signed certificate, and any chain, as non-empty DER or PEM bytes.", nameof(x509Certificates));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(
            () => _certificateClient.MergeCertificateAsync(new MergeCertificateOptions(certificateName, chain), cancellationToken),
            $"Failed to merge the signed certificate into '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateDetails(response.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateDetails> GetCertificateAsync(string certificateName, string? version = null, CancellationToken cancellationToken = default) {
        RequireName(certificateName, version);
        var failure = $"Failed to read certificate '{certificateName}'.";
        var certificate = version == null
            ? (await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetCertificateAsync(certificateName, cancellationToken), failure, cancellationToken).ConfigureAwait(false)).Value
            : (await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetCertificateVersionAsync(certificateName, version, cancellationToken), failure, cancellationToken).ConfigureAwait(false)).Value;
        return KeyVaultCertificateMapper.ToKeyVaultCertificateDetails(certificate);
    }

    /// <inheritdoc/>
    public async Task<X509Certificate2> DownloadCertificateAsync(string certificateName, string? version = null, CancellationToken cancellationToken = default) {
        RequireName(certificateName, version);
        var options = new DownloadCertificateOptions(certificateName) { Version = version };
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.DownloadCertificateAsync(options, cancellationToken),
            $"Failed to download certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultCertificateDetails> GetCertificatesAsync(bool includePending = false, CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_certificateClient.GetPropertiesOfCertificatesAsync(includePending, cancellationToken),
            KeyVaultCertificateMapper.ToKeyVaultCertificateDetails, "Failed to list the certificates.", cancellationToken);

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultCertificateDetails> GetCertificateVersionsAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        return KeyVaultRequestExecutor.StreamAsync(_certificateClient.GetPropertiesOfCertificateVersionsAsync(certificateName, cancellationToken),
            KeyVaultCertificateMapper.ToKeyVaultCertificateDetails, $"Failed to list the versions of certificate '{certificateName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CertificatePolicy> GetCertificatePolicyAsync(string certificateName, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetCertificatePolicyAsync(certificateName, cancellationToken),
            $"Failed to read the policy of certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<CertificatePolicy> UpdateCertificatePolicyAsync(string certificateName, CertificatePolicy policy, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        if (policy == null) throw new ArgumentNullException(nameof(policy));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.UpdateCertificatePolicyAsync(certificateName, policy, cancellationToken),
            $"Failed to update the policy of certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateDetails> UpdateCertificatePropertiesAsync(string certificateName, string version, KeyVaultCertificateSettings settings, CancellationToken cancellationToken = default) {
        Guard.NotBlank(version, nameof(version));
        RequireName(certificateName, version);
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        RequireTags(settings.Tags, nameof(settings));
        var properties = new CertificateProperties(new Uri(_certificateClient.VaultUri, $"certificates/{certificateName}/{version}"));
        KeyVaultCertificateMapper.Apply(settings, properties);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.UpdateCertificatePropertiesAsync(properties, cancellationToken),
            $"Failed to update certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateDetails(response.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCertificateDetails> ImportCertificateAsync(string certificateName, byte[] certificate, string? password = null, CertificatePolicy? policy = null, KeyVaultCertificateSettings? settings = null, CancellationToken cancellationToken = default) {
        RequireName(certificateName);
        if (certificate == null) throw new ArgumentNullException(nameof(certificate));
        if (certificate.Length == 0) throw new ArgumentException("The certificate is empty.", nameof(certificate));
        RequireTags(settings?.Tags, nameof(settings));
        var options = new ImportCertificateOptions(certificateName, certificate) { Password = password, Policy = policy, Enabled = settings?.Enabled };
        if (settings?.Tags != null)
            foreach (var tag in settings.Tags) options.Tags[tag.Key] = tag.Value;
        // The message names the certificate only: the password never reaches an exception.
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.ImportCertificateAsync(options, cancellationToken),
            $"Failed to import certificate '{certificateName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultCertificateMapper.ToKeyVaultCertificateDetails(response.Value);
    }
}
