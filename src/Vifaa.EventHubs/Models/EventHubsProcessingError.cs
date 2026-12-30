namespace Vifaa.EventHubs.Models;

/// <summary>A failure that was met while events were being processed.</summary>
public class EventHubsProcessingError {
    internal EventHubsProcessingError(Exception exception, string operation, string? partitionId) {
        Exception = exception;
        Operation = operation;
        PartitionId = partitionId;
    }

    /// <summary>
    /// The <see cref="Create"/> operation makes an error for a test of code that handles errors.
    /// </summary>
    /// <param name="exception">What went wrong.</param>
    /// <param name="operation">What was being done.</param>
    /// <param name="partitionId">Optional. The partition it happened on.</param>
    /// <returns>An <see cref="EventHubsProcessingError"/> with these values.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="exception"/> or <paramref name="operation"/> is <c>null</c>.
    /// </exception>
    public static EventHubsProcessingError Create(Exception exception, string operation, string? partitionId = null) =>
        new(exception ?? throw new ArgumentNullException(nameof(exception)),
            operation ?? throw new ArgumentNullException(nameof(operation)), partitionId);

    /// <summary>
    /// What went wrong. It is an <see cref="AzureServiceException"/> for a failure of Azure, and your own exception
    /// when a second event handler failed while processing was stopping.
    /// </summary>
    public Exception Exception { get; }

    /// <summary>A short description of what was being done, for a log. The text can change between versions.</summary>
    public string Operation { get; }

    /// <summary>The partition it happened on, or <c>null</c> when it was not about one partition.</summary>
    public string? PartitionId { get; }
}
