using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vifaa.EventGrid;

namespace Vifaa;

/// <summary>Registers <see cref="IEventGridNamespaceClient"/>.</summary>
public static class EventGridNamespaceBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IEventGridNamespaceClient"/> as a singleton. Only the first call counts. It connects with the
    /// settings from <paramref name="configure"/>, or with the client that <paramref name="factory"/> makes from Azure SDK
    /// clients you configured, through <see cref="EventGridNamespaceClient.FromClients"/>. A factory wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets the namespace, the topic and, optionally, an access key.</param>
    /// <param name="factory">Optional. Creates the client from Azure SDK clients that the application configured.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddEventGridNamespace(this VifaaBuilder builder, Action<EventGridNamespaceOptions>? configure = null,
        Func<IServiceProvider, EventGridNamespaceClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (factory != null) {
            builder.Services.TryAddSingleton<IEventGridNamespaceClient>(factory);
            return builder;
        }
        if (configure == null)
            throw new ArgumentException("Set Endpoint and TopicName in AddEventGridNamespace(options => ...), or pass a factory.", nameof(configure));
        var options = new EventGridNamespaceOptions();
        configure(options);
        options.Validate();
        builder.Services.TryAddSingleton<IEventGridNamespaceClient>(provider => new EventGridNamespaceClient(options,
            provider.GetService<VifaaOptions>()?.Retry, RegisteredCredential.Find(builder.Services, provider)));
        return builder;
    }
}
