namespace Vifaa.EventHubs.Internal;

/// <summary>Runs SDK requests and reports failures as <see cref="AzureServiceException"/>.</summary>
internal static class EventHubsRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        try {
            return await request().ConfigureAwait(false);
        }
        // Blob Storage reports a request that timed out as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
        // The same after retries, where every attempt timed out.
        catch (AggregateException error) when (error.Flatten().InnerExceptions.All(inner => inner is OperationCanceledException)) {
            cancellationToken.ThrowIfCancellationRequested();
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
        catch (Exception error) when (error is not OperationCanceledException) {
            var failure = EventHubsErrors.From(error, failureMessage);
            if (failure == null) throw;
            throw failure;
        }
    }

    /// <summary>Runs a request that returns nothing.</summary>
    internal static Task ExecuteAsync(Func<Task> request, string failureMessage, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => {
            await request().ConfigureAwait(false);
            return true;
        }, failureMessage, cancellationToken);
}
