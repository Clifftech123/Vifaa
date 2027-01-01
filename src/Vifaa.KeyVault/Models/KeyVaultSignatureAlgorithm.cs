namespace Vifaa.KeyVault.Models;

/// <summary>How a key signs. RSA keys use the RS and PS ones; elliptic curve keys the ES one of their curve.</summary>
public enum KeyVaultSignatureAlgorithm {
    /// <summary>RSASSA-PKCS1-v1_5 with SHA-256.</summary>
    Rs256 = 0,

    /// <summary>RSASSA-PKCS1-v1_5 with SHA-384.</summary>
    Rs384 = 1,

    /// <summary>RSASSA-PKCS1-v1_5 with SHA-512.</summary>
    Rs512 = 2,

    /// <summary>RSASSA-PSS with SHA-256.</summary>
    Ps256 = 3,

    /// <summary>RSASSA-PSS with SHA-384.</summary>
    Ps384 = 4,

    /// <summary>RSASSA-PSS with SHA-512.</summary>
    Ps512 = 5,

    /// <summary>ECDSA on P-256 with SHA-256.</summary>
    Es256 = 6,

    /// <summary>ECDSA on P-384 with SHA-384.</summary>
    Es384 = 7,

    /// <summary>ECDSA on P-521 with SHA-512.</summary>
    Es512 = 8,

    /// <summary>ECDSA on P-256K with SHA-256.</summary>
    Es256K = 9
}
