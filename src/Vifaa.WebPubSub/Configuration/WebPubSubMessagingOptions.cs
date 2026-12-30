using System.Text.RegularExpressions;

namespace Vifaa.WebPubSub;

/// <summary>How to reach a Web PubSub resource, and the hub to work with. Set one of the two ways to connect.</summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class WebPubSubMessagingOptions {
    /// <summary>The connection string of the resource. It holds the access key.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The address of the resource, such as <c>https://contoso.webpubsub.azure.com</c>. The application signs in
    /// with <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless
    /// <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public Uri? Endpoint { get; set; }

    /// <summary>
    /// The hub that clients connect to, such as <c>chat</c>. It starts with a letter, and one registration works
    /// with one hub.
    /// </summary>
    public string? HubName { get; set; }

    /// <summary>
    /// The <see cref="Validate"/> operation checks that the hub and exactly one way to connect are set.
    /// </summary>
    /// <exception cref="ArgumentException">A value is missing or not valid, or both ways to connect are set.</exception>
    public void Validate() {
        if (HubName == null || !Regex.IsMatch(HubName, @"\A[A-Za-z][A-Za-z0-9_`,.\[\]]{0,127}\z"))
            throw new ArgumentException("Set HubName to a name of up to 128 characters that starts with a letter, such as 'chat'.");

        var hasConnectionString = !string.IsNullOrWhiteSpace(ConnectionString);
        if (hasConnectionString == (Endpoint != null))
            throw new ArgumentException("Set either ConnectionString or Endpoint.");

        if (Endpoint != null) {
            if (!Endpoint.IsAbsoluteUri || Endpoint.Scheme != Uri.UriSchemeHttps ||
                Endpoint.UserInfo.Length != 0 || Endpoint.Query.Length != 0 || Endpoint.Fragment.Length != 0)
                throw new ArgumentException("Set Endpoint to the HTTPS address of the resource.");
            return;
        }

        Uri address;
        try {
            address = new WebPubSubServiceClient(ConnectionString, HubName).Endpoint;
        }
        // The inner error is left out, so that nothing from the connection string reaches a log.
        catch (Exception error) when (error is ArgumentException || error is FormatException) {
            throw new ArgumentException("ConnectionString is not valid. It needs an Endpoint and an AccessKey.");
        }

        // Over plain HTTP the signed requests and messages could be read. A local test server is the exception.
        if (address.Scheme != Uri.UriSchemeHttps && !(address.Scheme == Uri.UriSchemeHttp && address.IsLoopback))
            throw new ArgumentException("The Endpoint in ConnectionString must use HTTPS.");
    }
}
