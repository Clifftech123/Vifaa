using System;
using Microsoft.Extensions.DependencyInjection;

using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Azlume;

/// <summary>Composes the Azure modules selected by an application.</summary>
public sealed class AzlumeBuilder {
    internal AzlumeBuilder(IServiceCollection services) => Services = services;
    /// <summary>The application's service collection.</summary>
    public IServiceCollection Services { get; }
}

/// <summary>Entry point for Azlume service registration.</summary>
public static class AzlumeRegistration {
    /// <summary>Register a native client and a singleton adapter without replacing application registrations.</summary>
    public static AzlumeBuilder AddClient<TSdk, TContract>(this AzlumeBuilder builder,
        Func<IServiceProvider, TSdk> factory, Func<TSdk, TContract> adapt)
        where TSdk : class where TContract : class {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (adapt == null) throw new ArgumentNullException(nameof(adapt));
        if (factory != null) builder.Services.TryAddSingleton(factory);
        builder.Services.TryAddSingleton<TContract>(provider => adapt(provider.GetRequiredService<TSdk>()));
        return builder;
    }

    /// <summary>Start with an empty selection. Each installed module supplies its own registration.</summary>
    public static AzlumeBuilder AddAzlume(this IServiceCollection services) =>
        new AzlumeBuilder(services ?? throw new ArgumentNullException(nameof(services)));
}
