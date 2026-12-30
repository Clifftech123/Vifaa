using System.Text.Json;

namespace Vifaa.CommunicationServices.Internal;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureServiceException"/>.</summary>
/// <remarks>
/// The SDK's error for a response quotes the response, which can name recipients. It is therefore not kept as
/// the inner exception; the status and the error code are.
/// </remarks>
internal static class CommunicationRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
            throw;
        }
        catch (Exception error) when (SignInFailures.Matches(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (RequestFailedException error) {
            throw Failure(error, failureMessage);
        }
        // When every retry of a read fails, the SDK throws one exception that wraps each attempt.
        catch (AggregateException error) {
            throw error.InnerExceptions.LastOrDefault(inner => inner is RequestFailedException) is RequestFailedException last
                ? Failure(last, failureMessage)
                : new AzureServiceException(failureMessage, null, 0, error);
        }
        // A response that is not JSON. The parser's message quotes it, so it is left out.
        catch (JsonException) {
            throw new AzureServiceException(failureMessage, null, null, null);
        }
        // A request that timed out arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
        catch (Exception error) when (error is not ArgumentException and not ObjectDisposedException) {
            throw new AzureServiceException(failureMessage, null, null, error);
        }
    }

    // Status 0 means no response arrived, so the error describes the connection and is safe to keep.
    private static AzureServiceException Failure(RequestFailedException error, string failureMessage) =>
        new(failureMessage, error.ErrorCode, error.Status, error.Status == 0 ? error : null);
}
