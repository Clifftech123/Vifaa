using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

public partial interface IFileShareClient {
    /// <summary>
    /// Lists all file shares in the storage account.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of file share names.</returns>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<string>> ListSharesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a file share if it does not already exist.
    /// File share names must be lowercase, 3-63 characters, and contain only letters, numbers, and hyphens.
    /// </summary>
    /// <param name="shareName">The name of the file share to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the share was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> CreateShareIfNotExistsAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a file share if it exists.
    /// Warning: Deleting a share permanently removes all files and directories within it.
    /// </summary>
    /// <param name="shareName">The name of the file share to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the share was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> DeleteShareAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a file share exists in the storage account.
    /// </summary>
    /// <param name="shareName">The name of the file share to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the share exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> ShareExistsAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the quota (maximum size) for a file share.
    /// The quota determines the maximum size of the file share in gigabytes (GB).
    /// Valid range: 1 GB to 102,400 GB (100 TiB) for premium and standard shares.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="quotaInGB">The quota size in gigabytes (1-102400 GB).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when quota is not between 1 and 102400 GB.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task SetShareQuotaAsync(string shareName, int quotaInGB, CancellationToken cancellationToken = default);
}
