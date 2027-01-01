namespace Vifaa.NotificationHubs;

/// <summary>Sends push notifications through Azure Notification Hubs to the devices with a tag.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddNotificationHubsPush(...)</c> and inject this interface.</para>
/// <para>It sends. Devices and their tags are registered with <see cref="INotificationHubsInstallationClient"/>, or from the devices with the Notification Hubs SDKs.</para>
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

    /// <summary>
    /// The <see cref="SendNotificationToAllAsync"/> operation sends a notification to every device of the hub. A
    /// native message reaches only the devices of its platform.
    /// </summary>
    /// <param name="message">
    /// A <see cref="NotificationHubsFcmV1Message"/>, <see cref="NotificationHubsAppleMessage"/>,
    /// <see cref="NotificationHubsWindowsMessage"/>, <see cref="NotificationHubsBaiduMessage"/> or
    /// <see cref="NotificationHubsTemplateMessage"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsPushResult"/> with the notification id (Standard tier) and the tracking id.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<NotificationHubsPushResult> SendNotificationToAllAsync(NotificationHubsPushMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendDirectNotificationAsync"/> operation sends a notification straight to device handles,
    /// without tags or installations.
    /// </summary>
    /// <param name="message">
    /// A native message for the platform of the handles. Template messages need installations, so they are not sent
    /// this way.
    /// </param>
    /// <param name="deviceHandles">
    /// The device tokens or channels: 1 to 1000, all of the same platform.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsPushResult"/> with the notification id (Standard tier) and the tracking id.
    /// </returns>
    /// <remarks>
    /// Sending to more than one handle in one request needs the Standard tier. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<NotificationHubsPushResult> SendDirectNotificationAsync(NotificationHubsPushMessage message, IEnumerable<string> deviceHandles, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ScheduleNotificationAsync"/> operation asks the hub to send a notification later.
    /// </summary>
    /// <param name="message">
    /// A <see cref="NotificationHubsFcmV1Message"/>, <see cref="NotificationHubsAppleMessage"/>,
    /// <see cref="NotificationHubsWindowsMessage"/>, <see cref="NotificationHubsBaiduMessage"/> or
    /// <see cref="NotificationHubsTemplateMessage"/>.
    /// </param>
    /// <param name="scheduledTime">
    /// When to send it. The hub sends it within minutes of this time.
    /// </param>
    /// <param name="tagExpression">
    /// Optional. The devices to reach, as a tag expression. Every device when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsScheduledNotification"/> with the id to cancel it.
    /// </returns>
    /// <remarks>
    /// Needs the Standard tier. An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="scheduledTime"/> is not in the future.
    /// </exception>
    Task<NotificationHubsScheduledNotification> ScheduleNotificationAsync(NotificationHubsPushMessage message, DateTimeOffset scheduledTime, string? tagExpression = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CancelScheduledNotificationAsync"/> operation cancels a scheduled notification that has not
    /// been sent yet.
    /// </summary>
    /// <param name="scheduledNotificationId">
    /// The id <see cref="ScheduleNotificationAsync"/> returned.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when it is cancelled.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CancelScheduledNotificationAsync(string scheduledNotificationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetNotificationOutcomeAsync"/> operation reads what happened to a sent notification: its
    /// state and how each delivery ended, per platform.
    /// </summary>
    /// <param name="notificationId">
    /// The id in <see cref="NotificationHubsPushResult.NotificationId"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsNotificationOutcome"/>.
    /// </returns>
    /// <remarks>
    /// Needs the Standard tier. The outcome is kept for 30 minutes after it is final. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<NotificationHubsNotificationOutcome> GetNotificationOutcomeAsync(string notificationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFeedbackContainerUriAsync"/> operation returns the address of the Blob container where the
    /// hub writes which devices the push services rejected.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A read-only SAS address of the container.
    /// </returns>
    /// <remarks>
    /// Needs the Standard tier. An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    Task<Uri> GetFeedbackContainerUriAsync(CancellationToken cancellationToken = default);
}
