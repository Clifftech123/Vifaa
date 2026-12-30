namespace Vifaa.ServiceBus.Internal;

/// <summary>Runs SDK requests and reports failures as <see cref="AzureServiceException"/>.</summary>
internal static class ServiceBusRequestExecutor {
    internal static async Task ExecuteAsync(Func<Task> request, string failureMessage) {
        try {
            await request().ConfigureAwait(false);
        }
        catch (Exception error) when (SignInFailures.Matches(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (ServiceBusException error) {
            throw new AzureServiceException(failureMessage, error.Reason.ToString(), null, error);
        }
        catch (UnauthorizedAccessException error) {
            throw new AzureServiceException(failureMessage, "Unauthorized", null, error);
        }
    }

    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (Exception error) when (SignInFailures.Matches(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (ServiceBusException error) {
            throw new AzureServiceException(failureMessage, error.Reason.ToString(), null, error);
        }
        catch (UnauthorizedAccessException error) {
            throw new AzureServiceException(failureMessage, "Unauthorized", null, error);
        }
    }
}
