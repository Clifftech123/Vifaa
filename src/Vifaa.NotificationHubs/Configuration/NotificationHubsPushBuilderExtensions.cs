using Microsoft.Azure.NotificationHubs;
using Microsoft.Extensions.DependencyInjection;
using Vifaa.NotificationHubs;

namespace Vifaa;

/// <summary>Adds Notification Hubs push notifications to a Vifaa registration.</summary>
public static class NotificationHubsPushBuilderExtensions {
    /// <summary>
    /// Registers <see cref="INotificationHubsPushClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddNotificationHubsPush(this VifaaBuilder builder, Action<NotificationHubsPushOptions>? configure = null,
        Func<IServiceProvider, NotificationHubClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        NotificationHubsPushOptions? options = null;
        if (configure != null) {
            options = new NotificationHubsPushOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<NotificationHubClient, INotificationHubsPushClient>(factory, NotificationHubsPushClient.FromClient,
            options == null ? null : retry => new NotificationHubsPushClient(options, retry),
            "Set ConnectionString and HubName in AddNotificationHubsPush(options => ...), or register a NotificationHubClient.");
    }
}
