namespace Vifaa.Blobs;

public partial class BlobStorageClient {
    /// <summary>
    /// The <see cref="GenerateBlobSasUri"/> operation returns a temporary link to one blob, carrying a shared
    /// access signature (SAS). Anyone who has the link can use it until it expires, so treat it like a
    /// password. Links to an HTTPS account only work over HTTPS.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// What the holder of the link may do. The default is read only.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the blob with a shared access signature.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is zero or negative.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="permissions"/> is <see cref="BlobAccessPermissions.None"/>.
    /// </exception>
    public Uri GenerateBlobSasUri(string containerName, string blobName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read) {
        var blob = GetBlob(containerName, blobName);
        EnsureCanSign(blob.CanGenerateSasUri);
        return blob.GenerateSasUri(BlobSasBuilderFactory.Create(containerName, blobName, expiresIn, permissions, blob.Uri.Scheme == Uri.UriSchemeHttps));
    }

    /// <summary>
    /// The <see cref="GenerateContainerSasUri"/> operation returns a temporary link to a container, carrying a
    /// shared access signature (SAS). Anyone who has the link can use it until it expires, so treat it like a
    /// password. Grant <see cref="BlobAccessPermissions.List"/> to let the holder list the blobs.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// What the holder of the link may do. The default is read only.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the container with a shared access signature.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is zero or negative.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="permissions"/> is <see cref="BlobAccessPermissions.None"/>.
    /// </exception>
    public Uri GenerateContainerSasUri(string containerName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read) {
        var container = GetContainer(containerName);
        EnsureCanSign(container.CanGenerateSasUri);
        return container.GenerateSasUri(BlobSasBuilderFactory.Create(containerName, blobName: null, expiresIn, permissions, container.Uri.Scheme == Uri.UriSchemeHttps));
    }

    private static void EnsureCanSign(bool canSign) {
        if (!canSign)
            throw new InvalidOperationException("Creating a SAS link needs a client that signs in with the storage account key.");
    }
}
