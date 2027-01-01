#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Vifaa;

namespace Vifaa.KeyVault.Internal;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureServiceException"/>.</summary>
internal static class KeyVaultRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (Exception error) when (SignInFailures.Matches(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (RequestFailedException error) {
            throw Failure(error, failureMessage);
        }
        catch (AggregateException error) when (NeverSucceeded(error)) {
            throw error.InnerExceptions.LastOrDefault(inner => inner is RequestFailedException) is RequestFailedException last
                ? Failure(last, failureMessage)
                : new AzureServiceException(failureMessage, null, 0, error);
        }
        // Without retries, a request that timed out arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
    }


    // Runs a request that returns nothing, such as cancelling a certificate operation.
    internal static Task ExecuteAsync(Func<Task> request, string failureMessage, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => {
            await request().ConfigureAwait(false);
            return true;
        }, failureMessage, cancellationToken);

    /// <summary>Streams the pages of a listing. Null results of <paramref name="map"/> are left out.</summary>
    internal static async IAsyncEnumerable<TResult> StreamAsync<TSource, TResult>(
        IAsyncEnumerable<TSource> source, Func<TSource, TResult?> map, string failureMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken) where TResult : class {
        await using var items = source.GetAsyncEnumerator(cancellationToken);
        while (true) {
            if (!await ExecuteAsync(async () => await items.MoveNextAsync().ConfigureAwait(false), failureMessage, cancellationToken).ConfigureAwait(false))
                yield break;
            var result = map(items.Current);
            if (result != null) yield return result;
        }
    }

    private static AzureServiceException Failure(RequestFailedException error, string failureMessage) =>
        new(failureMessage, error.ErrorCode, error.Status, error);

    // When every retry fails to reach Azure, or times out, the SDK throws one exception that wraps each attempt.
    private static bool NeverSucceeded(AggregateException error) =>
        error.InnerExceptions.All(inner => inner is RequestFailedException || inner is OperationCanceledException);
}
