namespace Vifaa.CosmosDB.Internal;

/// <summary>Runs SDK requests and reports failures as <see cref="AzureServiceException"/>.</summary>
internal static class CosmosRequestExecutor {
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (Exception error) when (SignInFailures.Matches(error)) {
            throw new AzureServiceException(failureMessage, SignInFailures.ErrorCode, null, error);
        }
        catch (CosmosException error) {
            throw new AzureServiceException(failureMessage, error.StatusCode.ToString(), (int)error.StatusCode, error);
        }
        catch (HttpRequestException error) {
            // The account could not be reached, so there is no response.
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
    }
}
