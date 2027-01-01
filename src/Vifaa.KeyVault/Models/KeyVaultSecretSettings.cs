namespace Vifaa.KeyVault.Models;

/// <summary>The settings of a secret version: everything but its value. A setting left <c>null</c> is not changed.</summary>
public class KeyVaultSecretSettings {
    /// <summary>Optional. Whether the version can be read.</summary>
    public bool? Enabled { get; set; }

    /// <summary>Optional. What the value is, such as <c>application/x-pem-file</c>. Key Vault does not check it.</summary>
    public string? ContentType { get; set; }

    /// <summary>Optional. The version cannot be read before this time.</summary>
    public DateTimeOffset? NotBefore { get; set; }

    /// <summary>Optional. The version cannot be read after this time.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>Optional. Tags, at most 15. When set, they replace the version's tags.</summary>
    public IDictionary<string, string>? Tags { get; set; }
}
