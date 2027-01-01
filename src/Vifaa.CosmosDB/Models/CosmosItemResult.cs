namespace Vifaa.CosmosDB.Models;

/// <summary>An item as Azure stored it, with its ETag and the request units the write cost.</summary>
/// <typeparam name="T">The type of the item.</typeparam>
public class CosmosItemResult<T> {
    /// <summary>Creates a result, for a test of code that uses one.</summary>
    /// <param name="item">The item.</param>
    /// <param name="eTag">The ETag of the stored item.</param>
    /// <param name="requestCharge">The request units used.</param>
    public CosmosItemResult(T item, string? eTag, double requestCharge) {
        Item = item;
        ETag = eTag;
        RequestCharge = requestCharge;
    }

    /// <summary>The item as stored, with the properties Azure adds, such as <c>_ts</c>.</summary>
    public T Item { get; }

    /// <summary>The ETag of the stored item. Pass it as <c>ifMatchETag</c> to change the item only if nobody else has.</summary>
    public string? ETag { get; }

    /// <summary>The request units the operation used.</summary>
    public double RequestCharge { get; }
}
