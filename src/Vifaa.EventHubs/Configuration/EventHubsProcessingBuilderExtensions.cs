using Azure.Messaging.EventHubs;
using Vifaa.EventHubs;

namespace Vifaa;

/// <summary>Adds reading from Event Hubs to a Vifaa registration.</summary>
public static class EventHubsProcessingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IEventHubsProcessingClient"/> as a singleton. Only the first call counts; a later one is
    /// ignored. It connects with the settings from <paramref name="configure"/>, or with an Azure SDK client that is
    /// registered or made by <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the event hub and the checkpoint container.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddEventHubsProcessing(this VifaaBuilder builder, Action<EventHubsProcessingOptions>? configure = null,
        Func<IServiceProvider, EventProcessorClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        EventHubsProcessingOptions? options = null;
        if (configure != null) {
            options = new EventHubsProcessingOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<EventProcessorClient, IEventHubsProcessingClient>(factory, EventHubsProcessingClient.FromClient,
            options == null ? null : (retry, credential) => new EventHubsProcessingClient(options, retry, credential),
            "Set the event hub and the checkpoint container in AddEventHubsProcessing(options => ...), or register an EventProcessorClient.");
    }
}
