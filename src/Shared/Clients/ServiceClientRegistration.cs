#nullable enable
using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Vifaa;

/// <summary>Registers a client from an Azure SDK client, or from the settings of the service's package.</summary>
internal static class ServiceClientRegistration {
    public static VifaaBuilder AddServiceClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk>? factory, Func<TSdk, TContract> fromSdkClient,
        Func<VifaaRetryOptions, TContract>? fromSettings, string howToConnect)
        where TSdk : class where TContract : class {
        if (factory != null) builder.Services.TryAddSingleton(factory);
        if (fromSettings == null && !builder.Services.Any(service => service.ServiceType == typeof(TSdk)))
            throw new ArgumentException(howToConnect);

        builder.Services.TryAddSingleton<TContract>(provider => {
            // An SDK client the application configured itself wins over the settings.
            var sdkClient = provider.GetService<TSdk>();
            if (sdkClient != null) return fromSdkClient(sdkClient);
            var retry = provider.GetService<VifaaOptions>()?.Retry ?? VifaaRetryOptions.Default;
            return fromSettings != null ? fromSettings(retry) : throw new InvalidOperationException(howToConnect);
        });
        return builder;
    }
}
