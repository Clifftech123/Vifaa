#nullable enable
using System;
using System.Linq;
using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Vifaa;

/// <summary>Registers a client from an Azure SDK client, or from the settings of the service's package.</summary>
internal static class ServiceClientRegistration {
    /// <summary>Registers a client that never signs in with an identity.</summary>
    public static VifaaBuilder AddServiceClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk>? factory, Func<TSdk, TContract> fromSdkClient,
        Func<VifaaRetryOptions, TContract>? fromSettings, string howToConnect)
        where TSdk : class where TContract : class =>
        builder.AddServiceClient(factory, fromSdkClient,
            fromSettings == null ? null : (retry, _) => fromSettings(retry), howToConnect);

    /// <summary>
    /// Registers a client that can sign in with an identity. <paramref name="fromSettings"/> is given the credential
    /// set up through Vifaa.Identity, or null when there is none and the package uses its own default.
    /// </summary>
    public static VifaaBuilder AddServiceClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk>? factory, Func<TSdk, TContract> fromSdkClient,
        Func<VifaaRetryOptions, TokenCredential?, TContract>? fromSettings, string howToConnect)
        where TSdk : class where TContract : class {
        if (factory != null) builder.Services.TryAddSingleton(factory);
        if (fromSettings == null && !builder.Services.Any(service => service.ServiceType == typeof(TSdk)))
            throw new ArgumentException(howToConnect);

        builder.Services.TryAddSingleton<TContract>(provider => {
            // An SDK client the application configured itself wins over the settings.
            var sdkClient = provider.GetService<TSdk>();
            if (sdkClient != null) return fromSdkClient(sdkClient);
            if (fromSettings == null) throw new InvalidOperationException(howToConnect);
            var retry = provider.GetService<VifaaOptions>()?.Retry ?? VifaaRetryOptions.Default;
            // Looked up here, not above, so the order in which the application calls the Add methods does not matter.
            return fromSettings(retry, RegisteredCredential.Find(builder.Services, provider));
        });
        return builder;
    }
}
