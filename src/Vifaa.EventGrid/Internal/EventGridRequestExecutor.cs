namespace Vifaa.EventGrid.Internal;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureServiceException"/>.</summary>
internal static class EventGridRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        T result = default!;
        // Typed as Func<Task>, so the call goes to the overload below and not back to this one.
        Func<Task> run = async () => result = await request().ConfigureAwait(false);
        await ExecuteAsync(run, failureMessage, cancellationToken).ConfigureAwait(false);
        return result;
    }

    internal static async Task ExecuteAsync(Func<Task> request, string failureMessage, CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        try {
            await request().ConfigureAwait(false);
        }
        catch (Exception error) when (SignInFailures.Matches(error) || IsFailure(error)) {
            // A request that was cancelled can fail on the way out in other ways.
            cancellationToken.ThrowIfCancellationRequested();
            throw Failure(error, failureMessage);
        }
        // Without retries, a request that timed out arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
    }

    private static bool IsFailure(Exception error) =>
        error is RequestFailedException || error is IOException ||
        // When every retry fails, the SDK throws one exception that wraps each attempt.
        error is AggregateException all && all.InnerExceptions.All(inner => inner is OperationCanceledException || IsFailure(inner));

    private static AzureServiceException Failure(Exception error, string failureMessage) {
        if (SignInFailures.Matches(error))
            return new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);

        var last = error is AggregateException all
            ? all.InnerExceptions.LastOrDefault(inner => inner is RequestFailedException)
            : error;
        if (last is not RequestFailedException request)
            return new AzureServiceException(failureMessage, null, 0, error);

        if (request.Status == 413)
            failureMessage += " The request is too large: Event Grid accepts up to 1 MB. Send fewer or smaller events.";
        return new AzureServiceException(failureMessage, request.ErrorCode, request.Status, request);
    }
}
