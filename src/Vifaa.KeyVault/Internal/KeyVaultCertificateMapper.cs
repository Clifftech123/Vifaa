namespace Vifaa.KeyVault.Internal;

/// <summary>Turns SDK certificates and operations into Vifaa models.</summary>
internal static class KeyVaultCertificateMapper {
    internal static KeyVaultCertificateDetails ToKeyVaultCertificateDetails(KeyVaultCertificate certificate) =>
        Complete(Fill(new KeyVaultCertificateDetails(), certificate.Properties), certificate);

    internal static KeyVaultCertificateDetails ToKeyVaultCertificateDetails(CertificateProperties properties) =>
        Fill(new KeyVaultCertificateDetails(), properties);

    internal static KeyVaultDeletedCertificate ToKeyVaultDeletedCertificate(DeletedCertificate certificate) {
        var deleted = Complete(Fill(new KeyVaultDeletedCertificate(), certificate.Properties), certificate);
        deleted.DeletedOn = certificate.DeletedOn;
        deleted.ScheduledPurgeDate = certificate.ScheduledPurgeDate;
        return deleted;
    }

    internal static KeyVaultCertificateOperationDetails ToKeyVaultCertificateOperationDetails(CertificateOperation operation) {
        var properties = operation.Properties;
        return new KeyVaultCertificateOperationDetails {
            Name = properties?.Name ?? string.Empty,
            Status = properties?.Status,
            StatusDetails = properties?.StatusDetails,
            IsCompleted = operation.HasCompleted,
            CancellationRequested = properties?.CancellationRequested ?? false,
            IssuerName = properties?.IssuerName,
            Csr = properties?.Csr,
            ErrorCode = properties?.Error?.Code,
            ErrorMessage = properties?.Error?.Message,
            Certificate = operation.HasValue ? ToKeyVaultCertificateDetails(operation.Value) : null
        };
    }

    internal static void Apply(KeyVaultCertificateSettings settings, CertificateProperties properties) {
        if (settings.Enabled != null) properties.Enabled = settings.Enabled;
        if (settings.Tags != null) {
            properties.Tags.Clear();
            foreach (var tag in settings.Tags) properties.Tags[tag.Key] = tag.Value;
        }
    }

    private static T Complete<T>(T target, KeyVaultCertificate certificate) where T : KeyVaultCertificateDetails {
        target.KeyId = certificate.KeyId;
        target.SecretId = certificate.SecretId;
        target.Cer = certificate.Cer;
        return target;
    }

    private static T Fill<T>(T target, CertificateProperties properties) where T : KeyVaultCertificateDetails {
        target.Name = properties.Name;
        target.Version = properties.Version ?? string.Empty;
        target.Id = properties.Id;
        target.Enabled = properties.Enabled;
        target.NotBefore = properties.NotBefore;
        target.ExpiresOn = properties.ExpiresOn;
        target.CreatedOn = properties.CreatedOn;
        target.UpdatedOn = properties.UpdatedOn;
        // Convert.ToHexString is not in netstandard2.1.
        target.Thumbprint = properties.X509Thumbprint == null ? null : BitConverter.ToString(properties.X509Thumbprint).Replace("-", string.Empty);
        target.Tags = new Dictionary<string, string>(properties.Tags);
        return target;
    }
}
