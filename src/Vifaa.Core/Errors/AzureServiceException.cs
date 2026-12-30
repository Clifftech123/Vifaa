namespace Vifaa;

/// <summary>
/// Thrown when a request to an Azure service fails. The original error is kept as the inner exception.
/// </summary>
/// <remarks>Catch this to handle every Vifaa package in one place.</remarks>
public class AzureServiceException : Exception {
    /// <summary>
    /// The HTTP status of the response, such as 404. It is 0 when the service could not be reached and
    /// <c>null</c> when there was no HTTP response, as with Service Bus.
    /// </summary>
    public int? StatusCode { get; }

    /// <summary>The error code of the service, such as <c>SecretNotFound</c>, when it sent one.</summary>
    public string? ErrorCode { get; }

    /// <summary>Creates the exception with a message.</summary>
    /// <param name="message">What failed.</param>
    public AzureServiceException(string message) : base(message) {
    }

    /// <summary>Creates the exception with a message and the error that caused it.</summary>
    /// <param name="message">What failed.</param>
    /// <param name="innerException">The error that caused the failure.</param>
    public AzureServiceException(string message, Exception? innerException)
        : base(message, innerException) {
    }

    /// <summary>Creates the exception with the details the service returned and the error that caused it.</summary>
    /// <param name="message">What failed.</param>
    /// <param name="errorCode">The error code of the service.</param>
    /// <param name="statusCode">The HTTP status of the response.</param>
    /// <param name="innerException">The error that caused the failure.</param>
    public AzureServiceException(string message, string? errorCode, int? statusCode, Exception? innerException)
        : base(message, innerException) {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}
