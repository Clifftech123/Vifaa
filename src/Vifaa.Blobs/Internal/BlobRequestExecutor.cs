using System.Runtime.CompilerServices;

namespace Vifaa.Blobs.Internal;

/// <summary>Sends requests to Azure and reports failures as <see cref="AzureStorageException"/>.</summary>
internal static class BlobRequestExecutor {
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

    /// <summary>Like <see cref="ExecuteAsync{T}"/>, but returns null when the blob does not exist.</summary>
    internal static async Task<T?> ExecuteOrNullAsync<T>(Func<Task<T>> request, string failure) where T : class {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (RequestFailedException error) when (error.ErrorCode == BlobErrorCode.BlobNotFound) {
            return null;
        }
        catch (RequestFailedException error) {
            throw StorageErrors.From(error, failure);
        }
        catch (AggregateException error) when (LastRequestFailure(error) is { } last) {
            throw StorageErrors.From(last, failure);
        }
    }

    /// <summary>Streams a listing page by page. Items that map to null are left out.</summary>
    internal static async IAsyncEnumerable<TResult> StreamAsync<TSource, TResult>(
        IAsyncEnumerable<TSource> source, Func<TSource, TResult?> map, string failure,
        [EnumeratorCancellation] CancellationToken cancellationToken) where TResult : class {
        await using var items = source.GetAsyncEnumerator(cancellationToken);
        while (true) {
            try {
                if (!await items.MoveNextAsync().ConfigureAwait(false)) yield break;
            }
            catch (RequestFailedException error) {
                throw StorageErrors.From(error, failure);
            }
            catch (AggregateException error) when (LastRequestFailure(error) is { } last) {
                throw StorageErrors.From(last, failure);
            }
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
