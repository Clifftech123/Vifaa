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
    /// Lists all file shares in the storage account.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/files/storage-how-to-create-file-share">Create an Azure file share</see>
    /// </para>
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of file share names.</returns>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListSharesAsync(CancellationToken cancellationToken = default) {
        var shares = new List<string>();

        try {
            await foreach (var share in _shareServiceClient.GetSharesAsync(cancellationToken: cancellationToken)) {
                shares.Add(share.Name);
            }

            return shares;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException("Failed to list file shares.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Creates a file share if it does not already exist.
    /// <para>
    /// File share names must be lowercase, 3-63 characters, and contain only letters, numbers, and hyphens.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/naming-and-referencing-shares--directories--files--and-metadata">Naming and Referencing Shares, Directories, Files, and Metadata</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the share was created; false if it already existed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> CreateShareIfNotExistsAsync(string shareName, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var response = await shareClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            return response != null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to create file share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Deletes a file share if it exists.
    /// <para>
    /// Warning: Deleting a share permanently removes all files and directories within it.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/files/storage-how-to-create-file-share">Create an Azure file share</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the share was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteShareAsync(string shareName, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var response = await shareClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete file share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Checks if a file share exists in the storage account.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.storage.files.shares.shareclient.existsasync">ShareClient.ExistsAsync Method</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the share exists; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> ShareExistsAsync(string shareName, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            return await shareClient.ExistsAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to check if file share '{shareName}' exists.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Sets the quota (maximum size) for a file share.
    /// <para>
    /// The quota determines the maximum size of the file share in gigabytes (GB).
    /// Valid range: 1 GB to 102,400 GB (100 TiB) for premium and standard shares.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/files/storage-files-scale-targets">Azure Files scalability and performance targets</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="quotaInGB">The quota size in gigabytes (1-102400 GB).</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when quota is not between 1 and 102400 GB.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task SetShareQuotaAsync(string shareName, int quotaInGB, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);

        if (quotaInGB < 1 || quotaInGB > 102400)
            throw new ArgumentOutOfRangeException(nameof(quotaInGB), "Quota must be between 1 and 102400 GB.");

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            await shareClient.SetQuotaAsync(quotaInGB, cancellationToken);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to set quota for file share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Maps an Azure SDK ShareFileItem to the wrapper's FileShareItem model.
    /// </summary>
    /// <param name="item">The Azure SDK ShareFileItem.</param>
    /// <param name="shareName">The name of the share containing the item.</param>
    /// <param name="basePath">The base directory path (for constructing the full path).</param>
    /// <returns>A FileShareItem with mapped properties.</returns>
    private static FileShareItem MapToFileShareItem(ShareFileItem item, string shareName, string basePath) {
        var fullPath = string.IsNullOrWhiteSpace(basePath) ? item.Name : $"{basePath}/{item.Name}";

        return new FileShareItem {
            Name = item.Name,
            Path = fullPath,
            ShareName = shareName,
            IsDirectory = item.IsDirectory,
            Size = item.IsDirectory ? null : item.FileSize,
            LastModified = item.Properties?.LastModified,
            ETag = item.Properties?.ETag.ToString()
        };
    }
}
