using Azure.Core.Pipeline;

namespace Vifaa.CommunicationServices;

/// <summary>The <see cref="ICommunicationSmsClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton. It holds nothing to dispose.</remarks>
public partial class CommunicationSmsClient : ICommunicationSmsClient {
    private readonly SmsClient _smsClient;

    /// <summary>Connects with a connection string, or with an endpoint and the identity of the application.</summary>
    /// <param name="options">The resource to connect to.</param>
    /// <param name="retry">
    /// Retry settings. Sending, the only request this client makes, is never retried. The settings are still checked.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public CommunicationSmsClient(CommunicationSmsOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The transport is replaced in tests only.
    internal CommunicationSmsClient(CommunicationSmsOptions options, VifaaRetryOptions? retry, HttpPipelineTransport? transport) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new SmsClientOptions();
        CommunicationRetryPolicy.Apply(clientOptions, retry ?? VifaaRetryOptions.Default);
        if (transport != null) clientOptions.Transport = transport;
        _smsClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new SmsClient(options.Endpoint, new DefaultAzureCredential(), clientOptions)
            : new SmsClient(options.ConnectionString, clientOptions);
    }

    private CommunicationSmsClient(SmsClient smsClient) =>
        _smsClient = smsClient ?? throw new ArgumentNullException(nameof(smsClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="smsClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="smsClient"/>.</returns>
    /// <remarks>
    /// The SDK client keeps its own retry settings, and by default the SDK retries a failed send. Set
    /// <c>Retry.MaxRetries</c> to 0 on its options if a message must never be sent twice.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="smsClient"/> is null.</exception>
    public static CommunicationSmsClient FromClient(SmsClient smsClient) => new(smsClient);
}
