using Microsoft.Extensions.DependencyInjection;

namespace Vifaa;

/// <summary>Adds Vifaa to an application's services.</summary>
public static class VifaaServiceCollectionExtensions {
    /// <summary>
    /// The <see cref="AddVifaa(IServiceCollection)"/> operation starts a Vifaa registration without shared settings.
    /// Use it when you register the Azure SDK clients yourself, for example with managed identity.
    /// </summary>
    /// <param name="services">
    /// The services of the application.
    /// </param>
    /// <returns>
    /// A <see cref="VifaaBuilder"/> that the service packages add their clients to.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="services"/> is <c>null</c>.
    /// </exception>
    public static VifaaBuilder AddVifaa(this IServiceCollection services) =>
        new VifaaBuilder(services ?? throw new ArgumentNullException(nameof(services)));

    /// <summary>
    /// The <see cref="AddVifaa(IServiceCollection, Action{VifaaOptions})"/> operation sets up the storage account
    /// and retries once, for every client added after it. The settings are checked at startup.
    /// </summary>
    /// <param name="services">
    /// The services of the application.
    /// </param>
    /// <param name="configure">
    /// Sets the values of <see cref="VifaaOptions"/>.
    /// </param>
    /// <returns>
    /// A <see cref="VifaaBuilder"/> that the service packages add their clients to.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="services"/> or <paramref name="configure"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// A retry limit is invalid, a group of settings was set to <c>null</c>, or
    /// <see cref="StorageOptions.ServiceUri"/> was set, which points to one service only.
    /// </exception>
    public static VifaaBuilder AddVifaa(this IServiceCollection services, Action<VifaaOptions> configure) {
        if (configure == null) throw new ArgumentNullException(nameof(configure));
        var builder = services.AddVifaa();

        var options = new VifaaOptions();
        configure(options);
        if (options.Retry == null)
            throw new ArgumentException("Retry cannot be null. Use VifaaRetryOptions.None to turn retries off.", nameof(configure));
        if (options.Storage == null)
            throw new ArgumentException("Storage cannot be null.", nameof(configure));
        options.Retry.Validate();
        if (options.Storage.ServiceUri != null)
            throw new ArgumentException(
                "Storage.ServiceUri points to one service, so it cannot be shared. Register an SDK client for that service instead.",
                nameof(configure));

        services.AddSingleton(options);
        return builder;
    }
}
