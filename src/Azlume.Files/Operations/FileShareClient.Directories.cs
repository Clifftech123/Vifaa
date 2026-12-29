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
    /// Creates a directory in a file share if it does not already exist.
    /// <para>
    /// Supports nested directory paths (e.g., "folder1/folder2/folder3").
    /// Parent directories are automatically created as needed.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/create-directory">Create Directory (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The path of the directory to create (use forward slashes for nested paths).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the directory was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="directoryPath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> CreateDirectoryIfNotExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(directoryPath, nameof(directoryPath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var directoryClient = shareClient.GetDirectoryClient(directoryPath);
            var response = await directoryClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            return response != null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to create directory '{directoryPath}' in share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Deletes a directory from a file share if it exists.
    /// <para>
    /// Warning: The directory must be empty before deletion. Delete all files and subdirectories first.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/delete-directory">Delete Directory (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The path of the directory to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the directory was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="directoryPath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., directory not empty).</exception>
    public async Task<bool> DeleteDirectoryAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(directoryPath, nameof(directoryPath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var directoryClient = shareClient.GetDirectoryClient(directoryPath);
            var response = await directoryClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete directory '{directoryPath}' from share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Checks if a directory exists in a file share.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.storage.files.shares.sharedirectoryclient.existsasync">ShareDirectoryClient.ExistsAsync Method</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The path of the directory to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the directory exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="directoryPath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DirectoryExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(directoryPath, nameof(directoryPath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var directoryClient = shareClient.GetDirectoryClient(directoryPath);
            return await directoryClient.ExistsAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to check if directory '{directoryPath}' exists in share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Lists all files and subdirectories within a directory in a file share.
    /// <para>
    /// If no directory path is specified, lists items in the root directory.
    /// Use the IsDirectory property on returned items to distinguish between files and directories.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/list-directories-and-files">List Directories and Files (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="directoryPath">The directory path to list (optional, defaults to root directory).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of <see cref="FileShareItem"/> objects representing files and directories.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<FileShareItem>> ListFilesAndDirectoriesAsync(string shareName, string directoryPath = null, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);

        var items = new List<FileShareItem>();

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var directoryClient = string.IsNullOrWhiteSpace(directoryPath)
                ? shareClient.GetRootDirectoryClient()
                : shareClient.GetDirectoryClient(directoryPath);

            await foreach (var item in directoryClient.GetFilesAndDirectoriesAsync(cancellationToken: cancellationToken)) {
                items.Add(MapToFileShareItem(item, shareName, directoryPath));
            }

            return items;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to list files and directories in share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }
}
