namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="CreateContainerIfNotExistsAsync"/> operation creates a new private container, if it does
    /// not already exist. Container names are 3 to 63 lowercase letters, numbers and hyphens.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> CreateContainerIfNotExistsAsync(string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => container.CreateIfNotExistsAsync(cancellationToken: cancellationToken),
            $"Failed to create container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response != null;
    }

    /// <summary>
    /// The <see cref="DeleteContainerAsync"/> operation deletes a container and every blob in it, if the
    /// container exists. Azure can take a while to finish. Until then, a container with the same name cannot be
    /// created.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteContainerAsync(string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => container.DeleteIfExistsAsync(cancellationToken: cancellationToken),
            $"Failed to delete container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="ContainerExistsAsync"/> operation checks whether a container exists in the storage
    /// account.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> ContainerExistsAsync(string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => container.ExistsAsync(cancellationToken),
            $"Failed to check whether container '{containerName}' exists.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="GetContainersAsync"/> operation returns an async sequence of the names of the containers
    /// in the storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the container names, fetched from Azure page by page as you read
    /// them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    public IAsyncEnumerable<string> GetContainersAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetBlobContainersAsync(cancellationToken: cancellationToken),
            container => container.Name,
            "Failed to list containers.",
            cancellationToken);

    /// <summary>
    /// The <see cref="GetContainerDetailsAsync"/> operation returns the system properties and user-defined
    /// metadata of a container.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobContainerDetails"/> for the container.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<BlobContainerDetails> GetContainerDetailsAsync(string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => container.GetPropertiesAsync(cancellationToken: cancellationToken),
            $"Failed to get details of container '{containerName}'.", cancellationToken).ConfigureAwait(false);
        return BlobContainerDetailsMapper.ToBlobContainerDetails(response.Value, containerName);
    }

    /// <summary>
    /// The <see cref="SetContainerMetadataAsync"/> operation sets user-defined metadata on a container,
    /// replacing all the metadata it already has.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata.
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
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task SetContainerMetadataAsync(string containerName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        if (metadata == null) throw new ArgumentNullException(nameof(metadata));
        await StorageRequestExecutor.ExecuteAsync(
            () => container.SetMetadataAsync(metadata, cancellationToken: cancellationToken),
            $"Failed to set metadata on container '{containerName}'.", cancellationToken).ConfigureAwait(false);
    }
}
