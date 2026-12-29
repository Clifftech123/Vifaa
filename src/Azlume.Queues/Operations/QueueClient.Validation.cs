using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Azlume.Core;
using Azlume.Core.Domain.Models;

namespace Azlume.Queues;

public partial class QueueClient {
    /// <summary>
    /// Validates that a queue name is not null or empty.
    /// </summary>
    private static void ValidateQueueName(string queueName) {
        if (string.IsNullOrWhiteSpace(queueName))
            throw new ArgumentNullException(nameof(queueName), "Queue name cannot be null or empty.");
    }
}
