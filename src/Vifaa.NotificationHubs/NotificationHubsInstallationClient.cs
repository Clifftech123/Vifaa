namespace Vifaa.NotificationHubs;

/// <summary>The <see cref="INotificationHubsInstallationClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public partial class NotificationHubsInstallationClient : INotificationHubsInstallationClient {
    private readonly INotificationHubClient _hubClient;

    /// <summary>Connects to a hub with a connection string.</summary>
    /// <param name="options">The connection string and hub.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public NotificationHubsInstallationClient(NotificationHubsInstallationOptions options, VifaaRetryOptions? retry = null) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        _hubClient = new NotificationHubClient(options.ConnectionString, options.HubName,
            NotificationHubsSettingsFactory.CreateWithRetries(retry ?? VifaaRetryOptions.Default));
    }

    private NotificationHubsInstallationClient(INotificationHubClient hubClient) =>
        _hubClient = hubClient ?? throw new ArgumentNullException(nameof(hubClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="hubClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="hubClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="hubClient"/> is null.</exception>
    public static NotificationHubsInstallationClient FromClient(INotificationHubClient hubClient) => new(hubClient);

    private static Task RunAsync(Func<Task> request, string failureMessage, CancellationToken cancellationToken) =>
        NotificationHubsRequestExecutor.ExecuteAsync(async () => {
            await request().ConfigureAwait(false);
            return true;
        }, failureMessage, cancellationToken);
}
