using Vifaa.NotificationHubs;

namespace Vifaa;

/// <summary>Adds Notification Hubs installations to a Vifaa registration.</summary>
public static class NotificationHubsInstallationsBuilderExtensions {
    /// <summary>
    /// Registers <see cref="INotificationHubsInstallationClient"/> as a singleton. Only the first call counts. It connects with the
    /// settings from <paramref name="configure"/>, or with a <see cref="NotificationHubClient"/> that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets the connection string and hub.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddNotificationHubsInstallations(this VifaaBuilder builder, Action<NotificationHubsInstallationOptions>? configure = null,
        Func<IServiceProvider, NotificationHubClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        NotificationHubsInstallationOptions? options = null;
        if (configure != null) {
            options = new NotificationHubsInstallationOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<NotificationHubClient, INotificationHubsInstallationClient>(factory, NotificationHubsInstallationClient.FromClient,
            options == null ? null : retry => new NotificationHubsInstallationClient(options, retry),
            "Set ConnectionString and HubName in AddNotificationHubsInstallations(options => ...), or register a NotificationHubClient.");
    }
}
