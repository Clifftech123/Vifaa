namespace Vifaa.SignalR.Models;

/// <summary>What a SignalR client needs to connect to the service.</summary>
/// <remarks>
/// The access token is a secret that lets its holder connect as the user. It is read with
/// <see cref="GetAccessToken"/>, so that loggers and serializers which read properties do not pick it up.
/// </remarks>
public sealed class SignalRClientConnection {
    private readonly string _accessToken;

    /// <summary>Creates the value, for example in a test of code that uses the client.</summary>
    /// <param name="url">The address the client connects to.</param>
    /// <param name="accessToken">The token the client signs in with.</param>
    /// <exception cref="ArgumentNullException">An argument is <c>null</c>.</exception>
    public SignalRClientConnection(string url, string accessToken) {
        Url = url ?? throw new ArgumentNullException(nameof(url));
        _accessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
    }

    /// <summary>The address the client connects to.</summary>
    public string Url { get; }

    /// <summary>The <see cref="GetAccessToken"/> operation returns the token the client signs in with.</summary>
    /// <returns>The access token.</returns>
    public string GetAccessToken() => _accessToken;

    /// <summary>Returns the address, without the token.</summary>
    /// <returns>The value of <see cref="Url"/>.</returns>
    public override string ToString() => Url;
}
