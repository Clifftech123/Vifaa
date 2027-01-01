using Microsoft.Azure.Cosmos;
using Vifaa.CosmosDB;

namespace Vifaa;

/// <summary>Registers <see cref="ICosmosManagementClient"/>.</summary>
public static class CosmosManagementBuilderExtensions {
    /// <summary>
    /// Registers <see cref="ICosmosManagementClient"/> as a singleton, with the account from
    /// <paramref name="configure"/>, or with a <see cref="CosmosClient"/> that the application registered or passes
    /// in <paramref name="factory"/>.
    /// </summary>
    /// <param name="builder">The Vifaa builder.</param>
    /// <param name="configure">Optional. Sets the account to manage.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use.</param>
    /// <returns>The same <paramref name="builder"/>, to add more clients.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">Neither settings nor an Azure SDK client were given, or the settings are invalid.</exception>
    public static VifaaBuilder AddCosmosManagement(this VifaaBuilder builder, Action<CosmosManagementOptions>? configure = null,
        Func<IServiceProvider, CosmosClient>? factory = null) {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        CosmosManagementOptions? options = null;
        if (configure != null) {
            options = new CosmosManagementOptions();
            configure(options);
            options.Validate();
        }
        return builder.AddServiceClient<CosmosClient, ICosmosManagementClient>(factory, CosmosManagementClient.FromClient,
            options == null ? null : (retry, credential) => new CosmosManagementClient(options, retry, credential),
            "Set the account in AddCosmosManagement(options => ...), or register a CosmosClient.");
    }
}
