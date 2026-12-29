using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Gets a single blob with its properties and metadata
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Blob item with properties and metadata</returns>
    Task<BlobItem> GetBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the public URL of a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <returns>Public URL of the blob</returns>
    Task<string> GetBlobUrlAsync(string containerName, string blobName);

    /// <summary>
    /// Gets the URI of a blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <returns>URI of the blob</returns>
    Task<Uri> GetBlobUriAsync(string containerName, string blobName);
}
