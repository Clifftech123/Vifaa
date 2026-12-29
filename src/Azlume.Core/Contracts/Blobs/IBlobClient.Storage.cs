using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

/// <summary>
/// Interface for Azure Blob Storage operations.
/// Provides comprehensive methods for managing containers, blobs, metadata, and access control.
/// </summary>

public partial interface IBlobClient : IDisposable {
    /// <summary>
    /// Lists all containers in the storage account
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of container names</returns>
    Task<IEnumerable<string>> ListContainersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a container if it doesn't exist
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if created, false if already exists</returns>
    Task<bool> CreateContainerIfNotExistsAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a container exists
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if container exists</returns>
    Task<bool> ContainerExistsAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets container properties and metadata
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Container properties including metadata</returns>
    Task<IDictionary<string, string>> GetContainerPropertiesAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all blobs in a container with optional prefix filter
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="prefix">Optional prefix to filter blobs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of blob items</returns>
    Task<IEnumerable<BlobItem>> ListBlobsAsync(string containerName, string prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets blob properties including metadata
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Blob properties</returns>
    Task<BlobItem> GetBlobPropertiesAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a blob exists
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if blob exists</returns>
    Task<bool> BlobExistsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads multiple blobs from local files in batch
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="files">Dictionary of blob names and file paths</param>
    /// <param name="overwrite">Whether to overwrite if blobs exist</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A comma-separated list of successfully uploaded blob names</returns>
    Task<string> UploadBlobsAsync(
        string containerName,
        IDictionary<string, string> files,
        bool overwrite = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads a blob as a byte array
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Byte array containing blob data</returns>
    Task<byte[]> DownloadBlobAsBytesAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes multiple blobs in batch
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobNames">Collection of blob names to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of blobs successfully deleted</returns>
    Task<string> DeleteBlobsAsync(string containerName, IEnumerable<string> blobNames, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a SAS token for a blob with specified permissions
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="expiresIn">Duration until token expires</param>
    /// <param name="permissions">Blob permissions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>SAS token</returns>
    Task<string> GenerateBlobSasTokenAsync(
        string containerName,
        string blobName,
        TimeSpan expiresIn,
        BlobSasPermissions permissions = BlobSasPermissions.Read,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a SAS URL for a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="expiresIn">Duration until URL expires</param>
    /// <param name="permissions">Blob permissions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Complete SAS URL</returns>
    Task<string> GenerateBlobSasUrlAsync(
        string containerName,
        string blobName,
        TimeSpan expiresIn,
        BlobSasPermissions permissions = BlobSasPermissions.Read,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a SAS token for a container
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="expiresIn">Duration until token expires</param>
    /// <param name="permissions">Container permissions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Container SAS token</returns>
    Task<string> GenerateContainerSasTokenAsync(
        string containerName,
        TimeSpan expiresIn,
        BlobSasPermissions permissions = BlobSasPermissions.Read,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all snapshots of a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of snapshot identifiers</returns>
    Task<IEnumerable<string>> ListBlobSnapshotsAsync(
        string containerName,
        string blobName,
        CancellationToken cancellationToken = default);
}
