using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Azure.NotificationHubs.Messaging;

namespace Vifaa.NotificationHubs.Internal;

/// <summary>Runs SDK requests and reports every failure as <see cref="AzureServiceException"/>.</summary>
internal static class NotificationHubsRequestExecutor {
    /// <summary>Runs a request. Cancelling <paramref name="cancellationToken"/> still surfaces as cancellation.</summary>
    internal static async Task<T> ExecuteAsync<T>(Func<Task<T>> request, string failureMessage, CancellationToken cancellationToken) {
        try {
            return await request().ConfigureAwait(false);
        }
        catch (MessagingException error) {
            throw Failure(error, failureMessage);
        }
        // A request that timed out arrives as a cancellation that the caller did not ask for.
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
        catch (Exception error) when (error is HttpRequestException or IOException or XmlException or SerializationException) {
            throw new AzureServiceException(failureMessage, null, 0, error);
        }
    }

    private static AzureServiceException Failure(MessagingException error, string failureMessage) {
        var status = (int?)error.Detail?.HttpStatusCode ?? 0;
        // "UnauthorizedException" becomes the code "Unauthorized".
        var code = error.GetType().Name.Replace("Exception", string.Empty);
        // The service's description can quote the notification or its tags, so the SDK's exception is not kept.
        return new AzureServiceException(failureMessage, code, status, null);
    }
}
