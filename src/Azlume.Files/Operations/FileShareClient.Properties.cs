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
    /// Checks if a file exists in an Azure file share.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.storage.files.shares.sharefileclient.existsasync">ShareFileClient.ExistsAsync Method</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the file exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> FileExistsAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(filePath, nameof(filePath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var fileClient = GetFileClient(shareClient, filePath);

            return await fileClient.ExistsAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to check if file '{filePath}' exists in share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Gets the properties and metadata of a file in an Azure file share.
    /// <para>
    /// Returns a <see cref="FileShareItem"/> containing file size, content type, MD5 hash,
    /// creation time, last modified time, ETag, and custom metadata.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/get-file-properties">Get File Properties (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="FileShareItem"/> with file properties and metadata, or null if the file does not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<FileShareItem> GetFilePropertiesAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(filePath, nameof(filePath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var fileClient = GetFileClient(shareClient, filePath);

            var properties = await fileClient.GetPropertiesAsync(cancellationToken: cancellationToken);

            return new FileShareItem {
                Name = Path.GetFileName(filePath),
                Path = filePath,
                ShareName = shareName,
                IsDirectory = false,
                Size = properties.Value.ContentLength,
                ContentType = properties.Value.ContentType,
                ContentMD5 = properties.Value.ContentHash != null ? Convert.ToBase64String(properties.Value.ContentHash) : null,
                CreatedOn = properties.Value.SmbProperties.FileCreatedOn,
                LastModified = properties.Value.LastModified,
                ETag = properties.Value.ETag.ToString(),
                Metadata = properties.Value.Metadata.ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase)
            };
        }
        catch (RequestFailedException ex) when (ex.ErrorCode == "ResourceNotFound") {
            return null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to get properties for file '{filePath}' in share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Copies a file from one location to another within the same storage account.
    /// <para>
    /// The copy operation is asynchronous on the server side. This method initiates the copy
    /// but may return before the copy completes. Parent directories in the destination are
    /// automatically created if they don't exist.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/copy-file">Copy File (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="sourceShare">The name of the source file share.</param>
    /// <param name="sourceFilePath">The path of the source file.</param>
    /// <param name="destinationShare">The name of the destination file share.</param>
    /// <param name="destinationFilePath">The path of the destination file.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task CopyFileAsync(string sourceShare, string sourceFilePath, string destinationShare, string destinationFilePath, CancellationToken cancellationToken = default) {
        ValidateShareName(sourceShare);
        ValidatePath(sourceFilePath, nameof(sourceFilePath));
        ValidateShareName(destinationShare);
        ValidatePath(destinationFilePath, nameof(destinationFilePath));

        try {
            var sourceShareClient = _shareServiceClient.GetShareClient(sourceShare);
            var sourceFileClient = GetFileClient(sourceShareClient, sourceFilePath);

            var destShareClient = _shareServiceClient.GetShareClient(destinationShare);
            var destFileClient = GetFileClient(destShareClient, destinationFilePath);

            await CreateParentDirectoriesAsync(destShareClient, destinationFilePath, cancellationToken);

            await destFileClient.StartCopyAsync(sourceFileClient.Uri, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to copy file from '{sourceShare}/{sourceFilePath}' to '{destinationShare}/{destinationFilePath}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sets custom metadata on a file in an Azure file share.
    /// <para>
    /// Metadata is a collection of name-value pairs associated with the file.
    /// Metadata names must adhere to C# identifier naming rules.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/set-file-metadata">Set File Metadata (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file.</param>
    /// <param name="metadata">A dictionary of metadata key-value pairs.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/>, <paramref name="filePath"/>, or <paramref name="metadata"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SetFileMetadataAsync(string shareName, string filePath, IDictionary<string, string> metadata, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(filePath, nameof(filePath));

        if (metadata == null)
            throw new ArgumentNullException(nameof(metadata));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var fileClient = GetFileClient(shareClient, filePath);

            await fileClient.SetMetadataAsync(metadata, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to set metadata for file '{filePath}' in share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
