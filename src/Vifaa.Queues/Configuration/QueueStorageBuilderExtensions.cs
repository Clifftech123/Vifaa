using Vifaa.Queues;

namespace Vifaa;

/// <summary>Adds Queue Storage to a Vifaa registration.</summary>
public static class QueueStorageBuilderExtensions {
    /// <summary>Registers <see cref="IQueueStorageClient"/> as a singleton. It connects with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    /// <param name="builder">The builder returned by <c>AddVifaa</c>.</param>
    /// <param name="factory">Optional. Creates the Azure SDK client to use, for example with managed identity.</param>
    /// <returns>The same builder, so further services can be added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
    /// <exception cref="ArgumentException">No SDK client is registered and the shared settings are invalid.</exception>
    public static VifaaBuilder AddQueueStorage(this VifaaBuilder builder, Func<IServiceProvider, QueueServiceClient>? factory = null) =>
        builder.AddStorageClient<QueueServiceClient, IQueueStorageClient>(factory,
            QueueStorageClient.FromClient, options => new QueueStorageClient(options.Storage, options.Retry),
            (options, credential) => QueueStorageClient.FromCredential(options.Storage, options.Retry, credential));
}
