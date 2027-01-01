namespace Vifaa.Tables;

/// <summary>
/// Works with Azure Table Storage: tables and their access policies, entities, queries, transactions, service
/// settings and shared access signatures.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa(...).AddTableStorage()</c> and inject this interface.</para>
/// <para>Entities are classes that implement <see cref="ITableStorageEntity"/>, or derive from <see cref="TableStorageEntity"/>. <c>decimal</c>, <c>TimeSpan</c> and enum properties are stored without losing values.</para>
/// <para>See <see href="https://learn.microsoft.com/azure/storage/tables/table-storage-overview">Introduction to Azure Table Storage</see>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/tables.md">the Vifaa Tables guide</see>.</para>
/// </remarks>
public interface ITableStorageClient {
    /// <summary>
    /// The <see cref="GetTablesAsync"/> operation returns an async sequence of the names of the tables in the
    /// storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the table names.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    IAsyncEnumerable<string> GetTablesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateTableIfNotExistsAsync"/> operation creates a table, if it does not already exist.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the table was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateTableIfNotExistsAsync(string tableName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteTableAsync"/> operation deletes a table and every entity in it, if the table
    /// exists.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the table was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteTableAsync(string tableName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="TableExistsAsync"/> operation checks whether a table exists in the storage account.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the table exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddEntityAsync"/> operation adds a new entity. It fails if an entity with the same keys
    /// exists.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="entity">
    /// The entity. Its <c>ETag</c> is updated to the stored version.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task AddEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity;

    /// <summary>
    /// The <see cref="UpsertEntityAsync"/> operation adds an entity, or replaces the one with the same keys,
    /// whatever its version.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="entity">
    /// The entity. Its <c>ETag</c> is updated to the stored version.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UpsertEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity;

    /// <summary>
    /// The <see cref="UpdateEntityAsync"/> operation merges the properties of an entity into the stored one, if
    /// it has not changed since you read it.
    /// A property that is null is left as it was. To remove a value, use UpsertEntityAsync, which replaces the
    /// whole entity.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="entity">
    /// The entity. Its <c>ETag</c> is updated to the stored version.
    /// </param>
    /// <param name="ifMatch">
    /// The version to replace. The entity's own <c>ETag</c> is used when this is not set. Pass <c>"*"</c> to
    /// overwrite any version.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is not valid, or neither <paramref name="ifMatch"/> nor the entity has an ETag.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UpdateEntityAsync<T>(string tableName, T entity, string? ifMatch = null, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity;

    /// <summary>
    /// The <see cref="GetEntityAsync"/> operation reads one entity by its keys. It throws if there is none.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key of the entity.
    /// </param>
    /// <param name="rowKey">
    /// The row key of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// The entity, as a <typeparamref name="T"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<T> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new();

    /// <summary>
    /// The <see cref="GetEntityIfExistsAsync"/> operation reads one entity by its keys, if it exists.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key of the entity.
    /// </param>
    /// <param name="rowKey">
    /// The row key of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// The entity, or <c>null</c> if there is none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<T?> GetEntityIfExistsAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new();

    /// <summary>
    /// The <see cref="DeleteEntityAsync"/> operation deletes an entity, if it exists.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key of the entity.
    /// </param>
    /// <param name="rowKey">
    /// The row key of the entity.
    /// </param>
    /// <param name="ifMatch">
    /// Optional. Delete only if the entity is still this version. Any version is deleted when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the entity was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteEntityAsync(string tableName, string partitionKey, string rowKey, string? ifMatch = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueryEntitiesAsync"/> operation returns an async sequence of the entities that match a
    /// filter. Build filters from user input with <see cref="TableStorageFilter.Create"/>, which
    /// quotes the values.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter. Every entity is returned when this is not set.
    /// </param>
    /// <param name="maxPerPage">
    /// Optional. The most entities Azure returns in one page.
    /// </param>
    /// <param name="select">
    /// Optional. The names of the properties to return, to read less. The keys, timestamp and ETag always come back.
    /// <c>null</c>, the default, returns every property.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the entities, fetched from Azure page by page as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<T> QueryEntitiesAsync<T>(string tableName, string? filter = null, int? maxPerPage = null, IEnumerable<string>? select = null, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new();

