namespace Vifaa.KeyVault.Models;

/// <summary>One version of a secret, without its value.</summary>
public class KeyVaultSecretVersion {
    /// <summary>The name of the secret.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The identifier of this version.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>Whether this version may be used.</summary>
    public bool? Enabled { get; set; }

    /// <summary>The type of the value, when one was set.</summary>
    public string? ContentType { get; set; }

    /// <summary>When this version may first be used.</summary>
    public DateTimeOffset? NotBefore { get; set; }

    /// <summary>When this version stops being usable.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>When this version was created.</summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>Name and value pairs stored with the secret. They are not secret.</summary>
    public IReadOnlyDictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();
}
