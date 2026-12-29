using System;
using Azure.Storage.Queues;
using Vifaa.Queues;

namespace Vifaa;

/// <summary>Register Azure Queues with the application service collection.</summary>
public static class QueuesRegistration {
    /// <summary>Connect with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    public static VifaaBuilder AddQueues(this VifaaBuilder builder, Func<IServiceProvider, QueueServiceClient> factory = null) =>
        builder.AddStorageClient<QueueServiceClient, IQueueClient>(factory,
            Vifaa.Queues.QueueClient.FromClient, options => new Vifaa.Queues.QueueClient(options.Storage, options.Retry));
}
