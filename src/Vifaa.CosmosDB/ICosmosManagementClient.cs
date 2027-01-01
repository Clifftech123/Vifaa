namespace Vifaa.CosmosDB;

/// <summary>
/// Creates, reads, changes and deletes the databases and containers of an Azure Cosmos DB account, sets their
/// throughput, and manages users and permissions for resource tokens.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddCosmosManagement(...)</c> and inject this interface.</para>
/// <para>
/// Creating, changing and deleting databases and containers needs the account key: Microsoft Entra ID roles of
/// Cosmos DB cover items only, so with an identity these operations go through Azure Resource Manager instead.
/// </para>
/// <para>Settings use the Azure SDK types, such as <see cref="ContainerProperties"/> and <see cref="ThroughputProperties"/>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/cosmosdb.md">the Vifaa Cosmos DB guide</see>.</para>
/// </remarks>
public interface ICosmosManagementClient {

    // Databases

    /// <summary>
    /// The <see cref="CreateDatabaseIfNotExistsAsync"/> operation creates a database, if it does not already exist.
    /// An existing database keeps its settings.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="throughput">
    /// Optional. The throughput, such as <c>ThroughputProperties.CreateAutoscaleThroughput(4000)</c>. <c>null
    ///</c>, the default, gives none of its own. Throughput on a database is shared by its containers.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the database was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateDatabaseIfNotExistsAsync(string databaseName, ThroughputProperties? throughput = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteDatabaseAsync"/> operation deletes a database with all its containers and items, if it
    /// exists.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the database was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteDatabaseAsync(string databaseName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DatabaseExistsAsync"/> operation checks whether a database exists.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the database exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DatabaseExistsAsync(string databaseName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDatabasesAsync"/> operation returns an async sequence of the databases of the account. Use
    /// <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="DatabaseProperties"/>, fetched from Azure page by page as
    /// you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    IAsyncEnumerable<DatabaseProperties> GetDatabasesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDatabaseThroughputAsync"/> operation returns the throughput that a database shares between
    /// its containers.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ThroughputProperties"/> with the manual or autoscale throughput, or <c>null</c> when the
    /// database has none of its own.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<ThroughputProperties?> GetDatabaseThroughputAsync(string databaseName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetDatabaseThroughputAsync"/> operation changes the throughput that a database shares between
    /// its containers.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="throughput">
    /// The new throughput. Switching between manual and autoscale is done in the Azure portal or with Azure
    /// Resource Manager.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// A large increase can take a while: Azure then answers at once and finishes in the background. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetDatabaseThroughputAsync(string databaseName, ThroughputProperties throughput, CancellationToken cancellationToken = default);

    // Containers

