namespace Vifaa.KeyVault.Models;

/// <summary>The operations a key may be used for.</summary>
[Flags]
public enum KeyVaultKeyOperations {
    /// <summary>No operation.</summary>
    None = 0,

    /// <summary>Encrypt data.</summary>
    Encrypt = 1,

    /// <summary>Decrypt data.</summary>
    Decrypt = 2,

    /// <summary>Sign a digest.</summary>
    Sign = 4,

    /// <summary>Verify a signature.</summary>
    Verify = 8,

    /// <summary>Wrap (encrypt) another key.</summary>
    WrapKey = 16,

    /// <summary>Unwrap (decrypt) another key.</summary>
    UnwrapKey = 32,

    /// <summary>Import key material. Managed HSM only.</summary>
    Import = 64,

    /// <summary>Export the key under a release policy.</summary>
    Export = 128
}
