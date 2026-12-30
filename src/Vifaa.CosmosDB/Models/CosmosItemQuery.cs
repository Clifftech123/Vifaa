namespace Vifaa.CosmosDB.Models;

/// <summary>A query in the Cosmos DB SQL language, with its parameters.</summary>
public class CosmosItemQuery {
    /// <summary>Creates a query.</summary>
    /// <param name="text">The query, such as <c>SELECT * FROM c WHERE c.status = @status</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    public CosmosItemQuery(string text) {
        Guard.NotBlank(text, nameof(text));
        Text = text;
    }

    /// <summary>The text of the query.</summary>
    public string Text { get; }

    /// <summary>The values of the parameters, by name. A name starts with <c>@</c>.</summary>
    public IDictionary<string, object?> Parameters { get; } = new Dictionary<string, object?>();
}
