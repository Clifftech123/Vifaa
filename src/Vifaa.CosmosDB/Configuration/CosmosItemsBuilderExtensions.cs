using Microsoft.Extensions.DependencyInjection;
using Microsoft.Azure.Cosmos;
using Vifaa.CosmosDB;

namespace Vifaa;

/// <summary>Adds Cosmos DB to a Vifaa registration.</summary>
public static class CosmosItemsBuilderExtensions {
    /// <summary>
    /// Registers <see cref="ICosmosItemClient"/> as a singleton. Only the first call counts; a later one is ignored. It connects with the settings from
    /// <paramref name="configure"/>, or with an Azure SDK client that is registered or made by
    /// <paramref name="factory"/>. An SDK client wins over the settings.
    /// </summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="configure">Optional. Sets how to reach the service.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for a setup the settings do not cover.</param>
    /// <param name="databaseName">The database an Azure SDK client uses. It wins over the one set through <paramref name="configure"/>.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are invalid, or there is nothing to connect with.</exception>
    public static VifaaBuilder AddCosmosItems(this VifaaBuilder builder, Action<CosmosItemOptions>? configure = null,
        Func<IServiceProvider, CosmosClient>? factory = null, string? databaseName = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        CosmosItemOptions? options = null;
        if (configure != null) {
            options = new CosmosItemOptions();
            configure(options);
        }

        // Without connection settings, an Azure SDK client is used and only the database name is needed.
        var connects = factory == null && options != null &&
            (!string.IsNullOrWhiteSpace(options.ConnectionString) || options.AccountEndpoint != null);
        if (connects) options!.Validate();
        databaseName ??= options?.DatabaseName;
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new ArgumentException("Set the database name in AddCosmosItems(options => ...), or pass databaseName.");
        return builder.AddServiceClient<CosmosClient, ICosmosItemClient>(factory, sdkClient => CosmosItemClient.FromClient(sdkClient, databaseName!),
            connects ? (retry, credential) => new CosmosItemClient(options!, retry, credential) : null,
            "Set the account and database in AddCosmosItems(options => ...), or register a CosmosClient and pass databaseName.");
    }
}
