namespace Vifaa.KeyVault.Models;

/// <summary>The settings of a certificate version. A setting left <c>null</c> is not changed.</summary>
public class KeyVaultCertificateSettings {
    /// <summary>Optional. Whether the certificate can be used.</summary>
    public bool? Enabled { get; set; }

    /// <summary>Optional. Tags, at most 15. When set, they replace the certificate's tags.</summary>
    public IDictionary<string, string>? Tags { get; set; }
}
