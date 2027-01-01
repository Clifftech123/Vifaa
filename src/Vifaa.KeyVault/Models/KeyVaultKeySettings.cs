namespace Vifaa.KeyVault.Models;

/// <summary>The settings of a key. A setting left <c>null</c> is not set, or not changed.</summary>
public class KeyVaultKeySettings {
    /// <summary>Optional. Whether the key can be used.</summary>
    public bool? Enabled { get; set; }

    /// <summary>Optional. The key cannot be used before this time.</summary>
    public DateTimeOffset? NotBefore { get; set; }

    /// <summary>Optional. The key cannot be used after this time.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>Optional. What the key may be used for. Left unset, a new key may be used for everything its type allows.</summary>
    public KeyVaultKeyOperations? Operations { get; set; }

    /// <summary>Optional. Tags, at most 15. When set, they replace the key's tags.</summary>
    public IDictionary<string, string>? Tags { get; set; }

    /// <summary>Optional, when creating only. The size in bits: 2048, 3072 or 4096 for RSA; 128, 192 or 256 for AES.</summary>
    public int? KeySize { get; set; }

    /// <summary>Optional, when creating an elliptic curve key only. <c>P-256</c> (the default), <c>P-256K</c>, <c>P-384</c> or <c>P-521</c>.</summary>
    public string? CurveName { get; set; }
}
