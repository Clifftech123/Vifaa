using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Vifaa;

/// <summary>Entry point for Vifaa service registration.</summary>
public static class VifaaRegistration {
    /// <summary>Register a native client and a singleton adapter without replacing application registrations.</summary>
    public static VifaaBuilder AddClient<TSdk, TContract>(this VifaaBuilder builder,
        Func<IServiceProvider, TSdk> factory, Func<TSdk, TContract> adapt)
        where TSdk : class where TContract : class {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (adapt == null) throw new ArgumentNullException(nameof(adapt));
        if (factory != null) builder.Services.TryAddSingleton(factory);
        builder.Services.TryAddSingleton<TContract>(provider => adapt(provider.GetRequiredService<TSdk>()));
        return builder;
    }

    /// <summary>Start with an empty selection. Each installed module supplies its own registration.</summary>
    public static VifaaBuilder AddVifaa(this IServiceCollection services) =>
        new VifaaBuilder(services ?? throw new ArgumentNullException(nameof(services)));

    /// <summary>Configure Vifaa once for every client added after this call.</summary>
    /// <exception cref="ArgumentException">Thrown at startup when a setting is invalid.</exception>
    public static VifaaBuilder AddVifaa(this IServiceCollection services, Action<VifaaOptions> configure) {
        if (configure == null) throw new ArgumentNullException(nameof(configure));
        var builder = services.AddVifaa();
        var options = new VifaaOptions();
        configure(options);
        if (options.Retry == null) throw new ArgumentException("Retry cannot be null. Use RetryOptions.None to turn retries off.", nameof(configure));
        if (options.Storage == null) throw new ArgumentException("Storage cannot be null.", nameof(configure));
        options.Retry.Validate();
        if (options.Storage.ServiceUri != null)
            throw new ArgumentException("Storage.ServiceUri points to one service, so it cannot be shared. Register an SDK client for that service instead.", nameof(configure));
        services.AddSingleton(options);
        return builder;
    }
}
