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
    /// The <see cref="UploadBlobAsync(string, string, Stream, string, bool, string, CancellationToken)"/> operation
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
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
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
    Task<BlobUploadResult> UploadBlobAsync(string containerName, string blobName, Stream content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadBlobAsync(string, string, byte[], string, bool, string, CancellationToken)"/> operation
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
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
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
    Task<BlobUploadResult> UploadBlobAsync(string containerName, string blobName, byte[] content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default);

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
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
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
    Task SetBlobMetadataAsync(string containerName, string blobName, IDictionary<string, string> metadata, string? leaseId = null, CancellationToken cancellationToken = default);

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
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry it.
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
    Task<bool> DeleteBlobAsync(string containerName, string blobName, bool includeSnapshots = false, string? leaseId = null, CancellationToken cancellationToken = default);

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

    // Tags

    /// <summary>
    /// The <see cref="GetBlobTagsAsync"/> operation returns the index tags of a blob. Unlike metadata, tags are
    /// indexed, so <see cref="FindBlobsByTagsAsync"/> can search them.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IDictionary{TKey, TValue}"/> of the tags, empty when the blob has none. Tag names are
    /// case-sensitive.
    /// </returns>
    /// <remarks>
    /// Needs the <c>Storage Blob Data Owner</c> role, or a SAS link with the tags permission. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IDictionary<string, string>> GetBlobTagsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetBlobTagsAsync"/> operation replaces all the index tags of a blob. An empty dictionary
    /// removes them.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="tags">
    /// Up to 10 tags. Names have 1 to 128 characters and values up to 256, using letters, digits, spaces and <c>+ -
    /// . / : = _</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Setting tags does not change the blob's ETag or last-modified time. Needs the <c>Storage Blob Data Owner</c>
    /// role, or a SAS link with the tags permission. An <see cref="AzureStorageException"/> will be thrown if a
    /// failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetBlobTagsAsync(string containerName, string blobName, IDictionary<string, string> tags, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="FindBlobsByTagsAsync"/> operation returns an async sequence of the blobs whose tags match a
    /// filter, across the account or in one container. Use <c>await foreach</c>. Errors are thrown while you read,
    /// not when you call.
    /// </summary>
    /// <param name="tagFilter">
    /// A filter such as <c>"project" = 'alpha' AND "year" &gt;= '2026'</c>. Tag names are in double quotes and
    /// values in single quotes.
    /// </param>
    /// <param name="containerName">
    /// Optional. The container to search. <c>null</c>, the default, searches every container in the account.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="BlobTagMatch"/>, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// The index is updated shortly after tags change, so a new tag can take a moment to be found. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<BlobTagMatch> FindBlobsByTagsAsync(string tagFilter, string? containerName = null, CancellationToken cancellationToken = default);

    // HTTP headers

    /// <summary>
    /// The <see cref="SetBlobHttpHeadersAsync"/> operation replaces the HTTP headers that Azure sends with a blob:
    /// content type, encoding, language, disposition, cache control and hash.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="headers">
    /// The headers. A header left <c>null</c> is removed from the blob.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// To change only the content type, use <see cref="SetBlobContentTypeAsync"/>, which keeps the other headers.
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetBlobHttpHeadersAsync(string containerName, string blobName, BlobHttpHeaders headers, string? leaseId = null, CancellationToken cancellationToken = default);

    // Versions, snapshots and soft delete

    /// <summary>
    /// The <see cref="GetBlobVersionsAsync"/> operation returns an async sequence of the versions of a blob, oldest
    /// first. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="BlobDetails"/>, one per version, with
    /// <see cref="BlobDetails.VersionId"/> set and <see cref="BlobDetails.IsLatestVersion"/> true for the current
    /// one.
    /// </returns>
    /// <remarks>
    /// Azure keeps versions only when blob versioning is turned on for the account. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<BlobDetails> GetBlobVersionsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenReadBlobVersionAsync"/> operation opens a stream that reads one version of a blob.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="versionId">
    /// The ID of the version, as returned by <see cref="GetBlobVersionsAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if the version does not exist. Dispose it when you
    /// are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream?> OpenReadBlobVersionAsync(string containerName, string blobName, string versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteBlobVersionAsync"/> operation deletes one earlier version of a blob, if it exists.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="versionId">
    /// The ID of the version, as returned by <see cref="GetBlobVersionsAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the version was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// The current version cannot be deleted this way: use <see cref="DeleteBlobAsync"/>, which keeps it as an
    /// earlier version. An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the
    /// HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteBlobVersionAsync(string containerName, string blobName, string versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PromoteBlobVersionAsync"/> operation makes an earlier version the current content of a blob,
    /// by copying it over the blob. Azure keeps the replaced content as another version.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="versionId">
    /// The ID of the version, as returned by <see cref="GetBlobVersionsAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// It waits until the copy has finished. An <see cref="AzureStorageException"/> will be thrown if a failure
    /// occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task PromoteBlobVersionAsync(string containerName, string blobName, string versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenReadBlobSnapshotAsync"/> operation opens a stream that reads a snapshot of a blob.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="snapshot">
    /// The identifier of the snapshot, as returned by <see cref="CreateBlobSnapshotAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if the snapshot does not exist. Dispose it when you
    /// are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream?> OpenReadBlobSnapshotAsync(string containerName, string blobName, string snapshot, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteBlobSnapshotAsync"/> operation deletes one snapshot of a blob, if it exists.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="snapshot">
    /// The identifier of the snapshot, as returned by <see cref="CreateBlobSnapshotAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the snapshot was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteBlobSnapshotAsync(string containerName, string blobName, string snapshot, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UndeleteBlobAsync"/> operation restores a soft-deleted blob and its soft-deleted snapshots.
    /// Restoring a blob that is not deleted does nothing.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// It works only while the account's soft delete retention period lasts. With versioning on, restore an earlier
    /// version with <see cref="PromoteBlobVersionAsync"/> instead. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UndeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedBlobsAsync"/> operation returns an async sequence of the soft-deleted blobs in a
    /// container. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="prefix">
    /// Optional. Only blobs whose names start with this text, such as <c>reports/</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="BlobDetails"/>, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<BlobDetails> GetDeletedBlobsAsync(string containerName, string? prefix = null, CancellationToken cancellationToken = default);

    // Legal hold and immutability

    /// <summary>
    /// The <see cref="SetBlobLegalHoldAsync"/> operation places or removes a legal hold. A blob under a legal hold
    /// cannot be changed or deleted until the hold is removed.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="hasLegalHold">
    /// <c>true</c> to place the hold; <c>false</c> to remove it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// It needs version-level immutability support on the container or the account. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetBlobLegalHoldAsync(string containerName, string blobName, bool hasLegalHold, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetBlobImmutabilityPolicyAsync"/> operation keeps a blob from being changed or deleted until
    /// a date.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="expiresOn">
    /// When the blob can be changed again.
    /// </param>
    /// <param name="mode">
    /// Unlocked, the default, allows the date to be moved or the policy deleted. Locked allows only a later date,
    /// and can never be undone.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// It needs version-level immutability support on the container or the account. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetBlobImmutabilityPolicyAsync(string containerName, string blobName, DateTimeOffset expiresOn, BlobImmutabilityPolicyMode mode = BlobImmutabilityPolicyMode.Unlocked, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteBlobImmutabilityPolicyAsync"/> operation removes an unlocked immutability policy from a
    /// blob. A locked policy cannot be removed.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeleteBlobImmutabilityPolicyAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    // Copies from other accounts

    /// <summary>
    /// The <see cref="StartCopyBlobFromUriAsync"/> operation starts copying a blob or file from an address, such as
    /// another account with a SAS link, and returns without waiting. Azure copies in the background.
    /// </summary>
    /// <param name="sourceUri">
    /// The address of the source. It has to be public, or carry a SAS link that allows reading.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the copy ID. Follow progress with <see cref="GetBlobDetailsAsync"/>, in
    /// <see cref="BlobDetails.CopyStatus"/>.
    /// </returns>
    /// <remarks>
    /// An existing blob is replaced. An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It
    /// carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> StartCopyBlobFromUriAsync(Uri sourceUri, string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AbortBlobCopyAsync"/> operation stops a copy that is still pending and leaves an empty blob
    /// behind.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="copyId">
    /// The copy ID returned by <see cref="StartCopyBlobFromUriAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task AbortBlobCopyAsync(string containerName, string blobName, string copyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CopyBlobFromUriAsync"/> operation copies a blob of up to 256 MiB from an address and returns
    /// once it is copied.
    /// </summary>
    /// <param name="sourceUri">
    /// The address of the source. It has to be public, or carry a SAS link that allows reading.
    /// </param>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An existing blob is replaced. For larger blobs, use <see cref="StartCopyBlobFromUriAsync"/>. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CopyBlobFromUriAsync(Uri sourceUri, string containerName, string blobName, CancellationToken cancellationToken = default);

    // Block blobs

    /// <summary>
    /// The <see cref="StageBlockAsync"/> operation uploads one block of a block blob without making it part of the
    /// blob yet. Commit the blocks with <see cref="CommitBlockListAsync"/>.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="blockId">
    /// A name for the block, such as <c>block-00001</c>. All blocks of a blob need names of the same length, up to
    /// 64 characters. It is encoded for you.
    /// </param>
    /// <param name="content">
    /// The data of the block, up to 4,000 MiB, read from its current position. The stream is left open.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Blocks that are not committed within a week are discarded. A blob has at most 50,000 blocks. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task StageBlockAsync(string containerName, string blobName, string blockId, Stream content, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CommitBlockListAsync"/> operation makes a block blob out of staged or already committed
    /// blocks, in the given order. Blocks left out are discarded.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="blockIds">
    /// The names of the blocks, in order, as given to <see cref="StageBlockAsync"/>.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobUploadResult"/> with the ETag of the stored blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobUploadResult> CommitBlockListAsync(string containerName, string blobName, IEnumerable<string> blockIds, string? contentType = null, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetBlockListAsync"/> operation returns the committed and the staged blocks of a block blob.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobBlockList"/> with the names and sizes of the blocks.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobBlockList> GetBlockListAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenWriteBlobAsync"/> operation opens a stream that writes a block blob as you go, for
    /// content you produce piece by piece. The blob is replaced when the stream is disposed.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> to write to. Dispose it to commit the blob.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream> OpenWriteBlobAsync(string containerName, string blobName, string? contentType = null, string? leaseId = null, CancellationToken cancellationToken = default);

    // Append blobs

    /// <summary>
    /// The <see cref="CreateAppendBlobAsync"/> operation creates an empty append blob, for data that only grows,
    /// such as logs.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>application/pdf</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a blob that is already there. The default is <c>false</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the blob was created; <c>false</c> if it already existed and
    /// <paramref name="overwrite"/> is <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateAppendBlobAsync(string containerName, string blobName, string? contentType = null, bool overwrite = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AppendBlockAsync"/> operation adds data to the end of an append blob.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The data to add, up to 100 MiB, read from its current position. The stream is left open.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobAppendResult"/> with the offset the data was written at.
    /// </returns>
    /// <remarks>
    /// An append blob has at most 50,000 blocks. An <see cref="AzureStorageException"/> will be thrown if a failure
    /// occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobAppendResult> AppendBlockAsync(string containerName, string blobName, Stream content, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SealAppendBlobAsync"/> operation makes an append blob read-only. Nothing more can be added.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SealAppendBlobAsync(string containerName, string blobName, string? leaseId = null, CancellationToken cancellationToken = default);

    // Page blobs

    /// <summary>
    /// The <see cref="CreatePageBlobAsync"/> operation creates an empty page blob, for random reads and writes,
    /// such as virtual disks.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="size">
    /// The size in bytes: a multiple of 512, up to 8 TiB.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a blob that is already there. The default is <c>false</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the blob was created; <c>false</c> if it already existed and
    /// <paramref name="overwrite"/> is <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="size"/> is negative or not a multiple of 512.
    /// </exception>
    Task<bool> CreatePageBlobAsync(string containerName, string blobName, long size, bool overwrite = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadPagesAsync"/> operation writes pages of a page blob.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="offset">
    /// Where to write, in bytes. A multiple of 512.
    /// </param>
    /// <param name="content">
    /// The data, a multiple of 512 bytes and at most 4 MiB, read from its current position. The stream is left
    /// open.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative or not a multiple of 512.
    /// </exception>
    Task UploadPagesAsync(string containerName, string blobName, long offset, Stream content, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ClearPagesAsync"/> operation clears pages of a page blob, so they read as zeros and no longer
    /// count toward the storage used.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="offset">
    /// Where the range starts, in bytes. A multiple of 512.
    /// </param>
    /// <param name="length">
    /// How many bytes the range covers. A multiple of 512.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> or <paramref name="length"/> is negative or not a multiple of 512.
    /// </exception>
    Task ClearPagesAsync(string containerName, string blobName, long offset, long length, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetPageRangesAsync"/> operation returns the ranges of a page blob that hold data, or that
    /// changed since a snapshot.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="previousSnapshot">
    /// Optional. A snapshot of the blob. When it is set, only the ranges changed since that snapshot are returned.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="BlobPageRange"/>, in order.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<BlobPageRange>> GetPageRangesAsync(string containerName, string blobName, string? previousSnapshot = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ResizePageBlobAsync"/> operation changes the size of a page blob. Pages beyond a smaller size
    /// are lost.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="size">
    /// The new size in bytes: a multiple of 512, up to 8 TiB.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The ID of the blob's active lease. While a blob is leased, Azure rejects writes that do not carry
    /// it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="size"/> is negative or not a multiple of 512.
    /// </exception>
    Task ResizePageBlobAsync(string containerName, string blobName, long size, string? leaseId = null, CancellationToken cancellationToken = default);

    // Leases

    /// <summary>
    /// The <see cref="AcquireBlobLeaseAsync"/> operation leases a blob, so that only the holder of the lease ID can
    /// write to or delete it. Use it as a lock between processes.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="leaseDuration">
    /// How long the lease lasts: 15 to 60 seconds. <c>null</c>, the default, leases it until it is released or
    /// broken.
    /// </param>
    /// <param name="proposedLeaseId">
    /// Optional. The ID to give the lease, in GUID format. Azure creates one when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the lease ID.
    /// </returns>
    /// <remarks>
    /// Azure answers 409 <c>LeaseAlreadyPresent</c> while someone else holds a lease. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="leaseDuration"/> is outside 15 to 60 seconds.
    /// </exception>
    Task<string> AcquireBlobLeaseAsync(string containerName, string blobName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewBlobLeaseAsync"/> operation restarts the duration of a blob's lease. A lease can be
    /// renewed after it expired, as long as nobody else leased the blob since.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// The ID of the lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenewBlobLeaseAsync(string containerName, string blobName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ChangeBlobLeaseAsync"/> operation changes the ID of a blob's active lease, to hand the lease
    /// to another holder.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// The current ID of the lease.
    /// </param>
    /// <param name="newLeaseId">
    /// The new ID of the lease, in GUID format.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ChangeBlobLeaseAsync(string containerName, string blobName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseBlobLeaseAsync"/> operation ends a blob's lease at once, so anyone can lease the blob
    /// again.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// The ID of the lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ReleaseBlobLeaseAsync(string containerName, string blobName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BreakBlobLeaseAsync"/> operation ends a blob's lease without its ID, for example when its
    /// holder stopped. Nobody can take a new lease until the lease has ended.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="breakPeriod">
    /// Optional. How long the lease may run on before it ends: 0 to 60 seconds. <c>null</c> lets a fixed-length
    /// lease run out and ends an infinite one at once.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TimeSpan"/> with how long until the lease ends.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="breakPeriod"/> is outside 0 to 60 seconds.
    /// </exception>
    Task<TimeSpan> BreakBlobLeaseAsync(string containerName, string blobName, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AcquireContainerLeaseAsync"/> operation leases a container, so that only the holder of the
    /// lease ID can delete it.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="leaseDuration">
    /// How long the lease lasts: 15 to 60 seconds. <c>null</c>, the default, leases it until it is released or
    /// broken.
    /// </param>
    /// <param name="proposedLeaseId">
    /// Optional. The ID to give the lease, in GUID format. Azure creates one when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the lease ID.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="leaseDuration"/> is outside 15 to 60 seconds.
    /// </exception>
    Task<string> AcquireContainerLeaseAsync(string containerName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewContainerLeaseAsync"/> operation restarts the duration of a container's lease.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="leaseId">
    /// The ID of the lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenewContainerLeaseAsync(string containerName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ChangeContainerLeaseAsync"/> operation changes the ID of a container's active lease.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="leaseId">
    /// The current ID of the lease.
    /// </param>
    /// <param name="newLeaseId">
    /// The new ID of the lease, in GUID format.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ChangeContainerLeaseAsync(string containerName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseContainerLeaseAsync"/> operation ends a container's lease at once.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="leaseId">
    /// The ID of the lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ReleaseContainerLeaseAsync(string containerName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BreakContainerLeaseAsync"/> operation ends a container's lease without its ID.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="breakPeriod">
    /// Optional. How long the lease may run on before it ends: 0 to 60 seconds. <c>null</c> lets a fixed-length
    /// lease run out and ends an infinite one at once.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TimeSpan"/> with how long until the lease ends.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="breakPeriod"/> is outside 0 to 60 seconds.
    /// </exception>
    Task<TimeSpan> BreakContainerLeaseAsync(string containerName, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default);

    // Container access and soft delete

    /// <summary>
    /// The <see cref="GetContainerAccessPolicyAsync"/> operation returns the public access level of a container and
    /// its stored access policies.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobContainerAccessPolicy"/> with the access level and the policies.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<BlobContainerAccessPolicy> GetContainerAccessPolicyAsync(string containerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetContainerAccessPolicyAsync"/> operation replaces the stored access policies of a container
    /// and sets its public access level. SAS links that name a stored policy can be revoked by removing it.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="policies">
    /// Up to 5 stored access policies. An empty list removes them all.
    /// </param>
    /// <param name="publicAccess">
    /// Who can read without signing in. The default, None, keeps the container private. Public access also has to
    /// be allowed on the account.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetContainerAccessPolicyAsync(string containerName, IEnumerable<BlobSignedIdentifier> policies, PublicAccessType publicAccess = PublicAccessType.None, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedContainersAsync"/> operation returns an async sequence of the soft-deleted
    /// containers that can still be restored. Use <c>await foreach</c>. Errors are thrown while you read, not when
    /// you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="BlobDeletedContainer"/>, fetched from Azure page by page
    /// as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    IAsyncEnumerable<BlobDeletedContainer> GetDeletedContainersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UndeleteContainerAsync"/> operation restores a soft-deleted container with all its blobs.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="versionId">
    /// The version of the deleted container, from <see cref="BlobDeletedContainer.VersionId"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Azure answers 409 <c>ContainerAlreadyExists</c> when a container with the name exists again. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UndeleteContainerAsync(string containerName, string versionId, CancellationToken cancellationToken = default);

    // Account

    /// <summary>
    /// The <see cref="GetServicePropertiesAsync"/> operation returns the Blob service settings of the account: CORS
    /// rules, logging, metrics, the static website and soft delete.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobServiceProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    Task<BlobServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetServicePropertiesAsync"/> operation changes the Blob service settings of the account.
    /// Settings left <c>null</c> are kept as they are.
    /// </summary>
    /// <param name="properties">
    /// The settings to change.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="properties"/> is <c>null</c>.
    /// </exception>
    Task SetServicePropertiesAsync(BlobServiceProperties properties, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetAccountDetailsAsync"/> operation returns the kind and SKU of the storage account, and
    /// whether it has a hierarchical namespace.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="BlobAccountDetails"/> for the account.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    Task<BlobAccountDetails> GetAccountDetailsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GenerateAccountSasUri"/> operation creates an address of the Blob service with an account
    /// shared access signature, which can reach every container in the account.
    /// </summary>
    /// <param name="expiresIn">
    /// How long the link works, from now.
    /// </param>
    /// <param name="permissions">
    /// What the holder of the link may do.
    /// </param>
    /// <param name="resourceTypes">
    /// Whether the link works on the service, containers, blobs or a mix.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the Blob service with the signature.
    /// </returns>
    /// <remarks>
    /// Prefer links for one container or blob, which grant less. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is zero or negative.
    /// </exception>
    Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes);

    /// <summary>
    /// The <see cref="GenerateBlobUserDelegationSasUriAsync"/> operation creates an address of a blob with a user
    /// delegation SAS, signed with a Microsoft Entra ID sign-in instead of the account key.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, from now.
    /// </param>
    /// <param name="permissions">
    /// What the holder of the link may do. The default is read only.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the blob with the signature.
    /// </returns>
    /// <remarks>
    /// Microsoft recommends it over account-key links. It needs a client that signs in with an identity, and the
    /// <c>Microsoft.Storage/storageAccounts/blobServices/generateUserDelegationKey</c> permission. A link lasts up
    /// to 7 days. An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP
    /// status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is zero, negative or longer than 7 days.
    /// </exception>
    Task<Uri> GenerateBlobUserDelegationSasUriAsync(string containerName, string blobName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GenerateContainerUserDelegationSasUriAsync"/> operation creates an address of a container
    /// with a user delegation SAS, signed with a Microsoft Entra ID sign-in instead of the account key.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, from now.
    /// </param>
    /// <param name="permissions">
    /// What the holder of the link may do. The default is read only.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> with the address of the container with the signature.
    /// </returns>
    /// <remarks>
    /// It needs a client that signs in with an identity. A link lasts up to 7 days. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is zero, negative or longer than 7 days.
    /// </exception>
    Task<Uri> GenerateContainerUserDelegationSasUriAsync(string containerName, TimeSpan expiresIn, BlobAccessPermissions permissions = BlobAccessPermissions.Read, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueryBlobAsync"/> operation runs a SQL query on a CSV or JSON blob in Azure and returns only
    /// the matching data.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="blobName">
    /// The name of the blob, including any virtual folders, such as <c>reports/2026/summary.pdf</c>.
    /// </param>
    /// <param name="query">
    /// The query, such as <c>SELECT * FROM BlobStorage WHERE Region = 'EU'</c>.
    /// </param>
    /// <param name="options">
    /// Optional. The input and output formats and the error handler. The default reads and writes CSV.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the result. Dispose it when you are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty, white space or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream> QueryBlobAsync(string containerName, string blobName, string query, BlobQueryOptions? options = null, CancellationToken cancellationToken = default);
}
