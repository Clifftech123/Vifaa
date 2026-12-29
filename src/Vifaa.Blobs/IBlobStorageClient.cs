namespace Vifaa.Blobs;

/// <summary>
/// Everyday work with Azure Blob Storage: containers, uploads, downloads, listing, metadata, copies, snapshots and temporary links.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa(...).AddBlobStorage()</c> and inject this interface.</para>
/// <para>Failed requests to Azure throw <see cref="AzureStorageException"/>, which carries the HTTP status and the Azure error code.</para>
/// <para>See <see href="https://learn.microsoft.com/azure/storage/blobs/storage-blobs-introduction">Introduction to Azure Blob Storage</see>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/blobs.md">the Vifaa Blobs guide</see>.</para>
/// </remarks>
public interface IBlobStorageClient {
    // Containers

    /// <summary>
    /// The <see cref="CreateContainerIfNotExistsAsync"/> operation creates a new private container, if it does
    /// not already exist. Container names are 3 to 63 lowercase letters, numbers and hyphens.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateContainerIfNotExistsAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteContainerAsync"/> operation deletes a container and every blob in it, if the
    /// container exists. Azure can take a while to finish. Until then, a container with the same name cannot be
    /// created.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteContainerAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ContainerExistsAsync"/> operation checks whether a container exists in the storage
    /// account.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the container exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> ContainerExistsAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetContainersAsync"/> operation returns an async sequence of the names of the containers
    /// in the storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the container names, fetched from Azure page by page as you read
    /// them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    IAsyncEnumerable<string> GetContainersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetContainerDetailsAsync"/> operation returns the system properties and user-defined
    /// metadata of a container.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobContainerDetails"/> for the container.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobContainerDetails> GetContainerDetailsAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetContainerMetadataAsync"/> operation sets user-defined metadata on a container,
    /// replacing all the metadata it already has.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetContainerMetadataAsync(string containerName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    // Uploads

