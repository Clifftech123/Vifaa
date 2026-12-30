using Microsoft.Extensions.DependencyInjection;
using Vifaa.SignalR;

namespace Vifaa;

/// <summary>Adds Azure SignalR Service messaging to a Vifaa registration.</summary>
public static class SignalRMessagingBuilderExtensions {
    /// <summary>
    /// Registers <see cref="ISignalRMessagingClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Sets the hub, and how to reach the service.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> or <paramref name="configure"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddSignalRMessaging(this VifaaBuilder builder, Action<SignalRMessagingOptions> configure,
        Func<IServiceProvider, ServiceManager>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (configure == null) throw new ArgumentNullException(nameof(configure));
        var options = new SignalRMessagingOptions();
        configure(options);
        options.Validate();
        var hubName = options.HubName!;
        return builder.AddServiceClient<ServiceManager, ISignalRMessagingClient>(factory,
            serviceManager => SignalRMessagingClient.FromClient(serviceManager, hubName),
            options.HasConnection ? (retry, credential) => new SignalRMessagingClient(options, retry, credential) : null,
            "Set ConnectionString or Endpoint in AddSignalRMessaging(options => ...), or register a ServiceManager.");
    }
}
