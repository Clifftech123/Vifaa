using StackExchange.Redis;
using Vifaa.ManagedRedis;

namespace Vifaa;

/// <summary>Adds an Azure Managed Redis cache to a Vifaa registration.</summary>
public static class ManagedRedisCacheBuilderExtensions {
    /// <summary>
    /// Registers <see cref="IManagedRedisCacheClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with a StackExchange.Redis connection that is registered or made by
    /// <paramref name="factory"/>. Such a connection wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service.</param>
    /// <param name="factory">Optional. Creates the connection to use, for a setup the settings do not cover.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <remarks>Nothing connects at startup. The first operation opens the connection.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddManagedRedisCache(this VifaaBuilder builder, Action<ManagedRedisCacheOptions>? configure = null,
        Func<IServiceProvider, IConnectionMultiplexer>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        ManagedRedisCacheOptions? options = null;
        if (configure != null) {
            options = new ManagedRedisCacheOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<IConnectionMultiplexer, IManagedRedisCacheClient>(factory, ManagedRedisCacheClient.FromClient,
            options == null ? null : (retry, credential) => new ManagedRedisCacheClient(options, retry, credential),
            "Set Endpoint in AddManagedRedisCache(options => ...), or register an IConnectionMultiplexer.");
    }
}
