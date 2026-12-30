namespace Vifaa.NotificationHubs;

public partial class NotificationHubsPushClient {
    /// <summary>
    /// The <see cref="SendNotificationAsync"/> operation sends a notification to every device that has at least one of the tags.
    /// A native message reaches only the devices of its platform.
    /// </summary>
    /// <param name="message">
    /// A <see cref="NotificationHubsFcmV1Message"/>, <see cref="NotificationHubsAppleMessage"/> or
    /// <see cref="NotificationHubsTemplateMessage"/>.
    /// </param>
    /// <param name="tags">
    /// From 1 to 20 tags. A tag has up to 120 letters, numbers and the characters <c>_ @ # . : -</c>, or is
    /// <c>$InstallationId:{...}</c> or <c>$UserId:{...}</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsPushResult"/> with the identifiers of the accepted notification.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service. A client that Vifaa creates never retries a send; an Azure SDK client that you supplied keeps its
    /// own retry settings.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A tag, tag expression, message or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<NotificationHubsPushResult> SendNotificationAsync(NotificationHubsPushMessage message, IEnumerable<string> tags, CancellationToken cancellationToken = default) {
        var notification = NotificationHubsNotificationMapper.ToNotification(message);
        return await SendAsync(notification, NotificationHubsTagExpressions.FromTags(tags, nameof(tags)), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="SendNotificationToTagExpressionAsync"/> operation sends a notification to the devices whose tags match an expression,
    /// such as <c>(follows_RedSox || follows_Cardinals) &amp;&amp; location_Boston</c>.
    /// </summary>
    /// <param name="message">
    /// A <see cref="NotificationHubsFcmV1Message"/>, <see cref="NotificationHubsAppleMessage"/> or
    /// <see cref="NotificationHubsTemplateMessage"/>.
    /// </param>
    /// <param name="tagExpression">
    /// Tags combined with <c>&amp;&amp;</c>, <c>||</c>, <c>!</c> and parentheses. It can use 20 tags with only
    /// <c>||</c>, 10 with <c>&amp;&amp;</c> and no <c>||</c>, and 6 otherwise.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsPushResult"/> with the identifiers of the accepted notification.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service. A client that Vifaa creates never retries a send; an Azure SDK client that you supplied keeps its
    /// own retry settings.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A tag, tag expression, message or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<NotificationHubsPushResult> SendNotificationToTagExpressionAsync(NotificationHubsPushMessage message, string tagExpression, CancellationToken cancellationToken = default) {
        var notification = NotificationHubsNotificationMapper.ToNotification(message);
        NotificationHubsTagExpressions.Require(tagExpression, nameof(tagExpression));
        return await SendAsync(notification, tagExpression, cancellationToken).ConfigureAwait(false);
    }

    private async Task<NotificationHubsPushResult> SendAsync(Notification notification, string tagExpression, CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        // The message names neither the tags, which can identify a user, nor the content.
        var outcome = await NotificationHubsRequestExecutor.ExecuteAsync(
            () => _hubClient.SendNotificationAsync(notification, tagExpression, cancellationToken),
            "Failed to send the notification.", cancellationToken).ConfigureAwait(false);
        return new NotificationHubsPushResult(
            string.IsNullOrEmpty(outcome.NotificationId) ? null : outcome.NotificationId, outcome.TrackingId);
    }
}
