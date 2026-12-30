using Azure.Core.Pipeline;

namespace Vifaa.CommunicationServices;

/// <summary>The <see cref="ICommunicationEmailClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton. It holds nothing to dispose.</remarks>
public partial class CommunicationEmailClient : ICommunicationEmailClient {
    private readonly EmailClient _emailClient;

    /// <summary>Connects with a connection string, or with an endpoint and the identity of the application.</summary>
    /// <param name="options">The resource to connect to.</param>
    /// <param name="retry">Retry settings for reading a status. A send is never retried. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public CommunicationEmailClient(CommunicationEmailOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The transport is replaced in tests only.
    internal CommunicationEmailClient(CommunicationEmailOptions options, VifaaRetryOptions? retry, HttpPipelineTransport? transport) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new EmailClientOptions();
        CommunicationRetryPolicy.Apply(clientOptions, retry ?? VifaaRetryOptions.Default);
        if (transport != null) clientOptions.Transport = transport;
        _emailClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new EmailClient(options.Endpoint, new DefaultAzureCredential(), clientOptions)
            : new EmailClient(options.ConnectionString, clientOptions);
    }

    private CommunicationEmailClient(EmailClient emailClient) =>
        _emailClient = emailClient ?? throw new ArgumentNullException(nameof(emailClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="emailClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="emailClient"/>.</returns>
    /// <remarks>
    /// The SDK client keeps its own retry settings, and by default the SDK retries a failed send. Set
    /// <c>Retry.MaxRetries</c> to 0 on its options if an email must never be sent twice.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="emailClient"/> is null.</exception>
    public static CommunicationEmailClient FromClient(EmailClient emailClient) => new(emailClient);
}
