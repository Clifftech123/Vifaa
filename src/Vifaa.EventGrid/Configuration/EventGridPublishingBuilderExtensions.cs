using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.EventGrid;
using Vifaa.EventGrid;

namespace Vifaa;

/// <summary>Adds Event Grid to a Vifaa registration.</summary>
public static class EventGridPublishingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IEventGridPublishingClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets the topic or domain to publish to, and how to sign in.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddEventGridPublishing(this VifaaBuilder builder, Action<EventGridPublishingOptions>? configure = null,
        Func<IServiceProvider, EventGridPublisherClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        EventGridPublishingOptions? options = null;
        if (configure != null) {
            options = new EventGridPublishingOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<EventGridPublisherClient, IEventGridPublishingClient>(factory, client => EventGridPublishingClient.FromClient(client, options?.Schema ?? EventGridEventSchema.CloudEvents),
            options == null ? null : (retry, credential) => new EventGridPublishingClient(options, retry, credential),
            "Set Endpoint in AddEventGridPublishing(options => ...), or register an EventGridPublisherClient.");
    }
}
