using System.Net.Sockets;

namespace Vifaa.ManagedRedis.Internal;

/// <summary>Runs Redis commands and reports every failure as <see cref="AzureServiceException"/>.</summary>
internal static class ManagedRedisRequestExecutor {
    /// <summary>Runs a command. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    /// <remarks>Redis has no HTTP status, so the status code of the exception stays <c>null</c>.</remarks>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        try {
            return await request().ConfigureAwait(false);
        }
        catch (ManagedRedisSignInException error) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error.InnerException);
        }
        catch (Exception error) when (SignInFailures.Matches(error) || IsRefusedSignIn(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (Exception error) when (IsServiceFailure(error)) {
            throw new AzureServiceException(failureMessage, GetErrorCode(error), null, error);
        }
        // A command that is dropped with its connection arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureServiceException(failureMessage, null, null, error);
        }
    }

    private static bool IsServiceFailure(Exception error) =>
        error is RedisException || error is RedisCommandException || error is TimeoutException ||
        error is IOException || error is SocketException;

    /// <summary>Whether Redis refused the access key or token.</summary>
    private static bool IsRefusedSignIn(Exception error) {
        if (error is AggregateException all) return all.InnerExceptions.Any(IsRefusedSignIn);
        if (error is RedisServerException { Kind: RedisErrorKind.WrongPass or RedisErrorKind.NoAuth }) return true;
        if (error.InnerException != null && IsRefusedSignIn(error.InnerException)) return true;

        // StackExchange.Redis also gives this failure type to TLS errors. Those have the error of the TLS stream
        // as their cause; a refused sign-in has a Redis error or a plain Exception.
        return error is RedisConnectionException { FailureType: ConnectionFailureType.AuthenticationFailure } &&
            (error.GetBaseException() is RedisException || error.GetBaseException().GetType() == typeof(Exception));
    }

    private static string? GetErrorCode(Exception error) => error switch {
        RedisServerException { Kind: RedisErrorKind.None or RedisErrorKind.Unknown or RedisErrorKind.UnknownError } => null,
        RedisServerException server => server.Kind.ToString(),
        // Only TLS errors are left here. The original name is too close to that of a failed sign-in.
        RedisConnectionException { FailureType: ConnectionFailureType.AuthenticationFailure } => "TlsFailure",
        RedisConnectionException connection => connection.FailureType.ToString(),
        TimeoutException => "Timeout",
        _ => null
    };
}
