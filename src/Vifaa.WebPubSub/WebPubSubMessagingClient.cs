using Azure.Core;

namespace Vifaa.WebPubSub;

/// <summary>The <see cref="IWebPubSubMessagingClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance works with one hub. It is safe to share between threads, so register it as a singleton.</remarks>
public partial class WebPubSubMessagingClient : IWebPubSubMessagingClient {
    private readonly WebPubSubServiceClient _serviceClient;

    /// <summary>Connects to a hub with a connection string, or with the identity of the application.</summary>
    /// <param name="options">The resource and hub to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public WebPubSubMessagingClient(WebPubSubMessagingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal WebPubSubMessagingClient(WebPubSubMessagingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = WebPubSubClientOptionsFactory.Create(retry ?? VifaaRetryOptions.Default);
        _serviceClient = options.Endpoint != null
            ? new WebPubSubServiceClient(options.Endpoint, options.HubName, credential ?? new DefaultAzureCredential(), clientOptions)
            : new WebPubSubServiceClient(options.ConnectionString, options.HubName, clientOptions);
    }

    private WebPubSubMessagingClient(WebPubSubServiceClient serviceClient) =>
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));

    /// <summary>Wraps an Azure SDK client that the application configured, for the hub of that client.</summary>
    /// <param name="serviceClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceClient"/> is null.</exception>
    public static WebPubSubMessagingClient FromClient(WebPubSubServiceClient serviceClient) => new(serviceClient);
}
