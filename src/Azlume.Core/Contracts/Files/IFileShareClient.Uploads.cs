using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

public partial interface IFileShareClient {
    /// <summary>
    /// Uploads a file to an Azure file share from a stream.
    /// Automatically creates parent directories if they don't exist.
    /// The file size is determined from the stream length.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path where the file will be stored (e.g., "folder/file.txt").</param>
    /// <param name="content">The stream containing the file content.</param>
    /// <param name="overwrite">Whether to overwrite the file if it already exists (currently not implemented).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/>, <paramref name="filePath"/>, or <paramref name="content"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task UploadFileAsync(string shareName, string filePath, Stream content, bool overwrite = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a file to an Azure file share from a byte array.
    /// This is a convenience method that wraps the byte array in a MemoryStream.
    /// Automatically creates parent directories if they don't exist.
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path where the file will be stored (e.g., "folder/file.txt").</param>
    /// <param name="content">The byte array containing the file content.</param>
    /// <param name="overwrite">Whether to overwrite the file if it already exists (currently not implemented).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/>, <paramref name="filePath"/>, or <paramref name="content"/> is null or empty.</exception>
    /// <exception cref="Azlume.Core.AzureStorageException">Thrown when the operation fails.</exception>
    Task UploadFileAsync(string shareName, string filePath, byte[] content, bool overwrite = true, CancellationToken cancellationToken = default);
}
