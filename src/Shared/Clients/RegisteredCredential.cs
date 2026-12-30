#nullable enable
using System;
using System.Linq;
using Azure.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Vifaa;

/// <summary>
/// The credential an application sets up through Vifaa.Identity. It is registered under a key, so a
/// <see cref="TokenCredential"/> that the application registered for its own use is never picked up.
/// </summary>
internal static class RegisteredCredential {
    // Every package compiles its own copy of this class, so the key is a contract between packages. Never change it.
    internal const string ServiceKey = "Vifaa.Identity";

    /// <summary>Tells whether a credential was set up. Only this exact key counts, not <c>KeyedService.AnyKey</c>.</summary>
    internal static bool IsRegistered(IServiceCollection services) => services.Any(service =>
        service.IsKeyedService && service.ServiceType == typeof(TokenCredential) && Equals(service.ServiceKey, ServiceKey));

    /// <summary>Returns the credential, or null when none was set up.</summary>
    internal static TokenCredential? Find(IServiceCollection services, IServiceProvider provider) =>
        IsRegistered(services) ? provider.GetRequiredKeyedService<TokenCredential>(ServiceKey) : null;
}
