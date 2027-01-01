namespace Vifaa.KeyVault.Models;

/// <summary>A deleted key, which can be recovered until it is purged.</summary>
public class KeyVaultDeletedKey : KeyVaultKeyDetails {
    /// <summary>When it was deleted.</summary>
    public DateTimeOffset? DeletedOn { get; set; }

    /// <summary>When Key Vault purges it for good.</summary>
    public DateTimeOffset? ScheduledPurgeDate { get; set; }
}
