namespace Vifaa.KeyVault.Models;

/// <summary>A certificate version: its settings and, when it was read on its own, its public certificate.</summary>
public class KeyVaultCertificateDetails {
    /// <summary>The name of the certificate.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The version.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>The full id of the version.</summary>
    public Uri? Id { get; set; }

    /// <summary>The id of the key that holds the private key. <c>null</c> in lists.</summary>
    public Uri? KeyId { get; set; }

    /// <summary>The id of the secret that holds the certificate with its private key. <c>null</c> in lists.</summary>
    public Uri? SecretId { get; set; }

    /// <summary>Whether the certificate can be used.</summary>
    public bool? Enabled { get; set; }

    /// <summary>When the certificate becomes valid.</summary>
    public DateTimeOffset? NotBefore { get; set; }

    /// <summary>When the certificate expires.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>When the version was created.</summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>When the version was last changed.</summary>
    public DateTimeOffset? UpdatedOn { get; set; }

    /// <summary>The SHA-1 thumbprint, as upper-case hex.</summary>
    public string? Thumbprint { get; set; }

    /// <summary>The tags.</summary>
    public IReadOnlyDictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();

    /// <summary>The public certificate, DER-encoded. <c>null</c> in lists. It never holds the private key.</summary>
    public byte[]? Cer { get; set; }
}
