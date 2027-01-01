namespace Vifaa.KeyVault;

public partial class KeyVaultKeyClient {
    /// <inheritdoc/>
    public async Task<KeyVaultCryptographyResult> EncryptAsync(string keyName, byte[] plaintext, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, plaintext, nameof(plaintext));
        var sdkAlgorithm = ToEncryptionAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.EncryptAsync(sdkAlgorithm, plaintext, cancellationToken),
            $"Failed to encrypt with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return Result(result.KeyId, result.Ciphertext);
    }

    /// <inheritdoc/>
    public async Task<byte[]> DecryptAsync(string keyName, byte[] ciphertext, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, ciphertext, nameof(ciphertext));
        var sdkAlgorithm = ToEncryptionAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.DecryptAsync(sdkAlgorithm, ciphertext, cancellationToken),
            $"Failed to decrypt with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return result.Plaintext;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCryptographyResult> SignDataAsync(string keyName, byte[] data, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, data, nameof(data));
        var sdkAlgorithm = ToSignatureAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.SignDataAsync(sdkAlgorithm, data, cancellationToken),
            $"Failed to sign with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return Result(result.KeyId, result.Signature);
    }

    /// <inheritdoc/>
    public async Task<bool> VerifyDataAsync(string keyName, byte[] data, byte[] signature, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, data, nameof(data));
        RequireBytes(signature, nameof(signature));
        var sdkAlgorithm = ToSignatureAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.VerifyDataAsync(sdkAlgorithm, data, signature, cancellationToken),
            $"Failed to verify with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return result.IsValid;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCryptographyResult> SignDigestAsync(string keyName, byte[] digest, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, digest, nameof(digest));
        var sdkAlgorithm = ToSignatureAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.SignAsync(sdkAlgorithm, digest, cancellationToken),
            $"Failed to sign with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return Result(result.KeyId, result.Signature);
    }

    /// <inheritdoc/>
    public async Task<bool> VerifyDigestAsync(string keyName, byte[] digest, byte[] signature, KeyVaultSignatureAlgorithm algorithm, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, digest, nameof(digest));
        RequireBytes(signature, nameof(signature));
        var sdkAlgorithm = ToSignatureAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.VerifyAsync(sdkAlgorithm, digest, signature, cancellationToken),
            $"Failed to verify with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return result.IsValid;
    }

    /// <inheritdoc/>
    public async Task<KeyVaultCryptographyResult> WrapKeyAsync(string keyName, byte[] key, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, key, nameof(key));
        var sdkAlgorithm = ToKeyWrapAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.WrapKeyAsync(sdkAlgorithm, key, cancellationToken),
            $"Failed to wrap a key with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return Result(result.KeyId, result.EncryptedKey);
    }

    /// <inheritdoc/>
    public async Task<byte[]> UnwrapKeyAsync(string keyName, byte[] wrappedKey, KeyVaultEncryptionAlgorithm algorithm = KeyVaultEncryptionAlgorithm.RsaOaep256, string? version = null, CancellationToken cancellationToken = default) {
        var client = RequireCryptography(keyName, version, wrappedKey, nameof(wrappedKey));
        var sdkAlgorithm = ToKeyWrapAlgorithm(algorithm);
        var result = await KeyVaultRequestExecutor.ExecuteAsync(() => client.UnwrapKeyAsync(sdkAlgorithm, wrappedKey, cancellationToken),
            $"Failed to unwrap a key with key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return result.Key;
    }

    private CryptographyClient RequireCryptography(string keyName, string? version, byte[] input, string parameterName) {
        KeyVaultNames.Require(keyName, version, nameof(keyName));
        RequireBytes(input, parameterName);
        return Cryptography(keyName, version);
    }

    private static void RequireBytes(byte[] value, string parameterName) {
        if (value == null) throw new ArgumentNullException(parameterName);
        if (value.Length == 0) throw new ArgumentException("The value is empty.", parameterName);
    }

    private static KeyVaultCryptographyResult Result(string keyId, byte[] value) => new() {
        KeyId = keyId,
        // The id ends in /keys/<name>/<version>.
        KeyVersion = Uri.TryCreate(keyId, UriKind.Absolute, out var id) && id.Segments.Length >= 4 ? id.Segments[^1].TrimEnd('/') : null,
        Value = value
    };

    private static EncryptionAlgorithm ToEncryptionAlgorithm(KeyVaultEncryptionAlgorithm algorithm) => algorithm switch {
        KeyVaultEncryptionAlgorithm.RsaOaep256 => EncryptionAlgorithm.RsaOaep256,
        KeyVaultEncryptionAlgorithm.RsaOaep => EncryptionAlgorithm.RsaOaep,
        KeyVaultEncryptionAlgorithm.Rsa15 => EncryptionAlgorithm.Rsa15,
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Use one of the KeyVaultEncryptionAlgorithm values.")
    };

    private static KeyWrapAlgorithm ToKeyWrapAlgorithm(KeyVaultEncryptionAlgorithm algorithm) => algorithm switch {
        KeyVaultEncryptionAlgorithm.RsaOaep256 => KeyWrapAlgorithm.RsaOaep256,
        KeyVaultEncryptionAlgorithm.RsaOaep => KeyWrapAlgorithm.RsaOaep,
        KeyVaultEncryptionAlgorithm.Rsa15 => KeyWrapAlgorithm.Rsa15,
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Use one of the KeyVaultEncryptionAlgorithm values.")
    };

    private static SignatureAlgorithm ToSignatureAlgorithm(KeyVaultSignatureAlgorithm algorithm) => algorithm switch {
        KeyVaultSignatureAlgorithm.Rs256 => SignatureAlgorithm.RS256,
        KeyVaultSignatureAlgorithm.Rs384 => SignatureAlgorithm.RS384,
        KeyVaultSignatureAlgorithm.Rs512 => SignatureAlgorithm.RS512,
        KeyVaultSignatureAlgorithm.Ps256 => SignatureAlgorithm.PS256,
        KeyVaultSignatureAlgorithm.Ps384 => SignatureAlgorithm.PS384,
        KeyVaultSignatureAlgorithm.Ps512 => SignatureAlgorithm.PS512,
        KeyVaultSignatureAlgorithm.Es256 => SignatureAlgorithm.ES256,
        KeyVaultSignatureAlgorithm.Es384 => SignatureAlgorithm.ES384,
        KeyVaultSignatureAlgorithm.Es512 => SignatureAlgorithm.ES512,
        KeyVaultSignatureAlgorithm.Es256K => SignatureAlgorithm.ES256K,
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Use one of the KeyVaultSignatureAlgorithm values.")
    };
}
