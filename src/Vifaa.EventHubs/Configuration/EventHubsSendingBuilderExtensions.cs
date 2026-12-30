using Azure.Messaging.EventHubs.Producer;
using Vifaa.EventHubs;

namespace Vifaa;

/// <summary>Adds sending to Event Hubs to a Vifaa registration.</summary>
public static class EventHubsSendingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IEventHubsSendingClient"/> as a singleton. Only the first call counts; a later one is
    /// ignored. It connects with the settings from <paramref name="configure"/>, or with an Azure SDK client that is
    /// registered or made by <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the event hub.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddEventHubsSending(this VifaaBuilder builder, Action<EventHubsSendingOptions>? configure = null,
        Func<IServiceProvider, EventHubProducerClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        EventHubsSendingOptions? options = null;
        if (configure != null) {
            options = new EventHubsSendingOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<EventHubProducerClient, IEventHubsSendingClient>(factory, EventHubsSendingClient.FromClient,
            options == null ? null : (retry, credential) => new EventHubsSendingClient(options, retry, credential),
            "Set the connection and EventHubName in AddEventHubsSending(options => ...), or register an EventHubProducerClient.");
    }
}
