namespace Vifaa.KeyVault.Models;

/// <summary>The kind of key to create.</summary>
public enum KeyVaultKeyType {
    /// <summary>An RSA key, kept in software. The default.</summary>
    Rsa = 0,

    /// <summary>An RSA key, kept in a hardware security module. Needs the Premium tier or a Managed HSM.</summary>
    RsaHsm = 1,

    /// <summary>An elliptic curve key, kept in software.</summary>
    Ec = 2,

    /// <summary>An elliptic curve key, kept in a hardware security module. Needs the Premium tier or a Managed HSM.</summary>
    EcHsm = 3,

    /// <summary>A symmetric AES key, kept in a hardware security module. Managed HSM only.</summary>
    OctHsm = 4
}
