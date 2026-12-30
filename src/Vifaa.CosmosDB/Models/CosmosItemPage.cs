namespace Vifaa.CosmosDB.Models;

/// <summary>One page of query results.</summary>
/// <typeparam name="T">The type of the items.</typeparam>
public class CosmosItemPage<T> {
    /// <summary>Creates a page, for example in a test of code that reads pages.</summary>
    /// <param name="items">The items of the page.</param>
    /// <param name="continuationToken">The token for the next page, or null.</param>
    /// <param name="requestCharge">The request units the page cost.</param>
    public CosmosItemPage(IReadOnlyList<T> items, string? continuationToken, double requestCharge) {
        Items = items ?? throw new ArgumentNullException(nameof(items));
        ContinuationToken = continuationToken;
        RequestCharge = requestCharge;
    }

    /// <summary>The items. A page can be empty while more remain.</summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Pass it to read the next page. It is null when there are no more.</summary>
    public string? ContinuationToken { get; }

    /// <summary>The request units the page cost.</summary>
    public double RequestCharge { get; }
}
