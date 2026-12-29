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
    /// Lists all blob containers in the storage account.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of container names.</returns>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListContainersAsync(CancellationToken cancellationToken = default) {
        var containers = new List<string>();
        await foreach (var container in _blobServiceClient.GetBlobContainersAsync(cancellationToken: cancellationToken)) {
            containers.Add(container.Name);
        }
        return containers;
    }

    /// <summary>
    /// Checks if a blob container exists.
    /// </summary>
    /// <param name="containerName">The name of the container to check.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the container exists; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> ContainerExistsAsync(string containerName, CancellationToken cancellationToken = default) {

        ValidateContainerName(containerName);

        try {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            return await containerClient.ExistsAsync(cancellationToken);
        }
        catch (RequestFailedException ex) {

            throw new AzureStorageException($"Failed to check if container '{containerName}' exists.", ex.ErrorCode, ex.Status, ex);
        }

    }

    /// <summary>
    /// Checks if a blob exists in the specified container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the blob exists; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> BlobExistsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {

        // Validate the input to avoid exceptions and unnecessary API calls
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);
        try {
            return await blobClient.ExistsAsync(cancellationToken);

        }
        catch (RequestFailedException ex) {

            throw new AzureStorageException($"Failed to check if blob '{blobName}' exists in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Creates a container if it does not already exist.
    /// </summary>
    /// <param name="containerName">The name of the container to create.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>True if the container was created; false if it already existed.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<bool> CreateContainerIfNotExistsAsync(string containerName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);

        try {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var response = await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            return response != null;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to create container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Deletes multiple blobs in a container.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobNames">The collection of blob names to delete.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A comma-separated list of successfully deleted blob names.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<string> DeleteBlobsAsync(string containerName, IEnumerable<string> blobNames, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var deleted = new List<string>();

        try {
            foreach (var name in blobNames) {
                var blobClient = containerClient.GetBlobClient(name);
                var response = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
                if (response.Value) {
                    deleted.Add(name);
                }
            }

            // Return a comma-separated list of deleted blobs
            return string.Join(", ", deleted);
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to delete blobs '{string.Join(", ", blobNames)}' from container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }


    }

    /// <summary>
    /// Downloads a blob as a byte array.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The blob content as a byte array, or null if the blob does not exist.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<byte[]> DownloadBlobAsBytesAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        using var stream = await DownloadBlobAsync(containerName, blobName, cancellationToken);
        if (stream == null)
            return null;

        using var memoryStream = new MemoryStream();
#if NETSTANDARD2_0
			await stream.CopyToAsync(memoryStream);
#else
        await stream.CopyToAsync(memoryStream, cancellationToken);
#endif
        return memoryStream.ToArray();
    }

    /// <summary>
    /// Generates a SAS token for a blob with specified permissions.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="expiresIn">The duration until the token expires.</param>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The SAS token.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the storage account is not configured for SAS token generation.</exception>
    public Task<string> GenerateBlobSasTokenAsync(string containerName, string blobName, TimeSpan expiresIn, BlobSasPermissions permissions = BlobSasPermissions.Read, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        if (string.IsNullOrWhiteSpace(_options.AccountName) || string.IsNullOrWhiteSpace(_options.AccountKey)) {
            throw new InvalidOperationException("Account name and key are required to generate SAS tokens.");
        }

        var sasBuilder = new BlobSasBuilder {
            BlobContainerName = containerName,
            BlobName = blobName,
            Resource = "b",
            StartsOn = DateTimeOffset.UtcNow.AddMinutes(-5),
            ExpiresOn = DateTimeOffset.UtcNow.Add(expiresIn)
        };

        SetSasPermissions(sasBuilder, permissions);

        var credential = new StorageSharedKeyCredential(_options.AccountName, _options.AccountKey);
        var sasToken = sasBuilder.ToSasQueryParameters(credential).ToString();

        return Task.FromResult(sasToken);
    }

    /// <summary>
    /// Generates a SAS URL for a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="expiresIn">The duration until the URL expires.</param>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The complete SAS URL.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the storage account is not configured for SAS token generation.</exception>
    public async Task<string> GenerateBlobSasUrlAsync(string containerName, string blobName, TimeSpan expiresIn, BlobSasPermissions permissions = BlobSasPermissions.Read, CancellationToken cancellationToken = default) {
        var sasToken = await GenerateBlobSasTokenAsync(containerName, blobName, expiresIn, permissions, cancellationToken);
        var blobUrl = await GetBlobUrlAsync(containerName, blobName);

        return $"{blobUrl}?{sasToken}";
    }

    /// <summary>
    /// Generates a SAS token for a container with specified permissions.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="expiresIn">The duration until the token expires.</param>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The container SAS token.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the storage account is not configured for SAS token generation.</exception>
    public Task<string> GenerateContainerSasTokenAsync(string containerName, TimeSpan expiresIn, BlobSasPermissions permissions = BlobSasPermissions.Read, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);

        if (string.IsNullOrWhiteSpace(_options.AccountName) || string.IsNullOrWhiteSpace(_options.AccountKey)) {
            throw new InvalidOperationException("Account name and key are required to generate SAS tokens.");
        }

        var sasBuilder = new BlobSasBuilder {
            BlobContainerName = containerName,
            Resource = "c",
            StartsOn = DateTimeOffset.UtcNow.AddMinutes(-5),
            ExpiresOn = DateTimeOffset.UtcNow.Add(expiresIn)
        };

        SetSasPermissions(sasBuilder, permissions);

        var credential = new StorageSharedKeyCredential(_options.AccountName, _options.AccountKey);
        var sasToken = sasBuilder.ToSasQueryParameters(credential).ToString();

        return Task.FromResult(sasToken);
    }

    /// <summary>
    /// Gets blob properties including metadata.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The blob properties.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<BlobItem> GetBlobPropertiesAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try {
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            return new BlobItem {
                Name = blobName,
                Container = containerName,
                Size = properties.Value.ContentLength,
                ContentType = properties.Value.ContentType,
                ContentMD5 = properties.Value.ContentHash != null ? Convert.ToBase64String(properties.Value.ContentHash) : null,
                CreatedOn = properties.Value.CreatedOn,
                LastModified = properties.Value.LastModified,
                ETag = properties.Value.ETag.ToString(),
                Metadata = new Dictionary<string, string>(properties.Value.Metadata, StringComparer.OrdinalIgnoreCase),
                IsDirectory = false,
                BlobType = properties.Value.BlobType.ToString()
            };
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to get properties for blob '{blobName}' in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Gets container properties and metadata.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The container properties including metadata.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IDictionary<string, string>> GetContainerPropertiesAsync(string containerName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

        try {
            var properties = await containerClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
                ["ETag"] = properties.Value.ETag.ToString(),
                ["LastModified"] = properties.Value.LastModified.ToString("O"),
                ["LeaseStatus"] = properties.Value.LeaseStatus.ToString(),
                ["LeaseState"] = properties.Value.LeaseState.ToString(),
                ["HasImmutabilityPolicy"] = properties.Value.HasImmutabilityPolicy.ToString(),
                ["HasLegalHold"] = properties.Value.HasLegalHold.ToString()
            };

            foreach (var metadata in properties.Value.Metadata) {
                result[metadata.Key] = metadata.Value;
            }

            return result;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to get properties for container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Lists all blobs in a container with optional prefix filter.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="prefix">Optional prefix to filter blobs.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of blob items.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<BlobItem>> ListBlobsAsync(string containerName, string prefix = null, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobs = new List<BlobItem>();

        try {
            await foreach (var blobItem in containerClient.GetBlobsAsync(prefix: prefix, cancellationToken: cancellationToken)) {
                blobs.Add(MapToBlobItem(blobItem, containerName));
            }
            return blobs;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to list blobs in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
    }

    /// <summary>
    /// Lists all snapshots of a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of snapshot identifiers.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<string>> ListBlobSnapshotsAsync(string containerName, string blobName, CancellationToken cancellationToken = default) {
        ValidateContainerName(containerName);
        ValidateBlobName(blobName);

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var snapshots = new List<string>();

        try {
            await foreach (var blobItem in containerClient.GetBlobsAsync(
                prefix: blobName,
                states: Azure.Storage.Blobs.Models.BlobStates.Snapshots,
                cancellationToken: cancellationToken)) {
                if (blobItem.Name == blobName && blobItem.Snapshot != null) {
                    snapshots.Add(blobItem.Snapshot);
                }
            }
            return snapshots;
        }
        catch (RequestFailedException ex) {
            throw new AzureStorageException($"Failed to list snapshots for blob '{blobName}' in container '{containerName}'.", ex.ErrorCode, ex.Status, ex);
        }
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
        ValidateContainerName(containerName);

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

    /// <summary>
    /// Generates a SAS token for a blob with specified permissions.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="expiresIn">The duration until the token expires.</param>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The SAS token.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the storage account is not configured for SAS token generation.</exception>
    public Task<string> GenerateBlobSasTokenAsync(string containerName, string blobName, TimeSpan expiresIn, Core.Domain.Models.BlobSasPermissions permissions = Core.Domain.Models.BlobSasPermissions.Read, CancellationToken cancellationToken = default) {
        // Convert Core.Domain.Models.BlobSasPermissions to Azure.Storage.Sas.BlobSasPermissions
        var azurePermissions = ConvertToAzureSasPermissions(permissions);
        return GenerateBlobSasTokenAsync(containerName, blobName, expiresIn, azurePermissions, cancellationToken);
    }

    /// <summary>
    /// Generates a SAS URL for a blob.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="blobName">The name of the blob.</param>
    /// <param name="expiresIn">The duration until the URL expires.</param>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The complete SAS URL.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> or <paramref name="blobName"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the storage account is not configured for SAS token generation.</exception>
    public Task<string> GenerateBlobSasUrlAsync(string containerName, string blobName, TimeSpan expiresIn, Core.Domain.Models.BlobSasPermissions permissions = Core.Domain.Models.BlobSasPermissions.Read, CancellationToken cancellationToken = default) {
        // Convert Core.Domain.Models.BlobSasPermissions to Azure.Storage.Sas.BlobSasPermissions
        var azurePermissions = ConvertToAzureSasPermissions(permissions);
        return GenerateBlobSasUrlAsync(containerName, blobName, expiresIn, azurePermissions, cancellationToken);
    }

    /// <summary>
    /// Generates a SAS token for a container with specified permissions.
    /// </summary>
    /// <param name="containerName">The name of the container.</param>
    /// <param name="expiresIn">The duration until the token expires.</param>
    /// <param name="permissions">The permissions to grant.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The container SAS token.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="containerName"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the storage account is not configured for SAS token generation.</exception>
    public Task<string> GenerateContainerSasTokenAsync(string containerName, TimeSpan expiresIn, Core.Domain.Models.BlobSasPermissions permissions = Core.Domain.Models.BlobSasPermissions.Read, CancellationToken cancellationToken = default) {
        // Convert Core.Domain.Models.BlobSasPermissions to Azure.Storage.Sas.BlobSasPermissions
        var azurePermissions = ConvertToAzureSasPermissions(permissions);
        return GenerateContainerSasTokenAsync(containerName, expiresIn, azurePermissions, cancellationToken);
    }

    /// <summary>
    /// Converts custom BlobSasPermissions to Azure SDK BlobSasPermissions.
    /// </summary>
    private static BlobSasPermissions ConvertToAzureSasPermissions(Core.Domain.Models.BlobSasPermissions permissions) {
        BlobSasPermissions azurePermissions = default;

        if (permissions.HasFlag(Core.Domain.Models.BlobSasPermissions.Read))
            azurePermissions |= BlobSasPermissions.Read;
        if (permissions.HasFlag(Core.Domain.Models.BlobSasPermissions.Add))
            azurePermissions |= BlobSasPermissions.Add;
        if (permissions.HasFlag(Core.Domain.Models.BlobSasPermissions.Create))
            azurePermissions |= BlobSasPermissions.Create;
        if (permissions.HasFlag(Core.Domain.Models.BlobSasPermissions.Write))
            azurePermissions |= BlobSasPermissions.Write;
        if (permissions.HasFlag(Core.Domain.Models.BlobSasPermissions.Delete))
            azurePermissions |= BlobSasPermissions.Delete;
        if (permissions.HasFlag(Core.Domain.Models.BlobSasPermissions.List))
            azurePermissions |= BlobSasPermissions.List;

        return azurePermissions;
    }

    /// <summary>
    /// Sets the SAS permissions on a BlobSasBuilder.
    /// </summary>
    private static void SetSasPermissions(BlobSasBuilder sasBuilder, BlobSasPermissions permissions) {
        // Build a combined BlobSasPermissions value and set it once on the builder.
        BlobSasPermissions combined = default(BlobSasPermissions);

        if (permissions.HasFlag(BlobSasPermissions.Read))
            combined |= BlobSasPermissions.Read;
        if (permissions.HasFlag(BlobSasPermissions.Add))
            combined |= BlobSasPermissions.Add;
        if (permissions.HasFlag(BlobSasPermissions.Create))
            combined |= BlobSasPermissions.Create;
        if (permissions.HasFlag(BlobSasPermissions.Write))
            combined |= BlobSasPermissions.Write;
        if (permissions.HasFlag(BlobSasPermissions.Delete))
            combined |= BlobSasPermissions.Delete;
        if (permissions.HasFlag(BlobSasPermissions.List))
            combined |= BlobSasPermissions.List;

        sasBuilder.SetPermissions(combined);
    }
}
