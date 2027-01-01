namespace Vifaa.ServiceBus.Models;

/// <summary>A failure that was met while messages were being processed.</summary>
public class ServiceBusProcessingError {
    internal ServiceBusProcessingError(Exception exception, string operation, string entityPath) {
        Exception = exception;
        Operation = operation;
        EntityPath = entityPath;
    }

    /// <summary>
    /// The <see cref="Create"/> operation makes an error for a test of code that handles errors.
    /// </summary>
    /// <param name="exception">What went wrong.</param>
    /// <param name="operation">What was being done.</param>
    /// <param name="entityPath">The queue or subscription.</param>
    /// <returns>A <see cref="ServiceBusProcessingError"/> with these values.</returns>
    /// <exception cref="ArgumentNullException">An argument is <c>null</c>.</exception>
    public static ServiceBusProcessingError Create(Exception exception, string operation, string entityPath) =>
        new(exception ?? throw new ArgumentNullException(nameof(exception)),
            operation ?? throw new ArgumentNullException(nameof(operation)),
            entityPath ?? throw new ArgumentNullException(nameof(entityPath)));

    /// <summary>
    /// What went wrong: an <see cref="AzureServiceException"/> for a failure of Azure, or the exception your
    /// message handler threw.
    /// </summary>
    public Exception Exception { get; }

    /// <summary>A short description of what was being done, for a log, such as <c>Receive</c> or <c>ProcessMessageCallback</c>.</summary>
    public string Operation { get; }

    /// <summary>The queue or subscription, such as <c>orders</c> or <c>events/Subscriptions/billing</c>.</summary>
    public string EntityPath { get; }
}
