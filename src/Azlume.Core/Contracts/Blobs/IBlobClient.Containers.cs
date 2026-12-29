using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Deletes a container
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deleted successfully</returns>
    Task<bool> DeleteContainerAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets metadata on a container
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="metadata">Metadata key-value pairs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SetContainerMetadataAsync(string containerName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets metadata from a container
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Container metadata</returns>
    Task<IDictionary<string, string>> GetContainerMetadataAsync(string containerName, CancellationToken cancellationToken = default);
}
