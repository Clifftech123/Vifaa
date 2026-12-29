using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa.Blobs;

public partial class AzureBlobClient {
    /// <summary>
    /// Uploads a blob from a stream.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="content">The stream containing the blob data.</param>
    /// <param name="contentType">The content type (MIME type) of the blob.</param>
    /// <param name="overwrite">Whether to overwrite the blob if it already exists.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="content"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task UploadBlobAsync(string containerName, string blobName, Stream content, string contentType = null, bool overwrite = true, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        if (content == null) {
            throw new ArgumentNullException(nameof(content));
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var options = new Azure.Storage.Blobs.Models.BlobUploadOptions();
            if (!overwrite) {
                options.Conditions = new Azure.Storage.Blobs.Models.BlobRequestConditions { IfNoneMatch = ETag.All };
            }
            if (!string.IsNullOrWhiteSpace(contentType)) {
                options.HttpHeaders = new Azure.Storage.Blobs.Models.BlobHttpHeaders {
                    ContentType = contentType
                };
            }

            await blobClient.UploadAsync(content, options, cancellationToken);
        }
        catch (RequestFailedException ex) when (!overwrite && ex.ErrorCode is "BlobAlreadyExists" or "ConditionNotMet") {
            throw StorageErrors.From(ex, $"Blob '{blobName}' already exists in container '{containerName}' and overwrite is set to false.");
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to upload blob '{blobName}' to container '{containerName}'.");
        }
    }

    /// <summary>
    /// Uploads a blob from a byte array.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="content">The byte array containing the blob data.</param>
    /// <param name="contentType">The content type (MIME type) of the blob.</param>
    /// <param name="overwrite">Whether to overwrite the blob if it already exists.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="content"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task UploadBlobAsync(string containerName, string blobName, byte[] content, string contentType = null, bool overwrite = true, CancellationToken cancellationToken = default) {
        if (content == null) {
            throw new ArgumentNullException(nameof(content));
        }

        using var memoryStream = new MemoryStream(content);
        await UploadBlobAsync(containerName, blobName, memoryStream, contentType, overwrite, cancellationToken);
    }

    /// <summary>
    /// Uploads a blob from a local file.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="filePath">The local file path to upload.</param>
    /// <param name="contentType">The content type (MIME type) of the blob.</param>
    /// <param name="overwrite">Whether to overwrite the blob if it already exists.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/>, <paramref name="blobName"/>, or <paramref name="filePath"/> is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the specified file does not exist.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task UploadBlobFromFileAsync(string containerName, string blobName, string filePath, string contentType = null, bool overwrite = true, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        Guard.NotBlank(filePath, nameof(filePath));

        if (!File.Exists(filePath)) {
            throw new FileNotFoundException($"File '{filePath}' does not exist.", filePath);
        }

        using var fileStream = File.OpenRead(filePath);
        await UploadBlobAsync(containerName, blobName, fileStream, contentType, overwrite, cancellationToken);
    }

    /// <summary>
    /// Uploads multiple blobs from local files in batch.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="files">A dictionary where keys are blob names and values are local file paths.</param>
    /// <param name="overwrite">Whether to overwrite blobs if they already exist.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A comma-separated list of successfully uploaded blob names.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="files"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when any upload operation fails.</exception>
    public async Task<string> UploadBlobsAsync(string containerName, IDictionary<string, string> files, bool overwrite = true, CancellationToken cancellationToken = default) {
        Guard.NotBlank(containerName, nameof(containerName));

        if (files == null) {
            throw new ArgumentNullException(nameof(files));
        }

        var uploaded = new List<string>();

        try {
            foreach (var file in files) {
                await UploadBlobFromFileAsync(containerName, file.Key, file.Value, null, overwrite, cancellationToken);
                uploaded.Add(file.Key);
            }

            // Return a comma-separated list of uploaded blobs
            return string.Join(", ", uploaded);
        }
        catch (Exception ex) when (ex is not OperationCanceledException) {
            // If we have partial uploads, include that info in the error message
            var successMessage = uploaded.Count > 0
                ? $" Successfully uploaded: {string.Join(", ", uploaded)}."
                : string.Empty;

            throw new AzureStorageException(
                $"Failed to upload all blobs to container '{containerName}'.{successMessage}",
                ex is RequestFailedException reqEx ? reqEx.ErrorCode : null,
                ex is RequestFailedException reqEx2 ? reqEx2.Status : 0,
                ex);
        }
    }
}
