namespace Vifaa.KeyVault;

public partial class KeyVaultKeyClient {
    private const int MaxTags = 15;
    private static readonly int[] s_rsaSizes = [2048, 3072, 4096];
    private static readonly int[] s_aesSizes = [128, 192, 256];
    private static readonly string[] s_curves = ["P-256", "P-256K", "P-384", "P-521"];

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> CreateKeyAsync(string keyName, KeyVaultKeyType keyType = KeyVaultKeyType.Rsa, KeyVaultKeySettings? settings = null, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        RequireSettings(settings);
        var failure = $"Failed to create key '{keyName}'.";
        var hardware = keyType is KeyVaultKeyType.RsaHsm or KeyVaultKeyType.EcHsm or KeyVaultKeyType.OctHsm;
        Func<Task<Azure.Response<KeyVaultKey>>> create;
        switch (keyType) {
            case KeyVaultKeyType.Rsa or KeyVaultKeyType.RsaHsm: {
                RequireOnly(settings?.CurveName == null, "CurveName is for elliptic curve keys.");
                RequireSize(settings?.KeySize, s_rsaSizes, "An RSA key is 2048, 3072 or 4096 bits.");
                var options = new CreateRsaKeyOptions(keyName, hardware) { KeySize = settings?.KeySize };
                if (settings != null) KeyVaultKeyMapper.Apply(settings, options);
                create = () => _keyClient.CreateRsaKeyAsync(options, cancellationToken);
                break;
            }
            case KeyVaultKeyType.Ec or KeyVaultKeyType.EcHsm: {
                RequireOnly(settings?.KeySize == null, "KeySize is for RSA and AES keys. Choose a curve with CurveName.");
                if (settings?.CurveName is { } curve && !s_curves.Contains(curve, StringComparer.Ordinal))
                    throw new ArgumentException("CurveName is P-256, P-256K, P-384 or P-521.", nameof(settings));
                var options = new CreateEcKeyOptions(keyName, hardware);
                if (settings?.CurveName != null) options.CurveName = new KeyCurveName(settings.CurveName);
                if (settings != null) KeyVaultKeyMapper.Apply(settings, options);
                create = () => _keyClient.CreateEcKeyAsync(options, cancellationToken);
                break;
            }
            case KeyVaultKeyType.OctHsm: {
                RequireOnly(settings?.CurveName == null, "CurveName is for elliptic curve keys.");
                RequireSize(settings?.KeySize, s_aesSizes, "An AES key is 128, 192 or 256 bits.");
                var options = new CreateOctKeyOptions(keyName, hardware) { KeySize = settings?.KeySize };
                if (settings != null) KeyVaultKeyMapper.Apply(settings, options);
                create = () => _keyClient.CreateOctKeyAsync(options, cancellationToken);
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(keyType), keyType, "Use one of the KeyVaultKeyType values.");
        }
        var response = await KeyVaultRequestExecutor.ExecuteAsync(create, failure, cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(response.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> GetKeyAsync(string keyName, string? version = null, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, version, nameof(keyName));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.GetKeyAsync(keyName, version, cancellationToken),
            $"Failed to read key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(response.Value);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultKeyDetails> GetKeysAsync(CancellationToken cancellationToken = default) =>
        KeyVaultRequestExecutor.StreamAsync(_keyClient.GetPropertiesOfKeysAsync(cancellationToken),
            KeyVaultKeyMapper.ToKeyVaultKeyDetails, "Failed to list the keys.", cancellationToken);

    /// <inheritdoc/>
    public IAsyncEnumerable<KeyVaultKeyDetails> GetKeyVersionsAsync(string keyName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        return KeyVaultRequestExecutor.StreamAsync(_keyClient.GetPropertiesOfKeyVersionsAsync(keyName, cancellationToken),
            KeyVaultKeyMapper.ToKeyVaultKeyDetails, $"Failed to list the versions of key '{keyName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> UpdateKeyPropertiesAsync(string keyName, string version, KeyVaultKeySettings settings, CancellationToken cancellationToken = default) {
        Guard.NotBlank(version, nameof(version));
        KeyVaultNames.Require(keyName, version, nameof(keyName));
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        RequireSettings(settings);
        if (settings.KeySize != null || settings.CurveName != null)
            throw new ArgumentException("KeySize and CurveName are fixed when a key is created.", nameof(settings));
        var properties = new KeyProperties(new Uri(_keyClient.VaultUri, $"keys/{keyName}/{version}"));
        KeyVaultKeyMapper.Apply(settings, properties);
        var operations = settings.Operations is { } allowed ? KeyVaultKeyMapper.ToKeyOperations(allowed) : null;
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.UpdateKeyPropertiesAsync(properties, operations, cancellationToken),
            $"Failed to update key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(response.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> ImportKeyAsync(string keyName, JsonWebKey key, bool hardwareProtected = false, KeyVaultKeySettings? settings = null, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        if (key == null) throw new ArgumentNullException(nameof(key));
        RequireSettings(settings);
        var options = new ImportKeyOptions(keyName, key) { HardwareProtected = hardwareProtected };
        if (settings != null) KeyVaultKeyMapper.Apply(settings, options.Properties);
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.ImportKeyAsync(options, cancellationToken),
            $"Failed to import key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(response.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyVaultKeyDetails> RotateKeyAsync(string keyName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.RotateKeyAsync(keyName, cancellationToken),
            $"Failed to rotate key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return KeyVaultKeyMapper.ToKeyVaultKeyDetails(response.Value);
    }

    /// <inheritdoc/>
    public async Task<KeyRotationPolicy> GetKeyRotationPolicyAsync(string keyName, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.GetKeyRotationPolicyAsync(keyName, cancellationToken),
            $"Failed to read the rotation policy of key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<KeyRotationPolicy> SetKeyRotationPolicyAsync(string keyName, KeyRotationPolicy policy, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, null, nameof(keyName));
        if (policy == null) throw new ArgumentNullException(nameof(policy));
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.UpdateKeyRotationPolicyAsync(keyName, policy, cancellationToken),
            $"Failed to set the rotation policy of key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<string> ReleaseKeyAsync(string keyName, string targetAttestationToken, string? version = null, CancellationToken cancellationToken = default) {
        KeyVaultNames.Require(keyName, version, nameof(keyName));
        Guard.NotBlank(targetAttestationToken, nameof(targetAttestationToken));
        var options = new ReleaseKeyOptions(keyName, targetAttestationToken) { Version = version };
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.ReleaseKeyAsync(options, cancellationToken),
            $"Failed to release key '{keyName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value.Value;
    }

    /// <inheritdoc/>
    public async Task<byte[]> GetRandomBytesAsync(int count, CancellationToken cancellationToken = default) {
        if (count is < 1 or > 128) throw new ArgumentOutOfRangeException(nameof(count), count, "Ask for 1 to 128 bytes.");
        var response = await KeyVaultRequestExecutor.ExecuteAsync(() => _keyClient.GetRandomBytesAsync(count, cancellationToken),
            "Failed to get random bytes.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    private static void RequireSettings(KeyVaultKeySettings? settings) {
        if (settings?.Tags is { } tags && tags.Count > MaxTags)
            throw new ArgumentException($"A key has at most {MaxTags} tags.", nameof(settings));
        if (settings is { NotBefore: { } notBefore, ExpiresOn: { } expiresOn } && expiresOn <= notBefore)
            throw new ArgumentException("ExpiresOn must be after NotBefore.", nameof(settings));
    }

    private static void RequireOnly(bool holds, string message) {
        if (!holds) throw new ArgumentException(message, "settings");
    }

    private static void RequireSize(int? size, int[] allowed, string message) {
        if (size is { } bits && !allowed.Contains(bits)) throw new ArgumentException(message, "settings");
    }
}
