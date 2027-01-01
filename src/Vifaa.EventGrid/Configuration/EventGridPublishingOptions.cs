namespace Vifaa.EventGrid;

/// <summary>The Event Grid topic or domain to publish to, and how to sign in.</summary>
/// <remarks>An access key is a secret. Keep it out of source control.</remarks>
public class EventGridPublishingOptions {
    /// <summary>
    /// The endpoint of the custom topic or domain, as the Azure portal shows it, such as
    /// <c>https://contoso.westeurope-1.eventgrid.azure.net/api/events</c>.
    /// </summary>
    public Uri? Endpoint { get; set; }

    /// <summary>
    /// Optional. An access key of the topic or domain. When it is not set, the application signs in with
    /// <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless
    /// <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public string? AccessKey { get; set; }

    /// <summary>
    /// Optional. The event format of the topic or domain. The default is <see cref="EventGridEventSchema.CloudEvents"/>.
    /// A topic rejects events in another format.
    /// </summary>
    public EventGridEventSchema Schema { get; set; } = EventGridEventSchema.CloudEvents;

    /// <summary>
    /// The <see cref="Validate"/> operation checks that the endpoint is set, and that it and the access key can be used.
    /// </summary>
    /// <exception cref="ArgumentException">The endpoint is missing or not valid, or the access key is not valid.</exception>
    public void Validate() {
        // Without its path the address answers every request with 404, so that mistake is caught here.
        if (Endpoint == null || !Endpoint.IsAbsoluteUri || Endpoint.Scheme != Uri.UriSchemeHttps || Endpoint.AbsolutePath == "/" ||
            Endpoint.UserInfo.Length != 0 || Endpoint.Query.Length != 0 || Endpoint.Fragment.Length != 0)
            throw new ArgumentException(
                "Set Endpoint to the HTTPS endpoint of the topic or domain, including its path, such as 'https://contoso.westeurope-1.eventgrid.azure.net/api/events'.");

        // The key travels in a request header. A stray line break, as from a file, would fail there on every request.
        if (AccessKey != null && (AccessKey.Length == 0 || AccessKey.Any(character => character <= ' ' || character > '~')))
            throw new ArgumentException("AccessKey is empty, or has spaces, line breaks or other characters that a key cannot have.");
    }
}
