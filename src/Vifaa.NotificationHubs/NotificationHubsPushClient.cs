namespace Vifaa.NotificationHubs;

/// <summary>The <see cref="INotificationHubsPushClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public partial class NotificationHubsPushClient : INotificationHubsPushClient {
    private readonly INotificationHubClient _hubClient;

    /// <summary>Connects to a hub with a connection string.</summary>
    /// <param name="options">The hub to connect to.</param>
    /// <param name="retry">Retry settings. Sending, the only request this client makes, is never retried. The settings are still checked.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public NotificationHubsPushClient(NotificationHubsPushOptions options, VifaaRetryOptions? retry = null) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        _hubClient = new NotificationHubClient(options.ConnectionString, options.HubName,
            NotificationHubsSettingsFactory.Create(retry ?? VifaaRetryOptions.Default));
    }

    private NotificationHubsPushClient(INotificationHubClient hubClient) =>
        _hubClient = hubClient ?? throw new ArgumentNullException(nameof(hubClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="hubClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="hubClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="hubClient"/> is null.</exception>
    public static NotificationHubsPushClient FromClient(INotificationHubClient hubClient) => new(hubClient);
}
