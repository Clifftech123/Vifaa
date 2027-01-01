using Azure.Messaging.EventHubs.Consumer;
using Vifaa.EventHubs;

namespace Vifaa;

/// <summary>Registers <see cref="IEventHubsReadingClient"/>.</summary>
public static class EventHubsReadingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IEventHubsReadingClient"/> as a singleton, with the event hub from
    /// <paramref name="configure"/>, or with an <see cref="EventHubConsumerClient"/> that the application registered or
    /// passes in <paramref name="factory"/>.
    /// </summary>
    /// <param name="builder">The Vifaa builder.</param>
    /// <param name="configure">Optional. Sets the event hub and consumer group.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use.</param>
    /// <returns>The same <paramref name="builder"/>, to add more clients.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">Neither settings nor an Azure SDK client were given, or the settings are invalid.</exception>
    public static VifaaBuilder AddEventHubsReading(this VifaaBuilder builder, Action<EventHubsReadingOptions>? configure = null,
        Func<IServiceProvider, EventHubConsumerClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        EventHubsReadingOptions? options = null;
        if (configure != null) {
            options = new EventHubsReadingOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<EventHubConsumerClient, IEventHubsReadingClient>(factory, EventHubsReadingClient.FromClient,
            options == null ? null : (retry, credential) => new EventHubsReadingClient(options, retry, credential),
            "Set the connection and EventHubName in AddEventHubsReading(options => ...), or register an EventHubConsumerClient.");
    }
}
