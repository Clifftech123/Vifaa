using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Azlume.Core;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

public partial class FileShareClient {
    /// <summary>
    /// Uploads a file to an Azure file share from a stream.
    /// <para>
    /// Automatically creates parent directories if they don't exist.
    /// The file size is determined from the stream length.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/create-file">Create File (REST API)</see>
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/put-range">Put Range (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path where the file will be stored (e.g., "folder/file.txt").</param>
    /// <param name="content">The stream containing the file content.</param>
    /// <param name="overwrite">Whether to overwrite the file if it already exists (currently not implemented).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/>, <paramref name="filePath"/>, or <paramref name="content"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task UploadFileAsync(string shareName, string filePath, Stream content, bool overwrite = true, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(filePath, nameof(filePath));

        if (content == null)
            throw new ArgumentNullException(nameof(content));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var fileClient = GetFileClient(shareClient, filePath);

            // Create parent directories if needed
            await CreateParentDirectoriesAsync(shareClient, filePath, cancellationToken);

            // Check if file exists when overwrite is false
            if (!overwrite) {
                bool exists = await fileClient.ExistsAsync(cancellationToken);
                if (exists) {
                    throw new AzureStorageException($"File '{filePath}' already exists in share '{shareName}' and overwrite is set to false.", "FileAlreadyExists", 409, null);
                }
            }

            await fileClient.CreateAsync(content.Length, cancellationToken: cancellationToken);
            await fileClient.UploadAsync(content, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to upload file '{filePath}' to share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Uploads a file to an Azure file share from a byte array.
    /// <para>
    /// This is a convenience method that wraps the byte array in a MemoryStream.
    /// Automatically creates parent directories if they don't exist.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/create-file">Create File (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path where the file will be stored (e.g., "folder/file.txt").</param>
    /// <param name="content">The byte array containing the file content.</param>
    /// <param name="overwrite">Whether to overwrite the file if it already exists (currently not implemented).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/>, <paramref name="filePath"/>, or <paramref name="content"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task UploadFileAsync(string shareName, string filePath, byte[] content, bool overwrite = true, CancellationToken cancellationToken = default) {
        if (content == null)
            throw new ArgumentNullException(nameof(content));

        using var stream = new MemoryStream(content);
        await UploadFileAsync(shareName, filePath, stream, overwrite, cancellationToken);
    }
}
