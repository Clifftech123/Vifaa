using Microsoft.Extensions.DependencyInjection;
using Vifaa.Functions;

namespace Vifaa;

/// <summary>Adds Azure SDK clients, connected as Azure Functions writes connections, to a Vifaa registration.</summary>
public static class FunctionsConnectionBuilderExtensions {
    /// <summary>
    /// The <see cref="AddClientFromConnection{TClient}"/> operation reads a named connection, creates an Azure SDK
    /// client from it and registers it as a singleton. Call it before the <c>Add...()</c> method of the service
    /// package, which then uses that client.
    /// </summary>
    /// <typeparam name="TClient">The Azure SDK client, such as <c>ServiceBusClient</c>.</typeparam>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configuration">The app's settings, such as <c>builder.Configuration</c>.</param>
    /// <param name="connectionName">The name of the connection, as a trigger's <c>Connection</c> property gives it.</param>
    /// <param name="create">
    /// Creates the client. It runs once, during this call, so a wrong setting stops the app at startup.
    /// The client's retry settings are those you give it here, not the ones in <see cref="VifaaOptions"/>.
    /// </param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <remarks>
    /// One client of each type can be registered. When one already is, this call keeps it and does nothing:
    /// the connection is not read and <paramref name="create"/> does not run.
    /// </remarks>
    /// <exception cref="ArgumentNullException">An argument is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="connectionName"/> is empty or is not a name.</exception>
    /// <exception cref="InvalidOperationException">
    /// The connection is missing or invalid, a setting <paramref name="create"/> asked for is wrong, or
    /// <paramref name="create"/> returned <c>null</c>.
    /// </exception>
    public static VifaaBuilder AddClientFromConnection<TClient>(this VifaaBuilder builder, IConfiguration configuration,
        string connectionName, Func<FunctionsConnection, TClient> create) where TClient : class {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (configuration == null) throw new ArgumentNullException(nameof(configuration));
        Guard.NotBlank(connectionName, nameof(connectionName));
        if (create == null) throw new ArgumentNullException(nameof(create));

        if (builder.Services.Any(service => service.ServiceType == typeof(TClient) && !service.IsKeyedService))
            return builder;

        var client = create(FunctionsConnectionReader.Read(configuration, connectionName))
            ?? throw new InvalidOperationException($"No {typeof(TClient).Name} was created for connection '{connectionName}'.");
        // Registered through a factory, so the container disposes the client when the app stops.
        builder.Services.AddSingleton<TClient>(_ => client);
        return builder;
    }
}
