using System.Text.Json;
using Microsoft.Azure.SignalR;

namespace Vifaa.SignalR;

/// <summary>Which hub to use, and how to reach Azure SignalR Service.</summary>
/// <remarks>
/// <para>Set <see cref="ConnectionString"/> or <see cref="Endpoint"/>, not both. Neither is needed when the application registers its own SDK client.</para>
/// <para>A connection string holds an access key. Keep it out of source control.</para>
/// </remarks>
public class SignalRMessagingOptions {
    /// <summary>
    /// The hub the clients connect to. It starts with a letter and has only letters, numbers and underscores.
    /// </summary>
    public string? HubName { get; set; }

    /// <summary>The connection string of the service.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The address of the service, such as <c>https://contoso.service.signalr.net</c>. The application signs in
    /// with <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless
    /// <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public Uri? Endpoint { get; set; }

    /// <summary>
    /// Optional. How messages are turned into JSON. The web defaults of System.Text.Json are used when this is
    /// not set, so property names are in camel case. It is not used with an SDK client that the application
    /// configured.
    /// </summary>
    public JsonSerializerOptions? SerializerOptions { get; set; }

    internal bool HasConnection => !string.IsNullOrWhiteSpace(ConnectionString) || Endpoint != null;

    /// <summary>
    /// The <see cref="Validate"/> operation checks the hub name, and the connection settings when any are set.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// The hub name is missing or not valid, both ways to connect are set, or one of them is not valid.
    /// </exception>
    public void Validate() {
        SignalRNames.RequireHubName(HubName);
        var hasConnectionString = !string.IsNullOrWhiteSpace(ConnectionString);
        if (hasConnectionString && Endpoint != null)
            throw new ArgumentException("Set either ConnectionString or Endpoint, not both.");
        if (Endpoint != null && (!Endpoint.IsAbsoluteUri || Endpoint.Scheme != Uri.UriSchemeHttps ||
            Endpoint.UserInfo.Length != 0 || Endpoint.Query.Length != 0))
            throw new ArgumentException("Set Endpoint to the HTTPS address of the service.");
        if (!hasConnectionString) return;

        ServiceEndpoint endpoint;
        try {
            endpoint = new ServiceEndpoint(ConnectionString!);
        }
        // The SDK's message can repeat parts of the connection string, so it is not kept.
        catch (Exception) {
            throw new ArgumentException("ConnectionString is not a valid Azure SignalR Service connection string.");
        }

        // Asked of the SDK, because a connection string can give addresses in more than one way.
        foreach (var address in new[] { endpoint.ServerEndpoint, endpoint.ClientEndpoint })
            if (address.Scheme != Uri.UriSchemeHttps && !address.IsLoopback)
                throw new ArgumentException("ConnectionString must use HTTPS, except for a local emulator.");
    }
}
