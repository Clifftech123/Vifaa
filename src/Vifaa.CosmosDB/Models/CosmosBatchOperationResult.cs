namespace Vifaa.CosmosDB.Models;

/// <summary>The outcome of one operation of a transactional batch.</summary>
public class CosmosBatchOperationResult {
    /// <summary>Creates a result, for a test of code that uses one.</summary>
    /// <param name="statusCode">The HTTP status of the operation.</param>
    /// <param name="eTag">The ETag of the item after the operation.</param>
    public CosmosBatchOperationResult(int statusCode, string? eTag) {
        StatusCode = statusCode;
        ETag = eTag;
    }

    /// <summary>The HTTP status of the operation, such as 201 for a created item.</summary>
    public int StatusCode { get; }

    /// <summary>The ETag of the item after the operation, when there is one.</summary>
    public string? ETag { get; }
}
