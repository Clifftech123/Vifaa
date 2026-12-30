using Azure.Core;

namespace Vifaa.KeyVault;

/// <summary>The <see cref="IKeyVaultSecretClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton. It does not cache values.</remarks>
public partial class KeyVaultSecretClient : IKeyVaultSecretClient {
    private readonly SecretClient _secretClient;

    /// <summary>Connects to a vault with the identity of the application.</summary>
    /// <param name="options">The vault to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public KeyVaultSecretClient(KeyVaultSecretOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal KeyVaultSecretClient(KeyVaultSecretOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new SecretClientOptions();
        clientOptions.ApplyRetry(retry ?? VifaaRetryOptions.Default);
        _secretClient = new SecretClient(options.VaultUri, credential ?? new DefaultAzureCredential(), clientOptions);
    }

    private KeyVaultSecretClient(SecretClient secretClient) =>
        _secretClient = secretClient ?? throw new ArgumentNullException(nameof(secretClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="secretClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="secretClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="secretClient"/> is null.</exception>
    public static KeyVaultSecretClient FromClient(SecretClient secretClient) => new(secretClient);
}
