#nullable disable
using System;
using System.Linq;
using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Vifaa;

/// <summary>Registers a storage client from an Azure SDK client or from the options passed to AddVifaa.</summary>
internal static class StorageClientRegistration {
    /// <summary>Registers a client that never signs in with an identity.</summary>
    public static VifaaBuilder AddStorageClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk> factory, Func<TSdk, TContract> fromSdkClient, Func<VifaaOptions, TContract> fromOptions)
        where TSdk : class where TContract : class =>
        builder.AddStorageClient(factory, fromSdkClient, fromOptions, fromCredential: null);

    /// <summary>
    /// Registers a client that can sign in with an identity. <paramref name="fromCredential"/> is used when the
    /// options hold an account name and no secret, and a credential was set up through Vifaa.Identity.
    /// </summary>
    public static VifaaBuilder AddStorageClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk> factory, Func<TSdk, TContract> fromSdkClient, Func<VifaaOptions, TContract> fromOptions,
        Func<VifaaOptions, TokenCredential, TContract> fromCredential)
        where TSdk : class where TContract : class {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (factory != null) builder.Services.TryAddSingleton(factory);

        // With no SDK client to use, the shared settings must be right. Check them at startup, not on first use.
        if (!builder.Services.Any(service => service.ServiceType == typeof(TSdk))) {
            var storage = FindOptions(builder.Services)?.Storage;
            if (fromCredential == null || storage == null || !StorageClientFactory.HasOnlyAccountName(storage))
                storage?.Validate();
            else {
                StorageClientFactory.ValidateAddress(storage);
                if (!RegisteredCredential.IsRegistered(builder.Services))
                    throw new ArgumentException("Choose either a shared key or a SAS token. " +
                        "To sign in with an identity instead, call AddManagedIdentity() from Vifaa.Identity before adding the storage client.");
            }
        }

        builder.Services.TryAddSingleton<TContract>(provider => {
            // An SDK client the application configured itself wins over the shared settings.
            var sdkClient = provider.GetService<TSdk>();
            if (sdkClient != null) return fromSdkClient(sdkClient);
            var options = provider.GetService<VifaaOptions>();
            if (options != null) {
                var credential = fromCredential != null && StorageClientFactory.HasOnlyAccountName(options.Storage)
                    ? RegisteredCredential.Find(builder.Services, provider) : null;
                return credential != null ? fromCredential(options, credential) : fromOptions(options);
            }
            throw new InvalidOperationException(
                $"No connection is configured for {typeof(TContract).Name}. Set options.Storage in AddVifaa(options => ...), or register a {typeof(TSdk).Name}.");
        });
        return builder;
    }

    private static VifaaOptions FindOptions(IServiceCollection services) =>
        services.LastOrDefault(service => service.ServiceType == typeof(VifaaOptions))?.ImplementationInstance as VifaaOptions;
}
