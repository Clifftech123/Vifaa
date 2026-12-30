using Azure.Core;
using Azure.Messaging.EventHubs.Primitives;
using Azure.Storage.Blobs;

namespace Vifaa.EventHubs.Tests.Unit;

/// <summary>
/// The SDK's own processor without its connection: starting and stopping are replaced, but events go through the
/// SDK's real code, which calls the handlers and writes checkpoints to the container.
/// </summary>
internal sealed class StandInProcessorClient(BlobContainerClient container)
    : EventProcessorClient(container, "$Default", "contoso.servicebus.windows.net", "orders", Mock.Of<TokenCredential>()) {
    private readonly CancellationTokenSource _stopping = new();
    private readonly List<Task> _deliveries = [];
    private bool _closed;

    public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Func<CancellationToken, Task> OnStart { get; set; } = _ => Task.CompletedTask;

    public Exception? StopFailure { get; set; }

    public int Stops { get; private set; }

    public override async Task StartProcessingAsync(CancellationToken cancellationToken = default) {
        IsRunning = true;
        await OnStart(cancellationToken);
        Started.TrySetResult();
    }

    // Like the SDK, stopping cancels the handlers and then waits for them.
    public override async Task StopProcessingAsync(CancellationToken cancellationToken = default) {
        Stops++;
        await _stopping.CancelAsync();
        Task[] running;
        lock (_deliveries) {
            _closed = true;
            running = [.. _deliveries];
        }
        await Task.WhenAll(running);
        IsRunning = false;
        if (StopFailure != null) throw StopFailure;
    }

    public void StopByItself() => IsRunning = false;

    /// <summary>Hands over a group of events of one partition, as the SDK does after reading them.</summary>
    public async Task DeliverAsync(string partitionId, params EventData[] events) {
        // Recorded before it begins, so that stopping never misses it.
        var delivery = new TaskCompletionSource();
        lock (_deliveries) {
            if (_closed) return;
            _deliveries.Add(delivery.Task);
        }

        try {
            await OnProcessingEventBatchAsync(events, new Partition(partitionId), _stopping.Token);
        }
        finally {
            delivery.SetResult();
        }
    }

    public Task RaiseErrorAsync(Exception error, string? partitionId = null) =>
        OnProcessingErrorAsync(error, partitionId == null ? null : new Partition(partitionId), "Receive", CancellationToken.None);

    private sealed class Partition : EventProcessorPartition {
        public Partition(string partitionId) => PartitionId = partitionId;
    }
}
