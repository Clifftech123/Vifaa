using System.Runtime.CompilerServices;
using System.Text.Json;
using Azure;

namespace Vifaa.WebPubSub.Internal;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureServiceException"/>.</summary>
internal static class WebPubSubRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        try {
            return await request().ConfigureAwait(false);
        }
        catch (Exception error) when (IsFailure(error)) {
            // A request that was cancelled can fail on the way out in other ways.
            cancellationToken.ThrowIfCancellationRequested();
            throw Failure(error, failureMessage);
        }
        // Without retries, a request that timed out arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
    }

    /// <summary>Streams the pages of a listing.</summary>
    internal static async IAsyncEnumerable<TResult> StreamAsync<TSource, TResult>(
        Func<IAsyncEnumerable<TSource>> source, Func<TSource, TResult> map, string failureMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken) {
        await using var items = source().GetAsyncEnumerator(cancellationToken);
        while (await ExecuteAsync(async () => await items.MoveNextAsync().ConfigureAwait(false), failureMessage, cancellationToken).ConfigureAwait(false))
            yield return map(items.Current);
    }

    // A response that is not the expected JSON, as from a wrong address, shows up when it is read.
    private static bool IsFailure(Exception error) =>
        error is RequestFailedException || error is AuthenticationFailedException || error is IOException ||
        error is JsonException || error is KeyNotFoundException || error is InvalidOperationException ||
        // When every retry fails, the SDK throws one exception that wraps each attempt.
        error is AggregateException all && all.InnerExceptions.All(inner => inner is OperationCanceledException || IsFailure(inner));

    private static AzureServiceException Failure(Exception error, string failureMessage) {
        var last = error is AggregateException all
            ? all.InnerExceptions.LastOrDefault(inner => inner is RequestFailedException || inner is AuthenticationFailedException)
            : error;
        return last switch {
            RequestFailedException request => new AzureServiceException(failureMessage, request.ErrorCode, request.Status, request),
            AuthenticationFailedException signIn => new AzureServiceException(failureMessage, "AuthenticationFailed", null, signIn),
            _ => new AzureServiceException(failureMessage, null, 0, error)
        };
    }
}
