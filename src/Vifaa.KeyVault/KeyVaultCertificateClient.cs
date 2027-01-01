using Azure.Core;

namespace Vifaa.KeyVault;

/// <summary>The <see cref="IKeyVaultCertificateClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public partial class KeyVaultCertificateClient : IKeyVaultCertificateClient {
    private const int MaxTags = 15;
    private readonly CertificateClient _certificateClient;

    /// <summary>Connects to a vault with the identity of the application.</summary>
    /// <param name="options">The vault.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The address is missing or not valid.</exception>
    public KeyVaultCertificateClient(KeyVaultCertificateOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal KeyVaultCertificateClient(KeyVaultCertificateOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new CertificateClientOptions();
        clientOptions.ApplyRetry(retry ?? VifaaRetryOptions.Default);
        _certificateClient = new CertificateClient(options.VaultUri, credential ?? new DefaultAzureCredential(), clientOptions);
    }

    private KeyVaultCertificateClient(CertificateClient certificateClient) =>
        _certificateClient = certificateClient ?? throw new ArgumentNullException(nameof(certificateClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="certificateClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="certificateClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="certificateClient"/> is null.</exception>
    public static KeyVaultCertificateClient FromClient(CertificateClient certificateClient) => new(certificateClient);

    private static void RequireName(string certificateName, string? version = null) =>
        KeyVaultNames.Require(certificateName, version, nameof(certificateName));

    private static void RequireTags(IDictionary<string, string>? tags, string parameterName) {
        if (tags != null && tags.Count > MaxTags)
            throw new ArgumentException($"A certificate has at most {MaxTags} tags.", parameterName);
    }
}