    /// <summary>
    /// The <see cref="GetPartitionEntitiesAsync"/> operation returns an async sequence of the entities in one
    /// partition.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition to read.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the entities in the partition.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<T> GetPartitionEntitiesAsync<T>(string tableName, string partitionKey, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new();

    /// <summary>
    /// The <see cref="SubmitTransactionAsync"/> operation applies several changes to one partition together:
    /// all of them succeed, or none does. Azure allows up to 100 in one transaction.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="actions">
    /// The changes. Every entity must have the same partition key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is not valid, there are no actions, an action is <c>null</c>, or an update has no ETag.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SubmitTransactionAsync(string tableName, IEnumerable<TableStorageTransactionAction> actions, CancellationToken cancellationToken = default);

    // Table settings

    /// <summary>
    /// The <see cref="GetTableAccessPolicyAsync"/> operation returns the stored access policies of a table, which
    /// shared access signatures can refer to.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="TableSignedIdentifier"/>, one for each policy.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The table name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<TableSignedIdentifier>> GetTableAccessPolicyAsync(string tableName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetTableAccessPolicyAsync"/> operation replaces the stored access policies of a table.
    /// Changing or removing a policy changes or revokes every signature made from it.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table.
    /// </param>
    /// <param name="policies">
    /// Up to 5 policies, each with an id and its permissions and times. An empty list removes them all.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// A new policy can take up to 30 seconds to apply. An <see cref="AzureStorageException"/> will be thrown if a
    /// failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The table name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetTableAccessPolicyAsync(string tableName, IEnumerable<TableSignedIdentifier> policies, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetServicePropertiesAsync"/> operation returns the Table service settings of the account:
    /// logging, metrics and CORS rules.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TableServiceProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    Task<TableServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetServicePropertiesAsync"/> operation replaces the Table service settings of the account.
    /// Read them with <see cref="GetServicePropertiesAsync"/>, change them, then pass them here.
    /// </summary>
    /// <param name="properties">
    /// The settings.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The table name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetServicePropertiesAsync(TableServiceProperties properties, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetServiceStatisticsAsync"/> operation returns the state of geo-replication to the secondary
    /// region, and when the secondary was last in sync.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TableServiceStatistics"/> with the replication state.
    /// </returns>
    /// <remarks>
    /// Only an account with read access to the secondary region (RA-GRS or RA-GZRS) has statistics, and the client
    /// must use the secondary address. An <see cref="AzureStorageException"/> will be thrown if a failure occurs.
    /// It carries the HTTP status and the Azure error code.
    /// </remarks>
    Task<TableServiceStatistics> GetServiceStatisticsAsync(CancellationToken cancellationToken = default);

    // Shared access signatures

    /// <summary>
    /// The <see cref="GenerateTableSasUri"/> operation creates a link that gives access to a table, or to one
    /// partition of it, without an account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is <see cref="TableAccessPermissions.Read"/>.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. Limits the link to the entities with this partition key, such as one customer's. <c>null</c>, the
    /// default, gives the whole table.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the table with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The table name or partition key is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateTableSasUri(string tableName, TimeSpan expiresIn, TableAccessPermissions permissions = TableAccessPermissions.Read, string? partitionKey = null);

    /// <summary>
    /// The <see cref="GenerateAccountSasUri"/> operation creates a link that gives access to the Table service of
    /// the whole account. No request is sent.
    /// </summary>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// What the link allows, such as <see cref="TableAccountSasPermissions.Read"/> |
    /// <see cref="TableAccountSasPermissions.List"/>.
    /// </param>
    /// <param name="resourceTypes">
    /// What the link reaches: the service, tables (<see cref="TableAccountSasResourceTypes.Container"/>), or
    /// entities (<see cref="TableAccountSasResourceTypes.Object"/>).
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the Table service with the signature.
    /// </returns>
    /// <remarks>
    /// It is the widest link there is. Prefer a table link when one is enough. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateAccountSasUri(TimeSpan expiresIn, TableAccountSasPermissions permissions, TableAccountSasResourceTypes resourceTypes);
}
