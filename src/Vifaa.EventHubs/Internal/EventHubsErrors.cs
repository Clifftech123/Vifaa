using System.Net.Sockets;

namespace Vifaa.EventHubs.Internal;

/// <summary>
/// Converts failures of Event Hubs, and of the Blob Storage container that holds the checkpoints, into
/// <see cref="AzureServiceException"/>.
/// </summary>
internal static class EventHubsErrors {
    /// <summary>Converts a failure of either service. Returns null for any other error, such as a bad argument.</summary>
    internal static AzureServiceException? From(Exception error, string message) {
        if (SignInFailures.Matches(error)) return new AzureServiceException(message, SignInFailures.ErrorCode, null, error);

        switch (error) {
            case EventHubsException eventHubs:
                return new AzureServiceException(message, eventHubs.Reason.ToString(), null, error);
            case RequestFailedException storage:
                // The checkpoint store hides a missing container behind a second exception that has no code.
                var source = storage.ErrorCode == null && storage.InnerException is RequestFailedException inner ? inner : storage;
                return new AzureServiceException(message, source.ErrorCode, source.Status, error);
            case UnauthorizedAccessException:
                return new AzureServiceException(message, "Unauthorized", null, error);
            case SocketException or IOException or TimeoutException:
                return new AzureServiceException(message, null, 0, error);
            case AggregateException all:
                // Starting checks Event Hubs and the container together, and retries of a request are also grouped.
                var known = all.Flatten().InnerExceptions.Select(inner => From(inner, message)).FirstOrDefault(found => found != null);
                return known == null ? null : new AzureServiceException(message, known.ErrorCode, known.StatusCode, error);
            default:
                return null;
        }
    }
}
