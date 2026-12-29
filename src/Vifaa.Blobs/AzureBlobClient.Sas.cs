using System;
using System.Threading;
using System.Threading.Tasks;
using Vifaa.Blobs.Models;

namespace Vifaa.Blobs;

public partial class AzureBlobClient {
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
        Guard.NotBlank(containerName, nameof(containerName));
        Guard.NotBlank(blobName, nameof(blobName));

        return Task.FromResult(_sasTokenGenerator.ForBlob(containerName, blobName, expiresIn, permissions));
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
        Guard.NotBlank(containerName, nameof(containerName));

        return Task.FromResult(_sasTokenGenerator.ForContainer(containerName, expiresIn, permissions));
    }
}
