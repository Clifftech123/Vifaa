using System.Collections.Concurrent;
using Azure.Core;

namespace Vifaa.KeyVault;

/// <summary>The <see cref="IKeyVaultKeyClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public partial class KeyVaultKeyClient : IKeyVaultKeyClient {
    private readonly KeyClient _keyClient;
    // One cryptography client per key version: each may keep the public key, to verify and encrypt without a request.
    private readonly ConcurrentDictionary<string, CryptographyClient> _cryptographyClients = new(StringComparer.Ordinal);

    /// <summary>Connects to a vault with the identity of the application.</summary>
    /// <param name="options">The vault.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The address is missing or not valid.</exception>
    public KeyVaultKeyClient(KeyVaultKeyOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal KeyVaultKeyClient(KeyVaultKeyOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new KeyClientOptions();
        clientOptions.ApplyRetry(retry ?? VifaaRetryOptions.Default);
        _keyClient = new KeyClient(options.VaultUri, credential ?? new DefaultAzureCredential(), clientOptions);
    }

    private KeyVaultKeyClient(KeyClient keyClient) =>
        _keyClient = keyClient ?? throw new ArgumentNullException(nameof(keyClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="keyClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="keyClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="keyClient"/> is null.</exception>
    public static KeyVaultKeyClient FromClient(KeyClient keyClient) => new(keyClient);

    private CryptographyClient Cryptography(string keyName, string? version) =>
        _cryptographyClients.GetOrAdd($"{keyName}/{version}", _ => _keyClient.GetCryptographyClient(keyName, version));
}
