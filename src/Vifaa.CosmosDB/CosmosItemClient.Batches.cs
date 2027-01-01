namespace Vifaa.CosmosDB;

public partial class CosmosItemClient {
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CosmosBatchOperationResult>> ExecuteBatchAsync(string containerName, CosmosPartitionKey partitionKey, Action<TransactionalBatch> addOperations, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        if (addOperations == null) throw new ArgumentNullException(nameof(addOperations));
        var batch = container.CreateTransactionalBatch(partitionKey.ToPartitionKey());
        addOperations(batch);
        var failure = $"Failed to run a batch in container '{containerName}'.";

        using var response = await CosmosRequestExecutor.ExecuteAsync(() => batch.ExecuteAsync(cancellationToken), failure).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) {
            // The operation that failed has its own status; the others report 424, failed dependency.
            var failed = Enumerable.Range(0, response.Count).FirstOrDefault(i => (int)response[i].StatusCode != 424);
            var status = response.Count > 0 ? response[failed].StatusCode : response.StatusCode;
            throw new AzureServiceException($"{failure} Operation {failed} failed with {(int)status} {status}. Nothing was changed.",
                status.ToString(), (int)status, null);
        }
        return Enumerable.Range(0, response.Count)
            .Select(i => new CosmosBatchOperationResult((int)response[i].StatusCode, response[i].ETag))
            .ToList();
    }
}
