using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Sets metadata on a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="metadata">Metadata key-value pairs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SetBlobMetadataAsync(
        string containerName,
        string blobName,
        IDictionary<string, string> metadata,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets metadata from a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Blob metadata</returns>
    Task<IDictionary<string, string>> GetBlobMetadataAsync(
        string containerName,
        string blobName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the content type of a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="contentType">New content type (MIME type)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SetBlobContentTypeAsync(
        string containerName,
        string blobName,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the access tier of a blob (Hot, Cool, Archive)
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="accessTier">Access tier to set</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SetBlobAccessTierAsync(
        string containerName,
        string blobName,
        string accessTier,
        CancellationToken cancellationToken = default);
}
