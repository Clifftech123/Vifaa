namespace Vifaa.NotificationHubs;

public partial class NotificationHubsPushClient {
    // The service takes at most this many device handles in one direct batch.
    private const int MaxDirectHandles = 1000;

    /// <inheritdoc/>
    public async Task<NotificationHubsPushResult> SendNotificationToAllAsync(NotificationHubsPushMessage message, CancellationToken cancellationToken = default) {
        var notification = NotificationHubsNotificationMapper.ToNotification(message);
        cancellationToken.ThrowIfCancellationRequested();
        var outcome = await NotificationHubsRequestExecutor.ExecuteAsync(
            () => _hubClient.SendNotificationAsync(notification, cancellationToken),
            "Failed to send the notification.", cancellationToken).ConfigureAwait(false);
        return ToResult(outcome);
    }

    /// <inheritdoc/>
    public async Task<NotificationHubsPushResult> SendDirectNotificationAsync(NotificationHubsPushMessage message, IEnumerable<string> deviceHandles, CancellationToken cancellationToken = default) {
        var notification = NotificationHubsNotificationMapper.ToNotification(message);
        if (deviceHandles == null) throw new ArgumentNullException(nameof(deviceHandles));
        var handles = deviceHandles.Distinct(StringComparer.Ordinal).ToList();
        if (handles.Count is 0 or > MaxDirectHandles || handles.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException($"Give 1 to {MaxDirectHandles} device handles, none empty.", nameof(deviceHandles));
        cancellationToken.ThrowIfCancellationRequested();
        // The message never names a handle: it identifies a device.
        var outcome = await NotificationHubsRequestExecutor.ExecuteAsync(
            () => handles.Count == 1
                ? _hubClient.SendDirectNotificationAsync(notification, handles[0], cancellationToken)
                : _hubClient.SendDirectNotificationAsync(notification, handles, cancellationToken),
            "Failed to send the notification to the devices.", cancellationToken).ConfigureAwait(false);
        return ToResult(outcome);
    }

    /// <inheritdoc/>
    public async Task<NotificationHubsScheduledNotification> ScheduleNotificationAsync(NotificationHubsPushMessage message, DateTimeOffset scheduledTime, string? tagExpression = null, CancellationToken cancellationToken = default) {
        var notification = NotificationHubsNotificationMapper.ToNotification(message);
        if (tagExpression != null) NotificationHubsTagExpressions.Require(tagExpression, nameof(tagExpression));
        if (scheduledTime <= DateTimeOffset.UtcNow)
            throw new ArgumentOutOfRangeException(nameof(scheduledTime), "Schedule the notification for a time in the future.");
        cancellationToken.ThrowIfCancellationRequested();
        var scheduled = await NotificationHubsRequestExecutor.ExecuteAsync(
            () => tagExpression == null
                ? _hubClient.ScheduleNotificationAsync(notification, scheduledTime, cancellationToken)
                : _hubClient.ScheduleNotificationAsync(notification, scheduledTime, tagExpression, cancellationToken),
            "Failed to schedule the notification.", cancellationToken).ConfigureAwait(false);
        return new NotificationHubsScheduledNotification {
            ScheduledNotificationId = scheduled.ScheduledNotificationId,
            ScheduledTime = scheduled.ScheduledTime,
            TrackingId = scheduled.TrackingId
        };
    }

    /// <inheritdoc/>
    public Task CancelScheduledNotificationAsync(string scheduledNotificationId, CancellationToken cancellationToken = default) {
        Guard.Identifier(scheduledNotificationId, nameof(scheduledNotificationId));
        return NotificationHubsRequestExecutor.ExecuteAsync(async () => {
            await _hubClient.CancelNotificationAsync(scheduledNotificationId, cancellationToken).ConfigureAwait(false);
            return true;
        }, "Failed to cancel the scheduled notification.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<NotificationHubsNotificationOutcome> GetNotificationOutcomeAsync(string notificationId, CancellationToken cancellationToken = default) {
        Guard.Identifier(notificationId, nameof(notificationId));
        var details = await NotificationHubsRequestExecutor.ExecuteAsync(
            () => _hubClient.GetNotificationOutcomeDetailsAsync(notificationId, cancellationToken),
            "Failed to read the outcome of the notification.", cancellationToken).ConfigureAwait(false);
        var outcomes = new Dictionary<string, IReadOnlyDictionary<string, long>>(StringComparer.Ordinal);
        Add(outcomes, "Apns", details.ApnsOutcomeCounts);
        Add(outcomes, "FcmV1", details.FcmV1OutcomeCounts);
        Add(outcomes, "Wns", details.WnsOutcomeCounts);
        return new NotificationHubsNotificationOutcome {
            NotificationId = details.NotificationId ?? notificationId,
            State = details.State.ToString(),
            EnqueuedOn = details.EnqueueTime,
            StartedOn = details.StartTime,
            EndedOn = details.EndTime,
            Outcomes = outcomes,
            ErrorDetailsUri = Uri.TryCreate(details.PnsErrorDetailsUri, UriKind.Absolute, out var errors) ? errors : null
        };
    }

    /// <inheritdoc/>
    public Task<Uri> GetFeedbackContainerUriAsync(CancellationToken cancellationToken = default) =>
        NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.GetFeedbackContainerUriAsync(cancellationToken),
            "Failed to read the address of the feedback container.", cancellationToken);

    private static NotificationHubsPushResult ToResult(NotificationOutcome outcome) =>
        new(string.IsNullOrEmpty(outcome.NotificationId) ? null : outcome.NotificationId, outcome.TrackingId);

    private static void Add(Dictionary<string, IReadOnlyDictionary<string, long>> outcomes, string platform, NotificationOutcomeCollection? counts) {
        if (counts == null || counts.Count == 0) return;
        outcomes[platform] = counts.ToDictionary(count => count.Key, count => count.Value, StringComparer.Ordinal);
    }
}
