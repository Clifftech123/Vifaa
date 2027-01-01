namespace Vifaa.NotificationHubs.Models;

/// <summary>What happened to a notification that was sent: its state and, per platform, how many deliveries ended each way.</summary>
public sealed class NotificationHubsNotificationOutcome {
    /// <summary>The id of the notification.</summary>
    public string NotificationId { get; set; } = string.Empty;

    /// <summary>The state, such as <c>Enqueued</c>, <c>Processing</c>, <c>Completed</c> or <c>Abandoned</c>.</summary>
    public string State { get; set; } = string.Empty;

    /// <summary>When the hub accepted it.</summary>
    public DateTimeOffset? EnqueuedOn { get; set; }

    /// <summary>When the hub started sending it.</summary>
    public DateTimeOffset? StartedOn { get; set; }

    /// <summary>When the hub finished.</summary>
    public DateTimeOffset? EndedOn { get; set; }

    /// <summary>
    /// For each platform, such as <c>Apns</c> or <c>FcmV1</c>, the count of each outcome, such as <c>Success</c>
    /// or <c>InvalidToken</c>.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> Outcomes { get; set; } =
        new Dictionary<string, IReadOnlyDictionary<string, long>>();

    /// <summary>A link to a file with the error of each failed delivery, when there were any.</summary>
    public Uri? ErrorDetailsUri { get; set; }
}
