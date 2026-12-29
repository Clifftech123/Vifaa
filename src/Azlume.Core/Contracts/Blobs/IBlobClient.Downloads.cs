using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Downloads a blob to a stream
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Stream containing blob data</returns>
    Task<Stream> DownloadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads a blob to a local file path
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="filePath">Path where the file will be saved</param>
    /// <param name="overwrite">Whether to overwrite if file exists</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task DownloadBlobToFileAsync(
        string containerName,
        string blobName,
        string filePath,
        bool overwrite = true,
        CancellationToken cancellationToken = default);
}
