namespace Vifaa.NotificationHubs;

/// <summary>Sends push notifications through Azure Notification Hubs to the devices with a tag.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddNotificationHubsPush(...)</c> and inject this interface.</para>
/// <para>It sends only. Devices and their tags are registered with the Notification Hubs SDKs.</para>
/// <para>Vifaa never writes a connection string or the content of a notification to a log or an exception message.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/notificationhubs.md">the Vifaa Notification Hubs guide</see>.</para>
/// </remarks>
public interface INotificationHubsPushClient {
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
    Task<NotificationHubsPushResult> SendNotificationAsync(NotificationHubsPushMessage message, IEnumerable<string> tags, CancellationToken cancellationToken = default);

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
    Task<NotificationHubsPushResult> SendNotificationToTagExpressionAsync(NotificationHubsPushMessage message, string tagExpression, CancellationToken cancellationToken = default);
}
