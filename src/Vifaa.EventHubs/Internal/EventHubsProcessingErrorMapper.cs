namespace Vifaa.EventHubs.Internal;

/// <summary>Turns a failure of the SDK's event processor into an <see cref="EventHubsProcessingError"/>.</summary>
internal static class EventHubsProcessingErrorMapper {
    internal static EventHubsProcessingError ToEventHubsProcessingError(Exception error, string operation, string? partitionId) {
        const string message = "Processing events met a failure.";
        return new EventHubsProcessingError(
            EventHubsErrors.From(error, message) ?? new AzureServiceException(message, error), operation, partitionId);
    }
}