    /// <summary>
    /// The <see cref="CreateContainerIfNotExistsAsync"/> operation creates a container, if it does not already
    /// exist. An existing container keeps its settings.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="properties">
    /// The name and partition key path of the container, such as <c>new ContainerProperties("orders",
    /// "/customerId")</c>, and optionally its indexing policy, time-to-live and unique keys.
    /// </param>
    /// <param name="throughput">
    /// Optional. The throughput, such as <c>ThroughputProperties.CreateAutoscaleThroughput(4000)</c>. <c>null
    ///</c>, the default, gives none of its own. The container then uses the throughput of its database.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// The partition key cannot change after the container is created. An <see cref="AzureServiceException"/> will
    /// be thrown if a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateContainerIfNotExistsAsync(string databaseName, ContainerProperties properties, ThroughputProperties? throughput = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetContainerAsync"/> operation returns the settings of a container.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ContainerProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// Azure answers 404 <c>NotFound</c> when there is no such container. An <see cref="AzureServiceException"/>
    /// will be thrown if a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<ContainerProperties> GetContainerAsync(string databaseName, string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReplaceContainerAsync"/> operation changes the settings of a container, such as its indexing
    /// policy or time-to-live. Read them with <see cref="GetContainerAsync"/>, change them, then pass them here.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="properties">
    /// The settings, with the name of the container. The partition key path must stay the same.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ContainerProperties"/> with the saved settings.
    /// </returns>
    /// <remarks>
    /// A new indexing policy is applied in the background. An <see cref="AzureServiceException"/> will be thrown if
    /// a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<ContainerProperties> ReplaceContainerAsync(string databaseName, ContainerProperties properties, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteContainerAsync"/> operation deletes a container and all its items, if it exists.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteContainerAsync(string databaseName, string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ContainerExistsAsync"/> operation checks whether a container exists.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> ContainerExistsAsync(string databaseName, string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetContainersAsync"/> operation returns an async sequence of the containers of a database.
    /// Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="ContainerProperties"/>, fetched from Azure page by page
    /// as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<ContainerProperties> GetContainersAsync(string databaseName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetContainerThroughputAsync"/> operation returns the throughput of a container.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ThroughputProperties"/> with the manual or autoscale throughput, or <c>null</c> when the
    /// container uses its database's.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<ThroughputProperties?> GetContainerThroughputAsync(string databaseName, string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetContainerThroughputAsync"/> operation changes the throughput of a container.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="throughput">
    /// The new throughput.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// A large increase can take a while: Azure then answers at once and finishes in the background. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetContainerThroughputAsync(string databaseName, string containerName, ThroughputProperties throughput, CancellationToken cancellationToken = default);

    // Users and permissions

    /// <summary>
    /// The <see cref="UpsertUserAsync"/> operation creates a user of a database, or keeps the one that exists.
    /// Users hold the permissions that resource tokens are made from.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="UserProperties"/> for the user.
    /// </returns>
    /// <remarks>
    /// Resource tokens let a client app reach only some items without the account key. For your own services,
    /// Microsoft Entra ID roles are the better choice. An <see cref="AzureServiceException"/> will be thrown if a
    /// failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<UserProperties> UpsertUserAsync(string databaseName, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteUserAsync"/> operation deletes a user and its permissions, if it exists. Tokens made
    /// from them stop working.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the user was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteUserAsync(string databaseName, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetUsersAsync"/> operation returns an async sequence of the users of a database. Use <c>await
    /// foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="UserProperties"/>, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<UserProperties> GetUsersAsync(string databaseName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpsertPermissionAsync"/> operation gives a user access to a container, or to the items of one
    /// partition key, and returns a resource token for it.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="permission">
    /// The permission, such as <c>new PermissionProperties("read-orders", PermissionMode.Read, container, new
    /// PartitionKey("tenant-7"))</c>.
    /// </param>
    /// <param name="tokenLifetime">
    /// Optional. How long the token works: 10 minutes to 24 hours. The default is 1 hour.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="PermissionProperties"/> whose <see cref="PermissionProperties.Token"/> a client connects with.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="tokenLifetime"/> is outside 10 minutes to 24 hours.
    /// </exception>
    Task<PermissionProperties> UpsertPermissionAsync(string databaseName, string userId, PermissionProperties permission, TimeSpan? tokenLifetime = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetPermissionsAsync"/> operation returns an async sequence of the permissions of a user. Use
    /// <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="PermissionProperties"/>, fetched from Azure page by page
    /// as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<PermissionProperties> GetPermissionsAsync(string databaseName, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeletePermissionAsync"/> operation deletes a permission of a user, if it exists. Tokens made
    /// from it stop working.
    /// </summary>
    /// <param name="databaseName">
    /// The name of the database.
    /// </param>
    /// <param name="userId">
    /// The id of the user.
    /// </param>
    /// <param name="permissionId">
    /// The id of the permission.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the permission was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeletePermissionAsync(string databaseName, string userId, string permissionId, CancellationToken cancellationToken = default);

    // Account

    /// <summary>
    /// The <see cref="GetAccountPropertiesAsync"/> operation returns the regions and default consistency level of
    /// the account.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="AccountProperties"/> for the account.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    Task<AccountProperties> GetAccountPropertiesAsync(CancellationToken cancellationToken = default);
}
