#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureStorageException"/>.</summary>
internal static class StorageRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (Exception error) when (SignInFailures.Matches(error)) {
            throw new AzureStorageException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (RequestFailedException error) {
            throw StorageErrors.From(error, failureMessage);
        }
        catch (AggregateException error) when (NeverSucceeded(error)) {
            throw error.InnerExceptions.LastOrDefault(inner => inner is RequestFailedException) is RequestFailedException last
                ? StorageErrors.From(last, failureMessage)
                : new AzureStorageException(failureMessage, null, 0, error);
        }
        // Without retries, a request that timed out arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureStorageException(failureMessage, null, 0, error);
        }
    }

    /// <summary>Runs a request, returning null when Azure answers with <paramref name="notFoundCode"/>.</summary>
    internal static async Task<T?> ExecuteOrNullAsync<T>(
        Func<Task<T>> request, string notFoundCode, string failureMessage, CancellationToken cancellationToken) where T : class {
        try {
            return await ExecuteAsync(request, failureMessage, cancellationToken).ConfigureAwait(false);
        }
        catch (AzureStorageException error) when (error.ErrorCode == notFoundCode) {
            return null;
        }
    }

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

    // When every retry fails to reach Azure, or times out, the SDK throws one exception that wraps each attempt.
    private static bool NeverSucceeded(AggregateException error) =>
        error.InnerExceptions.All(inner => inner is RequestFailedException || inner is OperationCanceledException);
}
