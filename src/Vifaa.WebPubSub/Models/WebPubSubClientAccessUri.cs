namespace Vifaa.WebPubSub.Models;

/// <summary>The address a client uses to open its WebSocket connection. It is a secret.</summary>
/// <remarks>
/// The address holds an access token, so anyone who has it can connect as that client until it expires. Send it only to
/// that client, over HTTPS, and keep it out of logs. It is read with <see cref="GetUri"/> so that <see cref="ToString"/>,
/// serializers and loggers which read properties do not pick it up.
/// </remarks>
public sealed class WebPubSubClientAccessUri {
    private readonly Uri _uri;

    /// <summary>Holds an address, for example in a test of your own code.</summary>
    /// <param name="uri">The address with its access token.</param>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is <c>null</c>.</exception>
    public WebPubSubClientAccessUri(Uri uri) => _uri = uri ?? throw new ArgumentNullException(nameof(uri));

    /// <summary>Returns the address with its access token. Treat it like a password.</summary>
    /// <returns>A <see cref="Uri"/> that starts with <c>wss</c>.</returns>
    public Uri GetUri() => _uri;

    /// <summary>Describes the object without the address.</summary>
    /// <returns>A fixed text that does not hold the address.</returns>
    public override string ToString() => "Web PubSub client access address (hidden)";
}
