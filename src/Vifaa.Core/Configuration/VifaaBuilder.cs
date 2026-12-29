using Microsoft.Extensions.DependencyInjection;

namespace Vifaa;

/// <summary>Composes the Azure modules selected by an application.</summary>
public sealed class VifaaBuilder {
    internal VifaaBuilder(IServiceCollection services) => Services = services;
    /// <summary>The application's service collection.</summary>
    public IServiceCollection Services { get; }
}
