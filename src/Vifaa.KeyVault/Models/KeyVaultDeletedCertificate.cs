namespace Vifaa.KeyVault.Models;

/// <summary>A deleted certificate, which can be recovered until it is purged.</summary>
public class KeyVaultDeletedCertificate : KeyVaultCertificateDetails {
    /// <summary>When it was deleted.</summary>
    public DateTimeOffset? DeletedOn { get; set; }

    /// <summary>When Key Vault purges it for good.</summary>
    public DateTimeOffset? ScheduledPurgeDate { get; set; }
}
