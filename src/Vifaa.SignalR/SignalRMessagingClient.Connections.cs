namespace Vifaa.SignalR;

public partial class SignalRMessagingClient {
    /// <summary>
    /// The <see cref="UserExistsAsync"/> operation checks whether a user has a connection to the hub now.
    /// </summary>
    /// <param name="userId">
    /// The ID of the user: the one the user's clients signed in with.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> if the user has at least one connection; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    public Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        return UseHubAsync(hub => hub.ClientManager.UserExistsAsync(userId, cancellationToken),
            $"Failed to check whether a user is connected.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="NegotiateAsync"/> operation creates the address and access token that a user's client connects
    /// with. Return them from the negotiate endpoint of your application.
    /// </summary>
    /// <param name="userId">
    /// The ID to give the client. Authorize the caller before you pass it: the token lets its holder act as this
    /// user.
    /// </param>
    /// <param name="tokenLifetime">
    /// Optional. How long the token can be used to connect. The default is one hour.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="SignalRClientConnection"/> with the address and the token.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    public Task<SignalRClientConnection> NegotiateAsync(string userId, TimeSpan? tokenLifetime = null, CancellationToken cancellationToken = default) {
        SignalRNames.RequireUserId(userId);
        if (tokenLifetime <= TimeSpan.Zero || tokenLifetime > TimeSpan.FromDays(365))
            throw new ArgumentOutOfRangeException(nameof(tokenLifetime), "A token lifetime is longer than zero and at most 365 days.");
        var negotiation = new NegotiationOptions { UserId = userId };
        if (tokenLifetime != null) negotiation.TokenLifetime = tokenLifetime.Value;
        return UseHubAsync(async hub => {
            var response = await hub.NegotiateAsync(negotiation, cancellationToken).ConfigureAwait(false);
            return new SignalRClientConnection(response.Url!, response.AccessToken!);
        }, $"Failed to create a connection for a user.", cancellationToken);
    }
}
