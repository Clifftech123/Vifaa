using Azure.Core;
using Azure.Identity;

namespace Vifaa.EventGrid;

/// <summary>The <see cref="IEventGridPublishingClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance works with one topic or domain. It is safe to share between threads, so register it as a singleton.</remarks>
public partial class EventGridPublishingClient : IEventGridPublishingClient {
    private readonly EventGridPublisherClient _publisherClient;
    private readonly EventGridEventSchema _schema;

    /// <summary>Connects to a topic or domain with an access key, or with the identity of the application.</summary>
    /// <param name="options">The topic or domain to publish to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public EventGridPublishingClient(EventGridPublishingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal EventGridPublishingClient(EventGridPublishingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = EventGridClientOptionsFactory.Create(retry ?? VifaaRetryOptions.Default);
        _publisherClient = options.AccessKey != null
            ? new EventGridPublisherClient(options.Endpoint, new AzureKeyCredential(options.AccessKey), clientOptions)
            : new EventGridPublisherClient(options.Endpoint, credential ?? new DefaultAzureCredential(), clientOptions);
        _schema = options.Schema;
    }

    private EventGridPublishingClient(EventGridPublisherClient publisherClient, EventGridEventSchema schema) {
        _publisherClient = publisherClient ?? throw new ArgumentNullException(nameof(publisherClient));
        _schema = schema;
    }

    /// <summary>Wraps an Azure SDK client that the application configured, for the topic or domain of that client.</summary>
    /// <param name="publisherClient">The configured Azure SDK client.</param>
    /// <param name="schema">Optional. The event format of the topic or domain. The default is <see cref="EventGridEventSchema.CloudEvents"/>.</param>
    /// <returns>A client that sends its requests through <paramref name="publisherClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="publisherClient"/> is null.</exception>
    public static EventGridPublishingClient FromClient(EventGridPublisherClient publisherClient, EventGridEventSchema schema = EventGridEventSchema.CloudEvents) => new(publisherClient, schema);
}
