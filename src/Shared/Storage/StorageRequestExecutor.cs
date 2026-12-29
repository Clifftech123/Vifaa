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
    /// <summary>Runs a request.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failure) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (RequestFailedException error) {
            throw StorageErrors.From(error, failure);
        }
        catch (AggregateException error) when (LastRequestFailure(error) is { } last) {
            throw StorageErrors.From(last, failure);
        }
    }

    /// <summary>Runs a request, returning null when Azure answers with <paramref name="notFoundCode"/>.</summary>
    internal static async Task<T?> ExecuteOrNullAsync<T>(Func<Task<T>> request, string notFoundCode, string failure) where T : class {
        try {
            return await ExecuteAsync(request, failure).ConfigureAwait(false);
        }
        catch (AzureStorageException error) when (error.ErrorCode == notFoundCode) {
            return null;
        }
    }

    /// <summary>Streams the pages of a listing. Null results of <paramref name="map"/> are left out.</summary>
    internal static async IAsyncEnumerable<TResult> StreamAsync<TSource, TResult>(
        IAsyncEnumerable<TSource> source, Func<TSource, TResult?> map, string failure,
        [EnumeratorCancellation] CancellationToken cancellationToken) where TResult : class {
        await using var items = source.GetAsyncEnumerator(cancellationToken);
        while (true) {
            if (!await ExecuteAsync(async () => await items.MoveNextAsync().ConfigureAwait(false), failure).ConfigureAwait(false))
                yield break;
            var result = map(items.Current);
            if (result != null) yield return result;
        }
    }

    // When every retry fails to reach Azure, the SDK throws one exception that wraps each attempt.
    private static RequestFailedException? LastRequestFailure(AggregateException error) =>
        error.InnerExceptions.All(inner => inner is RequestFailedException)
            ? error.InnerExceptions.LastOrDefault() as RequestFailedException
            : null;
}
