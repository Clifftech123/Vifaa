using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

/// <summary>
/// Interface for Azure File Share Storage operations.
/// Provides comprehensive methods for managing file shares, directories, and files.
/// This is a simplified wrapper around the Azure.Storage.Files.Shares SDK.
/// </summary>

public partial interface IFileShareClient : IDisposable {
    /// <summary>
    /// Deletes a file from an Azure file share if it exists.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the file was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> DeleteFileAsync(string shareName, string filePath, CancellationToken cancellationToken = default);
}
