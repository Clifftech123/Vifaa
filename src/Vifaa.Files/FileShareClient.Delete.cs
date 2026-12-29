using System;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Vifaa.Files.Internal;

namespace Vifaa.Files;

public partial class FileShareClient {
    /// <summary>
    /// Deletes a file from an Azure file share if it exists.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/delete-file2">Delete File (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the file was deleted; false if it did not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> DeleteFileAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        Guard.NotBlank(shareName, nameof(shareName));
        Guard.NotBlank(filePath, nameof(filePath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var fileClient = SharePaths.GetFileClient(shareClient, filePath);

            var response = await fileClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return response.Value;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to delete file '{filePath}' from share '{shareName}'.");
        }
    }
}
