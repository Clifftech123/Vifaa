using Microsoft.Extensions.DependencyInjection;

namespace Vifaa;

/// <summary>
/// Returned by <c>AddVifaa</c>. Each service package adds its client to it, such as <c>AddBlobStorage()</c>.
/// </summary>
public sealed class VifaaBuilder {
    internal VifaaBuilder(IServiceCollection services) => Services = services;

    /// <summary>The services of the application.</summary>
    public IServiceCollection Services { get; }
}
