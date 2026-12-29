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
    /// Downloads a file from an Azure file share to a stream.
    /// <para>
    /// The returned stream is a MemoryStream positioned at the beginning.
    /// The caller is responsible for disposing the returned stream.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/get-file">Get File (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file to download.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A stream containing the file content, or null if the file does not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<Stream> DownloadFileAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        ValidateShareName(shareName);
        ValidatePath(filePath, nameof(filePath));

        try {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var fileClient = GetFileClient(shareClient, filePath);

            var response = await fileClient.DownloadAsync(cancellationToken: cancellationToken);
            var memoryStream = new MemoryStream();
            await response.Value.Content.CopyToAsync(memoryStream, cancellationToken);
            memoryStream.Position = 0;
            return memoryStream;
        }
        catch (RequestFailedException ex) when (ex.ErrorCode == "ResourceNotFound") {
            return null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to download file '{filePath}' from share '{shareName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Downloads a file from an Azure file share as a byte array.
    /// <para>
    /// This is a convenience method that downloads the file and converts the stream to a byte array.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/get-file">Get File (REST API)</see>
    /// </para>
    /// </summary>
    /// <param name="shareName">The name of the file share.</param>
    /// <param name="filePath">The path of the file to download.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A byte array containing the file content, or null if the file does not exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="shareName"/> or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<byte[]> DownloadFileAsBytesAsync(string shareName, string filePath, CancellationToken cancellationToken = default) {
        using var stream = await DownloadFileAsync(shareName, filePath, cancellationToken);
        if (stream == null)
            return null;

        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream, cancellationToken);
        return memoryStream.ToArray();
    }
}
