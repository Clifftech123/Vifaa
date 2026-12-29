using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

public partial interface IFileShareClient {
    /// <summary>
    /// Checks if a file exists in an Azure file share.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the file exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<bool> FileExistsAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the properties and metadata of a file in an Azure file share.
    /// Returns a <see cref="FileShareItem"/> containing file size, content type, MD5 hash,
    /// creation time, last modified time, ETag, and custom metadata.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="FileShareItem"/> with file properties and metadata, or null if the file does not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task<FileShareItem> GetFilePropertiesAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Copies a file from one location to another within the same storage account.
    /// The copy operation is asynchronous on the server side. This method initiates the copy
    /// but may return before the copy completes. Parent directories in the destination are
    /// automatically created if they don't exist.
    /// </summary>
    /// <param name="sourceShare">The name of the source file share.</param>
    /// <param name="sourceFilePath">The path of the source file.</param>
    /// <param name="destinationShare">The name of the destination file share.</param>
    /// <param name="destinationFilePath">The path of the destination file.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task CopyFileAsync(string sourceShare, string sourceFilePath, string destinationShare, string destinationFilePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets custom metadata on a file in an Azure file share.
    /// Metadata is a collection of name-value pairs associated with the file.
    /// Metadata names must adhere to C# identifier naming rules.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file.</param>
    /// <param name="metadata">A dictionary of metadata key-value pairs.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/>, <paramref name="filePath"/>, or <paramref name="metadata"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task SetFileMetadataAsync(string shareName, string filePath, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);
}
