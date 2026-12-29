using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Uploads a blob from a stream with optional content type
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="content">Stream containing blob data</param>
    /// <param name="contentType">Content type (MIME type) of the blob</param>
    /// <param name="overwrite">Whether to overwrite if blob exists</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UploadBlobAsync(
        string containerName,
        string blobName,
        Stream content,
        string contentType = null,
        bool overwrite = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a blob from a byte array with optional content type
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="content">Byte array containing blob data</param>
    /// <param name="contentType">Content type (MIME type) of the blob</param>
    /// <param name="overwrite">Whether to overwrite if blob exists</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UploadBlobAsync(
        string containerName,
        string blobName,
        byte[] content,
        string contentType = null,
        bool overwrite = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a blob from a local file path
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="filePath">Path to the local file</param>
    /// <param name="contentType">Content type (MIME type) of the blob</param>
    /// <param name="overwrite">Whether to overwrite if blob exists</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UploadBlobFromFileAsync(
        string containerName,
        string blobName,
        string filePath,
        string contentType = null,
        bool overwrite = true,
        CancellationToken cancellationToken = default);
}
