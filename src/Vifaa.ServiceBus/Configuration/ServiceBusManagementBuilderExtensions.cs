using Azure.Messaging.ServiceBus.Administration;
using Vifaa.ServiceBus;

namespace Vifaa;

/// <summary>Registers <see cref="IServiceBusManagementClient"/>.</summary>
public static class ServiceBusManagementBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IServiceBusManagementClient"/> as a singleton, with the namespace from
    /// <paramref name="configure"/>, or with a <see cref="ServiceBusAdministrationClient"/> that the application
    /// registered or passes in <paramref name="factory"/>.
    /// </summary>
    /// <param name="builder">The Vifaa builder.</param>
    /// <param name="configure">Optional. Sets the namespace to manage.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use.</param>
    /// <returns>The same <paramref name="builder"/>, to add more clients.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">Neither settings nor an Azure SDK client were given, or the settings are invalid.</exception>
    public static VifaaBuilder AddServiceBusManagement(this VifaaBuilder builder, Action<ServiceBusManagementOptions>? configure = null,
        Func<IServiceProvider, ServiceBusAdministrationClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        ServiceBusManagementOptions? options = null;
        if (configure != null) {
            options = new ServiceBusManagementOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<ServiceBusAdministrationClient, IServiceBusManagementClient>(factory, ServiceBusManagementClient.FromClient,
            options == null ? null : (retry, credential) => new ServiceBusManagementClient(options, retry, credential),
            "Set the connection in AddServiceBusManagement(options => ...), or register a ServiceBusAdministrationClient.");
    }
}
