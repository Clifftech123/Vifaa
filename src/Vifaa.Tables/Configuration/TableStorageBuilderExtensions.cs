using Vifaa.Tables;

namespace Vifaa;

/// <summary>Adds Table Storage to a Vifaa registration.</summary>
public static class TableStorageBuilderExtensions {
    /// <summary>Registers <see cref="ITableStorageClient"/> as a singleton. It connects with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for example with managed identity.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">No SDK client is registered and the shared settings are invalid.</exception>
    public static VifaaBuilder AddTableStorage(this VifaaBuilder builder, Func<IServiceProvider, TableServiceClient>? factory = null) =>
        builder.AddStorageClient<TableServiceClient, ITableStorageClient>(factory,
            TableStorageClient.FromClient, options => new TableStorageClient(options.Storage, options.Retry),
            (options, credential) => TableStorageClient.FromCredential(options.Storage, options.Retry, credential));
}
