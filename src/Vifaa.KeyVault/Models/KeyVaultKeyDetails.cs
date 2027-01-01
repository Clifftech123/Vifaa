namespace Vifaa.KeyVault.Models;

/// <summary>A key version: its settings and, when it was read on its own, its public part.</summary>
public class KeyVaultKeyDetails {
    /// <summary>The name of the key.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The version.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>The full id of the version, which names the key in other Azure services.</summary>
    public Uri? Id { get; set; }

    /// <summary>The kind of key, such as <c>RSA</c> or <c>EC-HSM</c>. <c>null</c> in lists, which carry no key material.</summary>
    public string? KeyType { get; set; }

    /// <summary>Whether the key can be used.</summary>
    public bool? Enabled { get; set; }

    /// <summary>When the key can first be used.</summary>
    public DateTimeOffset? NotBefore { get; set; }

    /// <summary>When the key stops working.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>When the version was created.</summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>When the version was last changed.</summary>
    public DateTimeOffset? UpdatedOn { get; set; }

    /// <summary>What the key may be used for. <see cref="KeyVaultKeyOperations.None"/> in lists.</summary>
    public KeyVaultKeyOperations Operations { get; set; }

    /// <summary>Whether the key can be exported under a release policy.</summary>
    public bool? Exportable { get; set; }

    /// <summary>Whether a certificate owns the key, so it is managed through the certificate.</summary>
    public bool? Managed { get; set; }

    /// <summary>The tags.</summary>
    public IReadOnlyDictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();

    /// <summary>The public part of the key, as a JSON Web Key. <c>null</c> in lists. It never holds the private part.</summary>
    public JsonWebKey? PublicKey { get; set; }
}
