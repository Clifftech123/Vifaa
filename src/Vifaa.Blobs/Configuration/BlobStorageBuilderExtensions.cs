using Vifaa.Blobs;

namespace Vifaa;

/// <summary>Register Azure Blobs with the application service collection.</summary>
public static class BlobStorageBuilderExtensions {
    /// <summary>Connect with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for example with managed identity.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">No SDK client is registered and the shared settings are invalid.</exception>
    public static VifaaBuilder AddBlobStorage(this VifaaBuilder builder, Func<IServiceProvider, BlobServiceClient>? factory = null) =>
        builder.AddStorageClient<BlobServiceClient, IBlobStorageClient>(factory,
            Vifaa.Blobs.BlobStorageClient.FromClient, options => new Vifaa.Blobs.BlobStorageClient(options.Storage, options.Retry),
            (options, credential) => Vifaa.Blobs.BlobStorageClient.FromCredential(options.Storage, options.Retry, credential));
}
