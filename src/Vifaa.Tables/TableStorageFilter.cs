namespace Vifaa.Tables;

/// <summary>Builds query filters that are safe to use with values from users.</summary>
public static class TableStorageFilter {
    /// <summary>
    /// Turns an interpolated string into a filter, quoting every value so that it cannot change the query.
    /// </summary>
    /// <param name="filter">The filter, written as an interpolated string such as <c>$"Name eq {name}"</c>.</param>
    /// <returns>The filter to pass to <see cref="ITableStorageClient.QueryEntitiesAsync{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="filter"/> is null.</exception>
    public static string Create(FormattableString filter) =>
        filter == null ? throw new ArgumentNullException(nameof(filter)) : Azure.Data.Tables.TableClient.CreateQueryFilter(filter);
}
