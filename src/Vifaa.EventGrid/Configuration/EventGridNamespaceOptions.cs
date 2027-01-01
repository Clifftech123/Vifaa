namespace Vifaa.EventGrid;

/// <summary>The Event Grid namespace topic that <see cref="IEventGridNamespaceClient"/> sends to and receives from.</summary>
public class EventGridNamespaceOptions {
    /// <summary>The HTTPS endpoint of the namespace, such as <c>https://contoso.westeurope-1.eventgrid.azure.net</c>.</summary>
    public Uri? Endpoint { get; set; }

    /// <summary>The name of the namespace topic.</summary>
    public string? TopicName { get; set; }

    /// <summary>
    /// Optional. An access key of the namespace. When it is not set, the application signs in with
    /// <c>DefaultAzureCredential</c>, unless <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public string? AccessKey { get; set; }

    /// <summary>Checks that the endpoint, topic and key can be used.</summary>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public void Validate() {
        if (Endpoint == null || !Endpoint.IsAbsoluteUri || Endpoint.Scheme != Uri.UriSchemeHttps ||
            Endpoint.UserInfo.Length != 0 || Endpoint.Query.Length != 0 || Endpoint.Fragment.Length != 0)
            throw new ArgumentException("Set Endpoint to the HTTPS endpoint of the namespace, such as 'https://contoso.westeurope-1.eventgrid.azure.net'.");
        Guard.NotBlank(TopicName!, nameof(TopicName));
        if (AccessKey != null && (AccessKey.Length == 0 || AccessKey.Any(character => character <= ' ' || character > '~')))
            throw new ArgumentException("AccessKey is empty, or has spaces, line breaks or other characters that a key cannot have.");
    }
}
