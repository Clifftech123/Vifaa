using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Deletes a single blob
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="blobName">Name of the blob</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deleted successfully</returns>
    Task<bool> DeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);
}
