namespace Vifaa;

/// <summary>
/// Thrown when a request to Azure Storage fails. The original error is kept as the inner exception.
/// </summary>
public class AzureStorageException : Exception {
    /// <summary>
    /// The HTTP status of the response, such as 404. It is 0 when Azure could not be reached and
    /// <c>null</c> when no request was involved.
    /// </summary>
    public int? StatusCode { get; }

    /// <summary>The Azure error code, such as <c>BlobNotFound</c>, when Azure sent one.</summary>
    public string? ErrorCode { get; }

    /// <summary>Creates the exception with a message.</summary>
    /// <param name="message">What failed.</param>
    public AzureStorageException(string message) : base(message) {
    }

    /// <summary>Creates the exception with a message and the error that caused it.</summary>
    /// <param name="message">What failed.</param>
    /// <param name="innerException">The error that caused the failure.</param>
    public AzureStorageException(string message, Exception? innerException)
        : base(message, innerException) {
    }

    /// <summary>Creates the exception with the details Azure returned.</summary>
    /// <param name="message">What failed.</param>
    /// <param name="errorCode">The Azure error code.</param>
    /// <param name="statusCode">The HTTP status of the response.</param>
    public AzureStorageException(string message, string? errorCode, int? statusCode = null)
        : base(message) {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    /// <summary>Creates the exception with the details Azure returned and the error that caused it.</summary>
    /// <param name="message">What failed.</param>
    /// <param name="errorCode">The Azure error code.</param>
    /// <param name="statusCode">The HTTP status of the response.</param>
    /// <param name="innerException">The error that caused the failure.</param>
    public AzureStorageException(string message, string? errorCode, int? statusCode, Exception? innerException)
        : base(message, innerException) {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}
