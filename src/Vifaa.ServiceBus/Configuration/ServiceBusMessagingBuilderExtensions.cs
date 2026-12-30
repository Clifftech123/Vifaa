using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.ServiceBus;
using Vifaa.ServiceBus;

namespace Vifaa;

/// <summary>Adds Service Bus to a Vifaa registration.</summary>
public static class ServiceBusMessagingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IServiceBusMessagingClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddServiceBusMessaging(this VifaaBuilder builder, Action<ServiceBusMessagingOptions>? configure = null,
        Func<IServiceProvider, ServiceBusClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        ServiceBusMessagingOptions? options = null;
        if (configure != null) {
            options = new ServiceBusMessagingOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<ServiceBusClient, IServiceBusMessagingClient>(factory, ServiceBusMessagingClient.FromClient,
            options == null ? null : (retry, credential) => new ServiceBusMessagingClient(options, retry, credential),
            "Set the connection in AddServiceBusMessaging(options => ...), or register a ServiceBusClient.");
    }
}
