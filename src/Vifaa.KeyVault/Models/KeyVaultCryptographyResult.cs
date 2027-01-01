namespace Vifaa.KeyVault.Models;

/// <summary>The output of encrypting, signing or wrapping, with the exact key version that produced it.</summary>
public class KeyVaultCryptographyResult {
    /// <summary>The id of the key version used. Keep it: decrypting, verifying or unwrapping needs the same version.</summary>
    public string KeyId { get; set; } = string.Empty;

    /// <summary>The name of the key version used, read from <see cref="KeyId"/>.</summary>
    public string? KeyVersion { get; set; }

    /// <summary>The ciphertext, signature or wrapped key.</summary>
    public byte[] Value { get; set; } = [];
}
