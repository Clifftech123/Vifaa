using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Azlume.Core;
using Azlume.Core.Domain.Models;
using BlobSasPermissions = Azure.Storage.Sas.BlobSasPermissions;

namespace Azlume.Blobs;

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
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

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
            throw new AzureStorageException($"Blob '{blobName}' already exists in container '{containerName}' and overwrite is set to false.", ex.ErrorCode, ex.Status, ex);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to upload blob '{blobName}' to container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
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
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        if (string.IsNullOrWhiteSpace(filePath)) {
            throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
        }

        if (!File.Exists(filePath)) {
            throw new FileNotFoundException($"File '{filePath}' does not exist.", filePath);
        }

        using var fileStream = File.OpenRead(filePath);
        await UploadBlobAsync(containerName, blobName, fileStream, contentType, overwrite, cancellationToken);
    }
}
