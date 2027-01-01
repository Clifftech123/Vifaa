namespace Vifaa.KeyVault;

public partial class KeyVaultCertificateClient {
    /// <inheritdoc/>
    public async Task<CertificateIssuer> CreateIssuerAsync(CertificateIssuer issuer, CancellationToken cancellationToken = default) {
        RequireIssuer(issuer);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.CreateIssuerAsync(issuer, cancellationToken),
            $"Failed to create issuer '{issuer.Name}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<CertificateIssuer> GetIssuerAsync(string issuerName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(issuerName, nameof(issuerName));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetIssuerAsync(issuerName, cancellationToken),
            $"Failed to read issuer '{issuerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<CertificateIssuer> UpdateIssuerAsync(CertificateIssuer issuer, CancellationToken cancellationToken = default) {
        RequireIssuer(issuer);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.UpdateIssuerAsync(issuer, cancellationToken),
            $"Failed to update issuer '{issuer.Name}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public Task DeleteIssuerAsync(string issuerName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(issuerName, nameof(issuerName));
        return IgnoreMissingAsync(() => KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.DeleteIssuerAsync(issuerName, cancellationToken),
            $"Failed to delete issuer '{issuerName}'.", cancellationToken));
    }

    // Deleting what is already gone is not a failure.
    private static async Task IgnoreMissingAsync(Func<Task> delete) {
        try {
            await delete().ConfigureAwait(false);
        }
        catch (AzureServiceException error) when (error.StatusCode == 404) {
        }
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<IssuerProperties> GetIssuersAsync(CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_certificateClient.GetPropertiesOfIssuersAsync(cancellationToken),
            static (IssuerProperties issuer) => issuer, "Failed to list the issuers.", cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<CertificateContact>> SetContactsAsync(IEnumerable<CertificateContact> contacts, CancellationToken cancellationToken = default) {
        if (contacts == null) throw new ArgumentNullException(nameof(contacts));
        var all = contacts.ToList();
        if (all.Count == 0 || all.Any(contact => contact == null || string.IsNullOrWhiteSpace(contact.Email)))
            throw new ArgumentException("Give at least one contact, each with an email address. To remove them all, use DeleteContactsAsync.", nameof(contacts));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.SetContactsAsync(all, cancellationToken),
            "Failed to set the certificate contacts.", cancellationToken).ConfigureAwait(false);
        return response.Value.ToList();
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<CertificateContact>> GetContactsAsync(CancellationToken cancellationToken = default) {
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.GetContactsAsync(cancellationToken),
            "Failed to read the certificate contacts.", cancellationToken).ConfigureAwait(false);
        return response.Value.ToList();
    }

    /// <inheritdoc/>
    public Task DeleteContactsAsync(CancellationToken cancellationToken = default) =>
        IgnoreMissingAsync(() => KeyVaultRequestExecutor.ExecuteAsync(() => _certificateClient.DeleteContactsAsync(cancellationToken),
            "Failed to delete the certificate contacts.", cancellationToken));

    private static void RequireIssuer(CertificateIssuer issuer) {
        if (issuer == null) throw new ArgumentNullException(nameof(issuer));
        Guard.NotBlank(issuer.Name, nameof(issuer));
    }
}
