using System.Net.Http;
using Microsoft.Azure.SignalR.Common;

namespace Vifaa.SignalR.Internal;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureServiceException"/>.</summary>
internal static class SignalRRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        try {
            return await request().ConfigureAwait(false);
        }
        // The SDK reports some cancellations as errors of its own.
        catch (Exception error) when (cancellationToken.IsCancellationRequested && IsRequestFailure(error)) {
            throw new OperationCanceledException(failureMessage, error, cancellationToken);
        }
        catch (Exception error) when (error is not AggregateException && SignInFailures.Matches(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (AzureSignalRException error) {
            var status = StatusCode(error);
            throw new AzureServiceException(failureMessage, status == 401 ? "Unauthorized" : null, status, error);
        }
        // With managed identity, the SDK wraps a failed sign-in or an unreachable service.
        catch (AggregateException error) when (error.Flatten().InnerExceptions.All(IsRequestFailure)) {
            if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(failureMessage, error, cancellationToken);
            var refused = error.Flatten().InnerExceptions.Any(
                inner => inner is AzureSignalRUnauthorizedException || inner is AuthenticationFailedException ||
                    inner.GetType().Name.Contains("NotAuthorized"));
            var code = SignInFailures.Matches(error.Flatten()) ? SignInFailures.ErrorCode : refused ? "Unauthorized" : null;
            throw new AzureServiceException(failureMessage, code, null, error);
        }
        // The network failed, or the request timed out, which arrives as a cancellation the caller did not ask for.
        catch (Exception error) when (IsRequestFailure(error)) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
    }

    internal static Task ExecuteAsync(Func<Task> request, string failureMessage, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => {
            await request().ConfigureAwait(false);
            return true;
        }, failureMessage, cancellationToken);

    private static bool IsRequestFailure(Exception error) =>
        error is AzureSignalRException || error is AuthenticationFailedException || error is HttpRequestException ||
        error is IOException || error is TimeoutException || error is OperationCanceledException;

    // The SDK keeps the status to itself, so it is read from the type of the error and, on .NET 8 and later, its cause.
    private static int? StatusCode(AzureSignalRException error) {
        if (error is AzureSignalRInvalidArgumentException) return 400;
        if (error is AzureSignalRUnauthorizedException) return 401;
        if (error is AzureSignalRInaccessibleEndpointException) return 404;
#if NET
        if ((error.InnerException as HttpRequestException)?.StatusCode is { } status) return (int)status;
#endif
        // A server error that was retried loses its status, and then it is not known.
        if (error.InnerException is HttpRequestException { InnerException: null }) return null;
        // The plain type is what the SDK throws when a request got no answer.
        return error.GetType() == typeof(AzureSignalRException) && error.InnerException is HttpRequestException ? 0 : null;
    }
}
