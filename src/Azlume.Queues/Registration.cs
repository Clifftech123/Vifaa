using System;
using Azure.Storage.Queues;
using Azlume.Queues;

namespace Azlume;

/// <summary>Register Azure Queues with the application service collection.</summary>
public static class QueuesRegistration {
    /// <summary>Reuse a registered SDK client or supply a singleton factory.</summary>
    public static AzlumeBuilder AddQueues(this AzlumeBuilder builder, Func<IServiceProvider, QueueServiceClient> factory = null) =>
        builder.AddClient<QueueServiceClient, IQueueClient>(factory, Azlume.Queues.QueueClient.FromClient);
}
