using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.WebPubSub;
using Vifaa.WebPubSub;

namespace Vifaa;

/// <summary>Adds Web PubSub to a Vifaa registration.</summary>
public static class WebPubSubMessagingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IWebPubSubMessagingClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service and which hub to use.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddWebPubSubMessaging(this VifaaBuilder builder, Action<WebPubSubMessagingOptions>? configure = null,
        Func<IServiceProvider, WebPubSubServiceClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        WebPubSubMessagingOptions? options = null;
        if (configure != null) {
            options = new WebPubSubMessagingOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<WebPubSubServiceClient, IWebPubSubMessagingClient>(factory, WebPubSubMessagingClient.FromClient,
            options == null ? null : (retry, credential) => new WebPubSubMessagingClient(options, retry, credential),
            "Set the connection and HubName in AddWebPubSubMessaging(options => ...), or register a WebPubSubServiceClient.");
    }
}
