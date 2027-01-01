namespace Vifaa.CosmosDB.Models;

/// <summary>One page of the change feed.</summary>
/// <typeparam name="T">The type of the items.</typeparam>
public class CosmosChangePage<T> {
    /// <summary>Creates a page, for a test of code that uses one.</summary>
    /// <param name="items">The changed items.</param>
    /// <param name="continuationToken">Where the next read continues.</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or <paramref name="continuationToken"/> is null.</exception>
    public CosmosChangePage(IReadOnlyList<T> items, string continuationToken) {
        Items = items ?? throw new ArgumentNullException(nameof(items));
        ContinuationToken = continuationToken ?? throw new ArgumentNullException(nameof(continuationToken));
    }

    /// <summary>
    /// The items created or changed, each in its latest state. Empty when nothing changed: read again later with
    /// the same <see cref="ContinuationToken"/>. Deletes are not included.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Where the next read continues. Store it to continue after a restart.</summary>
    public string ContinuationToken { get; }
}
