using Vifaa.DataLake;

namespace Vifaa;

/// <summary>Adds Data Lake Storage to a Vifaa registration.</summary>
public static class DataLakeStorageBuilderExtensions {
    /// <summary>Registers <see cref="IDataLakeStorageClient"/> as a singleton. It connects with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for example with managed identity.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">No SDK client is registered and the shared settings are invalid.</exception>
    public static VifaaBuilder AddDataLakeStorage(this VifaaBuilder builder, Func<IServiceProvider, DataLakeServiceClient>? factory = null) =>
        builder.AddStorageClient<DataLakeServiceClient, IDataLakeStorageClient>(factory,
            DataLakeStorageClient.FromClient, options => new DataLakeStorageClient(options.Storage, options.Retry),
            (options, credential) => DataLakeStorageClient.FromCredential(options.Storage, options.Retry, credential));
}