    /// <summary>
    /// The <see cref="UploadBlobAsync(string, string, Stream, string, bool, CancellationToken)"/> operation
    /// uploads the content of a stream to a blob. With <paramref name="overwrite"/> set to <c>false</c>, an
    /// existing blob is left untouched and the upload fails.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The data to upload, read from its current position. The stream is left open.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobUploadResult> UploadBlobAsync(string containerName, string blobName, Stream content, string? contentType = null, bool overwrite = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadBlobAsync(string, string, byte[], string, bool, CancellationToken)"/> operation
    /// uploads an array of bytes to a blob. With <paramref name="overwrite"/> set to <c>false</c>, an existing
    /// blob is left untouched and the upload fails.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The bytes to upload.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobUploadResult> UploadBlobAsync(string containerName, string blobName, byte[] content, string? contentType = null, bool overwrite = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadBlobFromFileAsync"/> operation uploads a local file to a blob. The file is read as
    /// it is sent, so large files do not have to fit in memory.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="filePath">
    /// The path of the local file.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="FileNotFoundException">
    /// The local file does not exist.
    /// </exception>
    Task<BlobUploadResult> UploadBlobFromFileAsync(string containerName, string blobName, string filePath, string? contentType = null, bool overwrite = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadBlobsFromFilesAsync"/> operation uploads several local files, one blob at a time.
    /// The upload stops at the first failure. Blobs uploaded before it stay in the container, and the exception
    /// lists them.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="filePathsByBlobName">
    /// The blobs to create: each key is a blob name and each value is the path of a local file.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the names of the blobs that were uploaded.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<string>> UploadBlobsFromFilesAsync(string containerName, IReadOnlyDictionary<string, string> filePathsByBlobName, bool overwrite = true, CancellationToken cancellationToken = default);

    // Downloads

    /// <summary>
    /// The <see cref="OpenReadBlobAsync"/> operation opens a stream for reading a blob, without loading it into
    /// memory first. The stream is read forward only, straight from Azure.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if the blob does not exist. Dispose it when you are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream?> OpenReadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DownloadBlobAsBytesAsync"/> operation downloads the whole content of a blob into memory.
    /// For large blobs, use <see cref="OpenReadBlobAsync"/> or <see cref="DownloadBlobToFileAsync"/>.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="byte"/> array of the content, or <c>null</c> if the blob does not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<byte[]?> DownloadBlobAsBytesAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DownloadBlobToFileAsync"/> operation downloads a blob to a local file. The download goes
    /// to a temporary file first, so a failure never leaves a half-written file behind.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="filePath">
    /// Where to save the file. The folder has to exist.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace what is already there. The default is <c>true</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="IOException">
    /// The file already exists and <paramref name="overwrite"/> is <c>false</c>, or it cannot be written.
    /// </exception>
    Task DownloadBlobToFileAsync(string containerName, string blobName, string filePath, bool overwrite = true, CancellationToken cancellationToken = default);

    // Finding blobs

    /// <summary>
    /// The <see cref="GetBlobUri"/> operation returns the address of a blob, without calling Azure. This does
    /// not call Azure, does not check that the blob exists and does not grant access. To share a private blob,
    /// use <see cref="GenerateBlobSasUri"/>.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the blob.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Uri GetBlobUri(string containerName, string blobName);

    /// <summary>
    /// The <see cref="BlobExistsAsync"/> operation checks whether a blob exists in a container.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the blob exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> BlobExistsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetBlobDetailsAsync"/> operation returns the system properties and user-defined metadata
    /// of a blob, without its content.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobDetails"/> for the blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if the blob does not exist or a failure occurs. It
    /// carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobDetails> GetBlobDetailsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetBlobsAsync"/> operation returns an async sequence of the blobs in a container, with
    /// their properties and metadata. Use <c>await foreach</c>. Errors are thrown while you read, not when you
    /// call.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="prefix">
    /// Optional. Only blobs whose names start with this text are listed.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the blobs with their properties and metadata, fetched from Azure
    /// page by page as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<BlobDetails> GetBlobsAsync(string containerName, string? prefix = null, CancellationToken cancellationToken = default);

    // Metadata and tiers

    /// <summary>
    /// The <see cref="GetBlobMetadataAsync"/> operation returns the user-defined metadata of a blob.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A dictionary of the name and value pairs. Keys ignore case.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IDictionary<string, string>> GetBlobMetadataAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetBlobMetadataAsync"/> operation sets user-defined metadata on a blob, replacing all the
    /// metadata it already has.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetBlobMetadataAsync(string containerName, string blobName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetBlobContentTypeAsync"/> operation changes the content type of a blob. The other HTTP
    /// headers and the content hash are kept. The call fails if the blob changes while it runs.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="contentType">
    /// The new MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetBlobContentTypeAsync(string containerName, string blobName, string contentType, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetBlobAccessTierAsync"/> operation moves a blob to another access tier. An archived blob
    /// has to be moved back to a warmer tier before it can be read, which can take hours.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="accessTier">
    /// The tier to move the blob to.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="accessTier"/> is not a known tier.
    /// </exception>
    Task SetBlobAccessTierAsync(string containerName, string blobName, BlobAccessTier accessTier, CancellationToken cancellationToken = default);

    // Copy, move and delete

    /// <summary>
    /// The <see cref="CopyBlobAsync"/> operation copies a blob within the storage account. Azure copies in the
    /// background. This method returns only after the copy has finished.
    /// </summary>
    /// <param name="sourceContainerName">
    /// The container that holds the blob to copy.
    /// </param>
    /// <param name="sourceBlobName">
    /// The name of the blob to copy.
    /// </param>
    /// <param name="destinationContainerName">
    /// The container to write to. It has to exist.
    /// </param>
    /// <param name="destinationBlobName">
    /// The name to write. An existing blob with this name is replaced.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CopyBlobAsync(string sourceContainerName, string sourceBlobName, string destinationContainerName, string destinationBlobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="MoveBlobAsync"/> operation moves a blob to another name or container. This is a copy
    /// followed by a delete. The source is deleted only after the copy succeeds, and only if it did not change
    /// in the meantime. If the delete fails, both blobs exist.
    /// A blob that has snapshots is not moved, because a copy does not carry them over.
    /// </summary>
    /// <param name="sourceContainerName">
    /// The container that holds the blob to move.
    /// </param>
    /// <param name="sourceBlobName">
    /// The name of the blob to move.
    /// </param>
    /// <param name="destinationContainerName">
    /// The container to write to. It has to exist.
    /// </param>
    /// <param name="destinationBlobName">
    /// The name to write. An existing blob with this name is replaced.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts. The destination is the same blob as the source.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task MoveBlobAsync(string sourceContainerName, string sourceBlobName, string destinationContainerName, string destinationBlobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenameBlobAsync"/> operation renames a blob within its container. It works like
    /// <see cref="MoveBlobAsync"/>: the blob is copied, then the original is deleted.
    /// A blob that has snapshots is not moved, because a copy does not carry them over.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="newBlobName">
    /// The new name of the blob.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts. The new name is the same as the current name.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenameBlobAsync(string containerName, string blobName, string newBlobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteBlobAsync"/> operation deletes a blob, if it exists. A blob that has snapshots
    /// cannot be deleted until the snapshots are removed.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="includeSnapshots">
    /// Whether to delete the snapshots of the blob along with it. The default is <c>false</c>, and Azure then
    /// refuses to delete a blob that has snapshots.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the blob was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteBlobAsync(string containerName, string blobName, bool includeSnapshots = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteBlobsAsync"/> operation deletes several blobs, one at a time. The work stops at the
    /// first failure, and the exception lists what was already deleted.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobNames">
    /// The names of the blobs to delete.
    /// </param>
    /// <param name="includeSnapshots">
    /// Whether to delete the snapshots of the blob along with it. The default is <c>false</c>, and Azure then
    /// refuses to delete a blob that has snapshots.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the names of the blobs that were deleted. Names that did not exist are left out.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<string>> DeleteBlobsAsync(string containerName, IEnumerable<string> blobNames, bool includeSnapshots = false, CancellationToken cancellationToken = default);

    // Snapshots

    /// <summary>
    /// The <see cref="CreateBlobSnapshotAsync"/> operation creates a read-only snapshot of a blob as it is now.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the identifier of the snapshot.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> CreateBlobSnapshotAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetBlobSnapshotsAsync"/> operation returns an async sequence of the snapshot identifiers
    /// of a blob. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the snapshot identifiers, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<string> GetBlobSnapshotsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    // Shared access links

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
    Uri GenerateBlobSasUri(string containerName, string blobName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read);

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
    Uri GenerateContainerSasUri(string containerName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read);
}
