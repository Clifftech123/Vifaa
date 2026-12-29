using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Blobs;

public partial interface IBlobClient {
    /// <summary>
    /// Copies a blob within the same account or from a URL
    /// </summary>
    /// <param name="sourceContainer">Source container name</param>
    /// <param name="sourceBlobName">Source blob name</param>
    /// <param name="destinationContainer">Destination container name</param>
    /// <param name="destinationBlobName">Destination blob name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task CopyBlobAsync(
        string sourceContainer,
        string sourceBlobName,
        string destinationContainer,
        string destinationBlobName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves a blob (copy then delete source)
    /// </summary>
    /// <param name="sourceContainer">Source container name</param>
    /// <param name="sourceBlobName">Source blob name</param>
    /// <param name="destinationContainer">Destination container name</param>
    /// <param name="destinationBlobName">Destination blob name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task MoveBlobAsync(
        string sourceContainer,
        string sourceBlobName,
        string destinationContainer,
        string destinationBlobName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Renames a blob within the same container
    /// </summary>
    /// <param name="containerName">Name of the container</param>
    /// <param name="oldBlobName">Current blob name</param>
    /// <param name="newBlobName">New blob name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task RenameBlobAsync(string containerName, string oldBlobName, string newBlobName, CancellationToken cancellationToken = default);
}
