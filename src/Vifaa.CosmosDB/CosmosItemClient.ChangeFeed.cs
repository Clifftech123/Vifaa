namespace Vifaa.CosmosDB;

public partial class CosmosItemClient {
    /// <inheritdoc/>
    public async Task<CosmosChangePage<T>> GetChangesPageAsync<T>(string containerName, string? continuationToken = null, CosmosChangeFeedStart? start = null, int? pageSize = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "A page holds at least one item.");
        var startFrom = continuationToken != null
            ? ChangeFeedStartFrom.ContinuationToken(continuationToken)
            : (start ?? CosmosChangeFeedStart.Beginning).ToStartFrom();
        using var iterator = container.GetChangeFeedIterator<T>(startFrom, ChangeFeedMode.LatestVersion,
            new ChangeFeedRequestOptions { PageSizeHint = pageSize });
        var failure = $"Failed to read the changes of container '{containerName}'.";
        var page = await CosmosRequestExecutor.ExecuteAsync(() => iterator.ReadNextAsync(cancellationToken), failure).ConfigureAwait(false);
        // Nothing changed: the feed answers 304 Not Modified, with the token to ask again with.
        return page.StatusCode == HttpStatusCode.NotModified
            ? new CosmosChangePage<T>([], page.ContinuationToken)
            : new CosmosChangePage<T>(page.Resource.ToList(), page.ContinuationToken);
    }

    /// <inheritdoc/>
    public async Task ProcessChangesAsync<T>(string containerName, string leaseContainerName, string processorName, string instanceName,
        Func<IReadOnlyCollection<T>, CancellationToken, Task> changesHandler, Func<Exception, Task>? errorHandler = null,
        CosmosChangeFeedStart? start = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var leases = GetContainer(leaseContainerName);
        Guard.NotBlank(processorName, nameof(processorName));
        Guard.NotBlank(instanceName, nameof(instanceName));
        if (changesHandler == null) throw new ArgumentNullException(nameof(changesHandler));

        var builder = container
            .GetChangeFeedProcessorBuilder<T>(processorName, (ChangeFeedProcessorContext _, IReadOnlyCollection<T> changes, CancellationToken token) => changesHandler(changes, token))
            .WithInstanceName(instanceName)
            .WithLeaseContainer(leases);
        if (errorHandler != null) builder = builder.WithErrorNotification((_, error) => errorHandler(error));
        if (start != null) builder = start.ApplyTo(builder);
        var processor = builder.Build();

        var failure = $"Failed to process the changes of container '{containerName}'.";
        await CosmosRequestExecutor.ExecuteAsync(async () => {
            await processor.StartAsync().ConfigureAwait(false);
            return true;
        }, failure).ConfigureAwait(false);
        try {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
        }
        finally {
            await processor.StopAsync().ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task<long> GetRemainingChangesAsync(string containerName, string leaseContainerName, string processorName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var leases = GetContainer(leaseContainerName);
        Guard.NotBlank(processorName, nameof(processorName));
        var estimator = container.GetChangeFeedEstimator(processorName, leases);
        using var iterator = estimator.GetCurrentStateIterator();
        long remaining = 0;
        while (iterator.HasMoreResults) {
            var page = await CosmosRequestExecutor.ExecuteAsync(() => iterator.ReadNextAsync(cancellationToken),
                $"Failed to estimate the changes left in container '{containerName}'.").ConfigureAwait(false);
            remaining += page.Sum(lease => lease.EstimatedLag);
        }
        return remaining;
    }
}
