using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

public partial interface IFileShareClient {
    /// <summary>
    /// Creates a directory in a file share if it does not already exist.
    /// Supports nested directory paths (e.g., "folder1/folder2/folder3").
    /// Parent directories are automatically created as needed.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The path of the directory to create (use forward slashes for nested paths).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the directory was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="directoryPath"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> CreateDirectoryIfNotExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a directory from a file share if it exists.
    /// Warning: The directory must be empty before deletion. Delete all files and subdirectories first.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The path of the directory to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the directory was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="directoryPath"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails (e.g., directory not empty).</exception>
    Task<bool> DeleteDirectoryAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a directory exists in a file share.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The path of the directory to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the directory exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="directoryPath"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> DirectoryExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all files and subdirectories within a directory in a file share.
    /// If no directory path is specified, lists items in the root directory.
    /// Use the IsDirectory property on returned items to distinguish between files and directories.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The directory path to list (optional, defaults to root directory).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of <see cref="FileShareItem"/> objects representing files and directories.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<FileShareItem>> ListFilesAndDirectoriesAsync(string shareName, string directoryPath = null, CancellationToken cancellationToken = default);
}
