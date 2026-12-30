namespace Vifaa.WebPubSub;

public partial class WebPubSubMessagingClient {
    /// <summary>
    /// The <see cref="GetClientAccessUriAsync"/> operation creates the address a client uses to connect to the hub.
    /// The address is a secret. With an access key it is made locally; otherwise the service is asked for it.
    /// </summary>
    /// <param name="options">
    /// Optional. The user, roles, groups and lifetime of the connection. Without it the connection has no user,
    /// no roles and no groups, and the address works for 1 hour.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="WebPubSubClientAccessUri"/> with the address.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task<WebPubSubClientAccessUri> GetClientAccessUriAsync(WebPubSubClientAccessOptions? options = null, CancellationToken cancellationToken = default) {
        options ??= new WebPubSubClientAccessOptions();
        if (options.UserId != null)
            Guard.Identifier(options.UserId, nameof(options));
        if (options.ExpiresAfter < TimeSpan.FromMinutes(1) || options.ExpiresAfter > TimeSpan.FromDays(365))
            throw new ArgumentException("ExpiresAfter must be from 1 minute to 365 days.", nameof(options));
        var roles = WebPubSubNames.All(options.Roles, Guard.NotBlank, nameof(options));
        var groups = WebPubSubNames.All(options.Groups, WebPubSubNames.Group, nameof(options));
        return CreateClientAccessUriAsync(options.ExpiresAfter, options.UserId, roles, groups, cancellationToken);
    }

    private async Task<WebPubSubClientAccessUri> CreateClientAccessUriAsync(TimeSpan expiresAfter, string? userId,
        List<string> roles, List<string> groups, CancellationToken cancellationToken) {
        var uri = await WebPubSubRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetClientAccessUriAsync(expiresAfter, userId, roles, groups,
                WebPubSubClientProtocol.Default, cancellationToken),
            "Failed to create a client access address.", cancellationToken).ConfigureAwait(false);
        return new WebPubSubClientAccessUri(uri);
    }
}
