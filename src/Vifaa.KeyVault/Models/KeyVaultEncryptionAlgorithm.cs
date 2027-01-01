namespace Vifaa.KeyVault.Models;

/// <summary>How an RSA key encrypts data or wraps another key.</summary>
public enum KeyVaultEncryptionAlgorithm {
    /// <summary>RSA-OAEP with SHA-256. The default, and the one to use.</summary>
    RsaOaep256 = 0,

    /// <summary>RSA-OAEP with SHA-1.</summary>
    RsaOaep = 1,

    /// <summary>RSAES-PKCS1-v1_5. Only for data made that way before: it is weaker than OAEP.</summary>
    Rsa15 = 2
}
