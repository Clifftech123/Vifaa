namespace Vifaa.Files;

/// <summary>
/// Works with Azure Files: shares and their snapshots, directories, files and their ranges, leases, open handles,
/// copies, access policies and shared access signatures.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa(...).AddFileStorage()</c> and inject this interface.</para>
/// <para>Paths are relative to the share and use <c>/</c>. A path cannot start or end with a slash, and no part of it can end with a dot.</para>
/// <para>See <see href="https://learn.microsoft.com/azure/storage/files/storage-files-introduction">Introduction to Azure Files</see>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/files.md">the Vifaa Files guide</see>.</para>
/// </remarks>
public interface IFileStorageClient {
    /// <summary>
    /// The <see cref="GetSharesAsync"/> operation returns an async sequence of the names of the file shares in
    /// the storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the share names.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    IAsyncEnumerable<string> GetSharesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateShareIfNotExistsAsync"/> operation creates a file share, if it does not already
    /// exist.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the share was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateShareIfNotExistsAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteShareAsync"/> operation deletes a file share and everything in it, if the share
    /// exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="includeSnapshots">
    /// Optional. <c>true</c> to delete the snapshots of the share too. A share with snapshots cannot be deleted otherwise.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the share was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteShareAsync(string shareName, bool includeSnapshots = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ShareExistsAsync"/> operation checks whether a file share exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the share exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> ShareExistsAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetShareQuotaAsync"/> operation sets the most data a file share can hold.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="quotaInGigabytes">
    /// The limit, from 1 to 102400 GiB.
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
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="quotaInGigabytes"/> is not between 1 and 102400.
    /// </exception>
    Task SetShareQuotaAsync(string shareName, int quotaInGigabytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateDirectoryIfNotExistsAsync"/> operation creates a directory, and any directory above
    /// it that is missing.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was created; <c>false</c> if it already
    /// existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateDirectoryIfNotExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteDirectoryAsync"/> operation deletes an empty directory, if it exists. Azure refuses
    /// to delete a directory that still has something in it.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteDirectoryAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DirectoryExistsAsync"/> operation checks whether a directory exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DirectoryExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFilesAndDirectoriesAsync"/> operation returns an async sequence of the files and
    /// directories directly inside one directory.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. The directory to read. The top of the share is read when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="FileStorageItem"/> values, fetched page by page as
    /// you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<FileStorageItem> GetFilesAndDirectoriesAsync(string shareName, string? directoryPath = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, Stream, bool, string, CancellationToken)"/> operation uploads a file from a stream. Missing directories in the
    /// path are created. The content is written in place, so when a file is replaced and the upload fails, the
    /// old content is already gone.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The content, read from its current position. The stream must be able to report its length.
    /// </param>
    /// <param name="overwrite">
    /// Replace an existing file. The default is <c>true</c>. When <c>false</c>, the check and the upload are
    /// separate requests, so another writer can create the file in between.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileUploadResult"/> with the ETag of the stored file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileUploadResult> UploadFileAsync(string shareName, string filePath, Stream content, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, byte[], bool, string, CancellationToken)"/> operation uploads a file from a byte array. Missing directories in the
    /// path are created. The content is written in place, so when a file is replaced and the upload fails, the
    /// old content is already gone.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The content of the file.
    /// </param>
    /// <param name="overwrite">
    /// Replace an existing file. The default is <c>true</c>. When <c>false</c>, the check and the upload are
    /// separate requests, so another writer can create the file in between.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileUploadResult"/> with the ETag of the stored file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileUploadResult> UploadFileAsync(string shareName, string filePath, byte[] content, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenReadFileAsync"/> operation opens a file for reading, without loading it into memory.
    /// Reading the stream sends more requests. A failure then, or a file that changes while you read, throws the same
    /// <see cref="AzureStorageException"/>.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if the file does not exist. Dispose it when you
    /// are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream?> OpenReadFileAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DownloadFileAsBytesAsync"/> operation downloads a whole file into memory.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="byte"/> array of the content, or <c>null</c> if the file does not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<byte[]?> DownloadFileAsBytesAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="FileExistsAsync"/> operation checks whether a file exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> FileExistsAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFileDetailsAsync"/> operation reads the properties and metadata of a file. It throws
    /// if the file does not exist.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileStorageDetails"/> for the file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileStorageDetails> GetFileDetailsAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFileMetadataAsync"/> operation reads the metadata of a file.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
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
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IDictionary<string, string>> GetFileMetadataAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetFileMetadataAsync"/> operation replaces the metadata of a file.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="metadata">
    /// The new name and value pairs. They replace all of the old ones.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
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
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetFileMetadataAsync(string shareName, string filePath, IDictionary<string, string> metadata, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CopyFileAsync"/> operation copies a file within the storage account, and waits until
    /// Azure has finished. Missing directories at the destination are created, and an existing file is
    /// replaced.
    /// </summary>
    /// <param name="sourceShareName">
    /// The share that holds the file.
    /// </param>
    /// <param name="sourceFilePath">
    /// The path of the file to copy.
    /// </param>
    /// <param name="destinationShareName">
    /// The share to copy to. It must exist.
    /// </param>
    /// <param name="destinationFilePath">
    /// The path of the copy.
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
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CopyFileAsync(string sourceShareName, string sourceFilePath, string destinationShareName, string destinationFilePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteFileAsync"/> operation deletes a file, if it exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteFileAsync(string shareName, string filePath, string? leaseId = null, CancellationToken cancellationToken = default);

    // Share settings

    /// <summary>
    /// The <see cref="GetShareDetailsAsync"/> operation returns the quota, tier, provisioned performance, lease
    /// state and metadata of a share.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileShareDetails"/> for the share.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileShareDetails> GetShareDetailsAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetShareMetadataAsync"/> operation replaces the metadata of a share.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata; pass an empty dictionary to clear it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetShareMetadataAsync(string shareName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetShareAccessTierAsync"/> operation moves a standard share to another access tier:
    /// <c>TransactionOptimized</c>, <c>Hot</c> or <c>Cool</c>.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="accessTier">
    /// The new tier, such as <see cref="ShareAccessTier.Cool"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Azure moves the data in the background, and allows one change of tier a day. Premium shares have no tier. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetShareAccessTierAsync(string shareName, ShareAccessTier accessTier, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetShareUsageAsync"/> operation returns roughly how much data a share holds.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="long"/> with the bytes used. Azure updates it with some delay.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<long> GetShareUsageAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetShareAccessPolicyAsync"/> operation returns the stored access policies of a share, which
    /// shared access signatures can refer to.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="ShareSignedIdentifier"/>, one for each policy.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<ShareSignedIdentifier>> GetShareAccessPolicyAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetShareAccessPolicyAsync"/> operation replaces the stored access policies of a share.
    /// Changing or removing a policy changes or revokes every signature made from it.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="policies">
    /// Up to 5 policies, each with an id and its permissions and times. An empty list removes them all.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// A new policy can take up to 30 seconds to apply. An <see cref="AzureStorageException"/> will be thrown if a
    /// failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetShareAccessPolicyAsync(string shareName, IEnumerable<ShareSignedIdentifier> policies, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateFilePermissionAsync"/> operation stores a Windows security descriptor at the share
    /// level, so that many files and directories can use it by key.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="permission">
    /// The security descriptor in SDDL, such as <c>O:BAG:SYD:(A;;FA;;;BA)</c>. At most 8 KiB.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the key of the stored permission.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> CreateFilePermissionAsync(string shareName, string permission, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFilePermissionAsync"/> operation returns a security descriptor stored in a share.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="permissionKey">
    /// The key that <see cref="CreateFilePermissionAsync"/> returned, or that a file or directory reports.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the security descriptor in SDDL.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> GetFilePermissionAsync(string shareName, string permissionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedSharesAsync"/> operation returns an async sequence of the deleted shares that soft
    /// delete still keeps. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="FileDeletedShare"/>, fetched from Azure page by page as
    /// you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    IAsyncEnumerable<FileDeletedShare> GetDeletedSharesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UndeleteShareAsync"/> operation restores a deleted share, with its content, while soft delete
    /// still keeps it.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="versionId">
    /// The version of the deleted share, from <see cref="GetDeletedSharesAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Azure answers 409 <c>ShareAlreadyExists</c> when a share with the name exists again. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UndeleteShareAsync(string shareName, string versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetServicePropertiesAsync"/> operation returns the File service settings of the account:
    /// metrics, CORS rules, soft delete and SMB settings.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="ShareServiceProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    Task<ShareServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetServicePropertiesAsync"/> operation replaces the File service settings of the account.
    /// Read them with <see cref="GetServicePropertiesAsync"/>, change them, then pass them here.
    /// </summary>
    /// <param name="properties">
    /// The settings. A setting left <c>null</c> keeps its current value.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetServicePropertiesAsync(ShareServiceProperties properties, CancellationToken cancellationToken = default);

    // Snapshots

    /// <summary>
    /// The <see cref="CreateShareSnapshotAsync"/> operation takes a read-only snapshot of a whole share, to restore
    /// files from later.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> that identifies the snapshot, such as <c>2026-01-01T10:00:00.0000000Z</c>.
    /// </returns>
    /// <remarks>
    /// A share has at most 200 snapshots. An <see cref="AzureStorageException"/> will be thrown if a failure
    /// occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> CreateShareSnapshotAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetShareSnapshotsAsync"/> operation returns an async sequence of the snapshots of a share.
    /// Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of snapshot identifiers, fetched from Azure page by page as you read
    /// them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<string> GetShareSnapshotsAsync(string shareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteShareSnapshotAsync"/> operation deletes one snapshot of a share, if it exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="snapshot">
    /// The snapshot, as <see cref="CreateShareSnapshotAsync"/> returned it.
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
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteShareSnapshotAsync(string shareName, string snapshot, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenReadFileSnapshotAsync"/> operation opens a file as it was in a snapshot of its share, to
    /// read it or restore it.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="snapshot">
    /// The snapshot, as <see cref="CreateShareSnapshotAsync"/> returned it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> that reads the file from Azure as you read it, or <c>null</c> if the file was not in
    /// the snapshot. Dispose it when done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream?> OpenReadFileSnapshotAsync(string shareName, string filePath, string snapshot, CancellationToken cancellationToken = default);

    // Directories

    /// <summary>
    /// The <see cref="GetDirectoryDetailsAsync"/> operation returns the properties and metadata of a directory.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileDirectoryDetails"/> for the directory.
    /// </returns>
    /// <remarks>
    /// Azure answers 404 <c>ResourceNotFound</c> when there is no such directory. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileDirectoryDetails> GetDirectoryDetailsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetDirectoryMetadataAsync"/> operation replaces the metadata of a directory.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata; pass an empty dictionary to clear it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetDirectoryMetadataAsync(string shareName, string directoryPath, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenameDirectoryAsync"/> operation renames or moves a directory, with everything in it, inside
    /// its share. Nothing is copied.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="newDirectoryPath">
    /// The new path inside the same share. Its parent directory must exist.
    /// </param>
    /// <param name="overwrite">
    /// Optional. <c>true</c> to replace a directory that exists at the new path. The default is <c>false</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenameDirectoryAsync(string shareName, string directoryPath, string newDirectoryPath, bool overwrite = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenameFileAsync"/> operation renames or moves a file inside its share. Nothing is copied.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="newFilePath">
    /// The new path inside the same share. Its directory must exist.
    /// </param>
    /// <param name="overwrite">
    /// Optional. <c>true</c> to replace a file that exists at the new path. The default is <c>false</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenameFileAsync(string shareName, string filePath, string newFilePath, bool overwrite = false, string? leaseId = null, CancellationToken cancellationToken = default);

    // Ranges and writing in place

    /// <summary>
    /// The <see cref="CreateFileAsync"/> operation creates an empty file of a given size, or replaces one, to write
    /// its ranges with <see cref="UploadRangeAsync"/>. Missing directories in the path are created.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="size">
    /// The size of the file in bytes, up to 4 TiB. Unwritten ranges read as zeros.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileUploadResult"/> with the ETag and time of the new file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="size"/> is negative or over 4 TiB.
    /// </exception>
    Task<FileUploadResult> CreateFileAsync(string shareName, string filePath, long size, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadRangeAsync"/> operation writes up to 4 MiB into a file that exists, at an offset,
    /// without touching the rest of the file.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="offset">
    /// Where to start writing, in bytes. The range must end inside the file: grow it first with
    /// <see cref="ResizeFileAsync"/>.
    /// </param>
    /// <param name="content">
    /// The data, from its current position. 1 byte to 4 MiB. The stream must be able to report its length.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative.
    /// </exception>
    Task UploadRangeAsync(string shareName, string filePath, long offset, Stream content, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadRangeFromUriAsync"/> operation copies up to 4 MiB from another file or blob into a
    /// file, at an offset. Azure reads the source itself.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="offset">
    /// Where to start writing in the destination, in bytes.
    /// </param>
    /// <param name="sourceUri">
    /// The address of the source file or blob, with a shared access signature unless it is public.
    /// </param>
    /// <param name="sourceOffset">
    /// Where to start reading in the source, in bytes.
    /// </param>
    /// <param name="length">
    /// How many bytes to copy: 1 byte to 4 MiB.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// An offset is negative, or <paramref name="length"/> is outside 1 byte to 4 MiB.
    /// </exception>
    Task UploadRangeFromUriAsync(string shareName, string filePath, long offset, Uri sourceUri, long sourceOffset, long length, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ClearRangeAsync"/> operation frees a range of a file, which then reads as zeros and no longer
    /// counts toward the share usage.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="offset">
    /// Where the range starts, in bytes.
    /// </param>
    /// <param name="length">
    /// How many bytes to clear.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative, or <paramref name="length"/> is not positive.
    /// </exception>
    Task ClearRangeAsync(string shareName, string filePath, long offset, long length, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFileRangesAsync"/> operation returns the ranges of a file that hold data, or the ranges
    /// that changed since a snapshot, to copy only what changed.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="previousSnapshot">
    /// Optional. A snapshot of the share. When it is set, only the ranges written or cleared since then are
    /// returned.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="FileRange"/>, in order of offset.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<FileRange>> GetFileRangesAsync(string shareName, string filePath, string? previousSnapshot = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ResizeFileAsync"/> operation grows or shrinks a file. Shrinking drops the data past the new
    /// size.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="size">
    /// The new size in bytes, up to 4 TiB.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="size"/> is negative or over 4 TiB.
    /// </exception>
    Task ResizeFileAsync(string shareName, string filePath, long size, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenWriteFileAsync"/> operation creates a file of a given size, or replaces one, and returns
    /// a stream that writes it from the start, for content produced bit by bit. Missing directories in the path are
    /// created.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="size">
    /// The size of the file in bytes, up to 4 TiB. Writing past it fails.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> that sends the data to Azure as you write. Dispose it to send the rest.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="size"/> is negative or over 4 TiB.
    /// </exception>
    Task<Stream> OpenWriteFileAsync(string shareName, string filePath, long size, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetFileHttpHeadersAsync"/> operation replaces the content headers of a file, such as its
    /// content type and cache control.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="headers">
    /// The headers. A header left <c>null</c> is cleared.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetFileHttpHeadersAsync(string shareName, string filePath, ShareFileHttpHeaders headers, string? leaseId = null, CancellationToken cancellationToken = default);

    // Copies from another address

    /// <summary>
    /// The <see cref="StartCopyFileFromUriAsync"/> operation starts copying a file or blob, of any size and from
    /// any account, into a file. Azure copies in the background. Missing directories in the path are created.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="sourceUri">
    /// The address of the source file or blob, with a shared access signature unless it is public.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the id of the copy. Watch <see cref="FileStorageDetails.CopyStatus"/> from
    /// <see cref="GetFileDetailsAsync"/> to see when it ends.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> StartCopyFileFromUriAsync(string shareName, string filePath, Uri sourceUri, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AbortFileCopyAsync"/> operation stops a copy that is still running. The destination is left
    /// as an empty file.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="copyId">
    /// The id that <see cref="StartCopyFileFromUriAsync"/> returned.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Azure answers 409 <c>NoPendingCopyOperation</c> when the copy has already ended. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task AbortFileCopyAsync(string shareName, string filePath, string copyId, string? leaseId = null, CancellationToken cancellationToken = default);

    // Leases

    /// <summary>
    /// The <see cref="AcquireFileLeaseAsync"/> operation takes a lease on a file, so that only the holder of the
    /// lease id can write or delete it. It lasts until it is released or broken.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="proposedLeaseId">
    /// Optional. The lease id to use, as a GUID string. Azure creates one when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the lease id, to pass to the writes.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> AcquireFileLeaseAsync(string shareName, string filePath, string? proposedLeaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ChangeFileLeaseAsync"/> operation changes the id of the lease on a file, to hand it to
    /// another holder.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// The id of the current lease.
    /// </param>
    /// <param name="newLeaseId">
    /// The new lease id, as a GUID string.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ChangeFileLeaseAsync(string shareName, string filePath, string leaseId, string newLeaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseFileLeaseAsync"/> operation releases the lease on a file, so that anyone can take a
    /// new one.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="leaseId">
    /// The id of the current lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ReleaseFileLeaseAsync(string shareName, string filePath, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BreakFileLeaseAsync"/> operation ends the lease on a file at once, without its id, such as
    /// when the holder is gone.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task BreakFileLeaseAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AcquireShareLeaseAsync"/> operation takes a lease on a share, so that it cannot be deleted
    /// without the lease id.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="leaseDuration">
    /// Optional. 15 to 60 seconds, or <c>null</c> for a lease that lasts until it is released.
    /// </param>
    /// <param name="proposedLeaseId">
    /// Optional. The lease id to use, as a GUID string. Azure creates one when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the lease id.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="leaseDuration"/> is outside 15 to 60 seconds.
    /// </exception>
    Task<string> AcquireShareLeaseAsync(string shareName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewShareLeaseAsync"/> operation restarts the duration of the lease on a share.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="leaseId">
    /// The id of the current lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenewShareLeaseAsync(string shareName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ChangeShareLeaseAsync"/> operation changes the id of the lease on a share.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="leaseId">
    /// The id of the current lease.
    /// </param>
    /// <param name="newLeaseId">
    /// The new lease id, as a GUID string.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ChangeShareLeaseAsync(string shareName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseShareLeaseAsync"/> operation releases the lease on a share.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="leaseId">
    /// The id of the current lease.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ReleaseShareLeaseAsync(string shareName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BreakShareLeaseAsync"/> operation ends the lease on a share without its id.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task BreakShareLeaseAsync(string shareName, CancellationToken cancellationToken = default);

    // Open handles

    /// <summary>
    /// The <see cref="GetDirectoryHandlesAsync"/> operation returns an async sequence of the handles that SMB
    /// clients have open on a directory, such as to find who holds a file open. Use <c>await foreach</c>. Errors
    /// are thrown while you read, not when you call.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. The directory. <c>null</c>, the default, means the root of the share.
    /// </param>
    /// <param name="recursive">
    /// Optional. <c>true</c> to include the handles on everything inside the directory.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="FileHandle"/>, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<FileHandle> GetDirectoryHandlesAsync(string shareName, string? directoryPath = null, bool recursive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFileHandlesAsync"/> operation returns an async sequence of the handles that SMB clients
    /// have open on a file. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="FileHandle"/>, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<FileHandle> GetFileHandlesAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseDirectoryHandlesAsync"/> operation closes the handles that SMB clients have open on a
    /// directory, such as before a migration. Clients lose unsaved changes.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. The directory. <c>null</c>, the default, means the root of the share.
    /// </param>
    /// <param name="recursive">
    /// Optional. <c>true</c> to close the handles on everything inside the directory too.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileCloseHandlesResult"/> with how many handles were closed and how many could not be.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileCloseHandlesResult> CloseDirectoryHandlesAsync(string shareName, string? directoryPath = null, bool recursive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseFileHandlesAsync"/> operation closes the handles that SMB clients have open on a file.
    /// Clients lose unsaved changes.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileCloseHandlesResult"/> with how many handles were closed and how many could not be.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileCloseHandlesResult> CloseFileHandlesAsync(string shareName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CloseHandleAsync"/> operation closes one handle, found with
    /// <see cref="GetDirectoryHandlesAsync"/> or <see cref="GetFileHandlesAsync"/>.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="handleId">
    /// The id of the handle.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileCloseHandlesResult"/> that says whether it was closed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileCloseHandlesResult> CloseHandleAsync(string shareName, string handleId, CancellationToken cancellationToken = default);

    // NFS links

    /// <summary>
    /// The <see cref="CreateHardLinkAsync"/> operation creates a second path for a file on an NFS share. Both paths
    /// then name the same data.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="linkPath">
    /// The new path. Its directory must exist.
    /// </param>
    /// <param name="targetFilePath">
    /// The path of the existing file.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Only NFS shares support links. An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It
    /// carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CreateHardLinkAsync(string shareName, string linkPath, string targetFilePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateSymbolicLinkAsync"/> operation creates a symbolic link on an NFS share: a file that
    /// points to a path.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="linkPath">
    /// The path of the link. Its directory must exist.
    /// </param>
    /// <param name="target">
    /// The path the link points to, as NFS clients will follow it. It does not need to exist.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Only NFS shares support links. An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It
    /// carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task CreateSymbolicLinkAsync(string shareName, string linkPath, string target, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetSymbolicLinkTargetAsync"/> operation returns the path that a symbolic link on an NFS share
    /// points to.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="linkPath">
    /// The path of the link.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="string"/> with the target path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A share name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<string> GetSymbolicLinkTargetAsync(string shareName, string linkPath, CancellationToken cancellationToken = default);

    // Shared access signatures

    /// <summary>
    /// The <see cref="GenerateFileSasUri"/> operation creates a link that gives access to one file, without an
    /// account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/q1.pdf</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is <see cref="FileAccessPermissions.Read"/>.
    /// <see cref="FileAccessPermissions.List"/> is for shares only.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the file with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission, or <see cref="FileAccessPermissions.List"/>, was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateFileSasUri(string shareName, string filePath, TimeSpan expiresIn, FileAccessPermissions permissions = FileAccessPermissions.Read);

    /// <summary>
    /// The <see cref="GenerateShareSasUri"/> operation creates a link that gives access to a whole share, without
    /// an account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="shareName">
    /// The name of the share.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is <see cref="FileAccessPermissions.Read"/>.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the share with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The share name is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateShareSasUri(string shareName, TimeSpan expiresIn, FileAccessPermissions permissions = FileAccessPermissions.Read);

    /// <summary>
    /// The <see cref="GenerateAccountSasUri"/> operation creates a link that gives access to the File service of
    /// the whole account, such as to every share. No request is sent.
    /// </summary>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// What the link allows, such as <see cref="AccountSasPermissions.Read"/> |
    /// <see cref="AccountSasPermissions.List"/>.
    /// </param>
    /// <param name="resourceTypes">
    /// What the link reaches: the service, shares (<see cref="AccountSasResourceTypes.Container"/>), or files and
    /// directories (<see cref="AccountSasResourceTypes.Object"/>).
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the File service with the signature.
    /// </returns>
    /// <remarks>
    /// It is the widest link there is. Prefer a share or file link when one is enough. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes);
}
