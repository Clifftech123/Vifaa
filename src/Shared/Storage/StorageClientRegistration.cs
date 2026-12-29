#nullable disable
using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Vifaa;

/// <summary>Registers a storage client from an Azure SDK client or from the options passed to AddVifaa.</summary>
internal static class StorageClientRegistration {
    public static VifaaBuilder AddStorageClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk> factory, Func<TSdk, TContract> fromSdkClient, Func<VifaaOptions, TContract> fromOptions)
        where TSdk : class where TContract : class {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (factory != null) builder.Services.TryAddSingleton(factory);

        // With no SDK client to use, the shared settings must be right. Check them at startup, not on first use.
        if (!builder.Services.Any(service => service.ServiceType == typeof(TSdk)))
            FindOptions(builder.Services)?.Storage.Validate();

        builder.Services.TryAddSingleton<TContract>(provider => {
            // An SDK client the application configured itself wins over the shared settings.
            var sdkClient = provider.GetService<TSdk>();
            if (sdkClient != null) return fromSdkClient(sdkClient);
            var options = provider.GetService<VifaaOptions>();
            if (options != null) return fromOptions(options);
            throw new InvalidOperationException(
                $"No connection is configured for {typeof(TContract).Name}. Set options.Storage in AddVifaa(options => ...), or register a {typeof(TSdk).Name}.");
        });
        return builder;
    }

    private static VifaaOptions FindOptions(IServiceCollection services) =>
        services.LastOrDefault(service => service.ServiceType == typeof(VifaaOptions))?.ImplementationInstance as VifaaOptions;
}
