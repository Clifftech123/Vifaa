namespace Vifaa.DataLake;

/// <summary>
/// Works with Azure Data Lake Storage Gen2: file systems, directories and files, access control lists, writes in
/// parts, queries, leases, soft delete and shared access signatures.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa(...).AddDataLakeStorage()</c> and inject this interface.</para>
/// <para>The storage account must have the hierarchical namespace enabled. For other accounts, use Vifaa.Blobs.</para>
/// <para>Paths are relative to the file system, use <c>/</c> and are case-sensitive. A path cannot start or end with a slash, contain a backslash, or have an empty, <c>.</c> or <c>..</c> part.</para>
/// <para>See <see href="https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-introduction">Introduction to Azure Data Lake Storage</see>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/datalake.md">the Vifaa Data Lake guide</see>.</para>
/// </remarks>
public interface IDataLakeStorageClient {
    /// <summary>
    /// The <see cref="GetFileSystemsAsync"/> operation returns an async sequence of the names of the file
    /// systems in the storage account. A file system is the same thing as a blob container. Use <c>await
    /// foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the file system names, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    IAsyncEnumerable<string> GetFileSystemsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateFileSystemIfNotExistsAsync"/> operation creates a private file system, if it does
    /// not already exist.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file system was created; <c>false</c> if it already
    /// existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateFileSystemIfNotExistsAsync(string fileSystemName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteFileSystemAsync"/> operation deletes a file system and everything in it, if the
    /// file system exists. Azure can take a while to finish. Until then, a file system with the same name
    /// cannot be created.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file system was deleted; <c>false</c> if it did not
    /// exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteFileSystemAsync(string fileSystemName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="FileSystemExistsAsync"/> operation checks whether a file system exists.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file system exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> FileSystemExistsAsync(string fileSystemName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateDirectoryIfNotExistsAsync"/> operation creates a directory, and any directory above
    /// it that is missing. Uploading a file also creates the directories in its path, so this is only needed
    /// for an empty directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was created; <c>false</c> if the path was
    /// already taken.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> CreateDirectoryIfNotExistsAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DirectoryExistsAsync"/> operation checks whether a directory exists. A file at the path
    /// does not count.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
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
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DirectoryExistsAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteDirectoryAsync"/> operation deletes a directory and everything in it, if the
    /// directory exists. A file at the path is left alone. A large directory can take several requests, which are
    /// sent for you.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was deleted; <c>false</c> if there was no
    /// directory at the path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteDirectoryAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetPathsAsync"/> operation returns an async sequence of the files and directories in a
    /// directory. Use <c>await foreach</c>. Errors are thrown while you read, not when you call. That includes
    /// a directory that does not exist, which is not the same as an empty one.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. The directory to read, such as <c>raw/2026</c>. The top of the file system is read when this
    /// is not set.
    /// </param>
    /// <param name="recursive">
    /// Whether to include everything in the directories below. The default is <c>false</c>, which returns only
    /// what is directly inside.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="DataLakePathItem"/> values, fetched from Azure page
    /// by page as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<DataLakePathItem> GetPathsAsync(string fileSystemName, string? directoryPath = null, bool recursive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="FileExistsAsync"/> operation checks whether a file exists. A directory at the path does
    /// not count.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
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
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> FileExistsAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFileDetailsAsync"/> operation reads the properties and metadata of a file, without its
    /// content. It throws if the file does not exist or the path is a directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeFileDetails"/> for the file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeFileDetails> GetFileDetailsAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, Stream, string, bool, string, CancellationToken)"/> operation
    /// uploads the content of a stream to a file. Missing directories in the path are created. The file holds
    /// nothing until all of the content has arrived, and a failed upload is removed again, so a partial file
    /// never looks complete. When a file is replaced and the upload fails, the old content is already gone. To
    /// replace a file safely, upload under another name and then use <see cref="RenameFileAsync"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="content">
    /// The data to upload, read from its current position. The stream is left open, and does not have to know
    /// its length.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>text/csv</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already there. The default is <c>true</c>. When <c>false</c>, Azure
    /// refuses the upload if the path is taken, even if another writer took it a moment ago.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeUploadResult"/> with the ETag of the stored file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The stream cannot be read.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeUploadResult> UploadFileAsync(string fileSystemName, string filePath, Stream content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, byte[], string, bool, string, CancellationToken)"/> operation
    /// uploads an array of bytes to a file. Missing directories in the path are created. The file holds nothing
    /// until all of the content has arrived, and a failed upload is removed again, so a partial file never
    /// looks complete. When a file is replaced and the upload fails, the old content is already gone. To
    /// replace a file safely, upload under another name and then use <see cref="RenameFileAsync"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="content">
    /// The bytes to upload.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>text/csv</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already there. The default is <c>true</c>. When <c>false</c>, Azure
    /// refuses the upload if the path is taken, even if another writer took it a moment ago.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeUploadResult"/> with the ETag of the stored file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeUploadResult> UploadFileAsync(string fileSystemName, string filePath, byte[] content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenReadFileAsync"/> operation opens a stream for reading a file, without loading it into
    /// memory first. The stream is read forward only, straight from Azure. A failure while you read it throws
    /// the same <see cref="AzureStorageException"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> of the content, or <c>null</c> if there is no file at the path. Dispose it when
    /// you are done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream?> OpenReadFileAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DownloadFileAsBytesAsync"/> operation downloads a whole file into memory. For large
    /// files, use <see cref="OpenReadFileAsync"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="byte"/> array of the content, or <c>null</c> if there is no file at the path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<byte[]?> DownloadFileAsBytesAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenameFileAsync"/> operation gives a file a new path in the same file system, in one
    /// step. Nothing is copied. Missing directories in the new path are created. It throws if the path is a
    /// directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="newFilePath">
    /// The new path of the file. It cannot contain a question mark.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already at the new path. The default is <c>false</c>, so the operation
    /// fails if the path is taken.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the file has its new path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The new path is the same as the current path.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenameFileAsync(string fileSystemName, string filePath, string newFilePath, bool overwrite = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="MoveFileAsync"/> operation moves a file to another file system in the same storage
    /// account, in one step. Nothing is copied. Missing directories at the destination are created. It throws if
    /// the path is a directory.
    /// </summary>
    /// <param name="sourceFileSystemName">
    /// The file system that holds the file.
    /// </param>
    /// <param name="sourceFilePath">
    /// The path of the file to move.
    /// </param>
    /// <param name="destinationFileSystemName">
    /// The file system to move to. It must exist.
    /// </param>
    /// <param name="destinationFilePath">
    /// The path of the file after the move. It cannot contain a question mark.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already at the new path. The default is <c>false</c>, so the operation
    /// fails if the path is taken.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the file is moved.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The destination is the same as the source.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task MoveFileAsync(string sourceFileSystemName, string sourceFilePath, string destinationFileSystemName, string destinationFilePath, bool overwrite = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenameDirectoryAsync"/> operation gives a directory, with everything in it, a new path in
    /// the same file system. It is one atomic step, however much the directory holds: readers see all of it at
    /// the old path or all of it at the new one. Missing directories in the new path are created. The operation
    /// fails if the new path is taken, or if there is a file at the current path.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="newDirectoryPath">
    /// The new path of the directory. It cannot contain a question mark.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the directory has its new path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The new path is the same as the current path.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenameDirectoryAsync(string fileSystemName, string directoryPath, string newDirectoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="MoveDirectoryAsync"/> operation moves a directory, with everything in it, to another file
    /// system in the same storage account. It is one atomic step, however much the directory holds. Missing
    /// directories at the destination are created. The operation fails if the destination path is taken, or if there is a
    /// file at the source path.
    /// </summary>
    /// <param name="sourceFileSystemName">
    /// The file system that holds the directory.
    /// </param>
    /// <param name="sourceDirectoryPath">
    /// The path of the directory to move.
    /// </param>
    /// <param name="destinationFileSystemName">
    /// The file system to move to. It must exist.
    /// </param>
    /// <param name="destinationDirectoryPath">
    /// The path of the directory after the move. It cannot contain a question mark.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the directory is moved.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The destination is the same as the source.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task MoveDirectoryAsync(string sourceFileSystemName, string sourceDirectoryPath, string destinationFileSystemName, string destinationDirectoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteFileAsync"/> operation deletes a file, if it exists. A directory
    /// at the path is left alone.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file was deleted; <c>false</c> if there was no file
    /// at the path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteFileAsync(string fileSystemName, string filePath, string? leaseId = null, CancellationToken cancellationToken = default);

    // File system settings

    /// <summary>
    /// The <see cref="GetFileSystemDetailsAsync"/> operation returns the public access, lease state, retention and
    /// metadata of a file system.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeFileSystemDetails"/> for the file system.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeFileSystemDetails> GetFileSystemDetailsAsync(string fileSystemName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetFileSystemMetadataAsync"/> operation replaces the metadata of a file system.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetFileSystemMetadataAsync(string fileSystemName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetFileSystemAccessPolicyAsync"/> operation returns the public access level and stored access
    /// policies of a file system.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileSystemAccessPolicy"/> with the public access level and the policies.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<FileSystemAccessPolicy> GetFileSystemAccessPolicyAsync(string fileSystemName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetFileSystemAccessPolicyAsync"/> operation replaces the stored access policies and the
    /// public access level of a file system. Changing or removing a policy changes or revokes every signature made
    /// from it.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="policies">
    /// Up to 5 policies, each with an id and its permissions and times. An empty list removes them all.
    /// </param>
    /// <param name="publicAccess">
    /// Optional. Who can read without signing in. The default, <see cref="PublicAccessType.None"/>, keeps
    /// everything private.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Public access only works when the account allows it, and it bypasses access control lists. A new policy can
    /// take up to 30 seconds to apply. An <see cref="AzureStorageException"/> will be thrown if a failure occurs.
    /// It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetFileSystemAccessPolicyAsync(string fileSystemName, IEnumerable<DataLakeSignedIdentifier> policies, PublicAccessType publicAccess = PublicAccessType.None, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedFileSystemsAsync"/> operation returns an async sequence of the deleted file systems
    /// that soft delete still keeps. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="DataLakeDeletedFileSystem"/>, fetched from Azure page by
    /// page as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    IAsyncEnumerable<DataLakeDeletedFileSystem> GetDeletedFileSystemsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UndeleteFileSystemAsync"/> operation restores a deleted file system, with its content, while
    /// soft delete still keeps it.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="versionId">
    /// The version of the deleted file system, from <see cref="GetDeletedFileSystemsAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UndeleteFileSystemAsync(string fileSystemName, string versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetDeletedPathsAsync"/> operation returns an async sequence of the deleted files and
    /// directories that soft delete still keeps. Use <c>await foreach</c>. Errors are thrown while you read, not
    /// when you call.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. Only paths under this directory. <c>null</c>, the default, lists the whole file system.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="DataLakeDeletedPath"/>, fetched from Azure page by page
    /// as you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<DataLakeDeletedPath> GetDeletedPathsAsync(string fileSystemName, string? directoryPath = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UndeletePathAsync"/> operation restores a deleted file or directory, while soft delete still
    /// keeps it.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="deletionId">
    /// The id of the deletion, from <see cref="GetDeletedPathsAsync"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Azure answers 409 when something exists at the path again. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UndeletePathAsync(string fileSystemName, string path, string deletionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetServicePropertiesAsync"/> operation returns the service settings of the account: logging,
    /// metrics, CORS rules, soft delete and static website.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeServiceProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    Task<DataLakeServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetServicePropertiesAsync"/> operation replaces the service settings of the account. Read
    /// them with <see cref="GetServicePropertiesAsync"/>, change them, then pass them here.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetServicePropertiesAsync(DataLakeServiceProperties properties, CancellationToken cancellationToken = default);

    // Access control

    /// <summary>
    /// The <see cref="GetAccessControlAsync"/> operation returns the owner, group, POSIX permissions and access
    /// control list of a file or directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="userPrincipalName">
    /// Optional. <c>true</c> to show users as sign-in names rather than object ids. Groups stay as object ids.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="PathAccessControl"/> with the owner, group, permissions and entries.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<PathAccessControl> GetAccessControlAsync(string fileSystemName, string path, bool userPrincipalName = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetAccessControlListAsync"/> operation replaces the access control list of one file or
    /// directory. Paths inside a directory keep theirs.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="accessControlList">
    /// The whole list: the entries for the owner, group and others, and any named users and groups and default
    /// entries.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Only the owner or a user with the Storage Blob Data Owner role can change it. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetAccessControlListAsync(string fileSystemName, string path, IList<PathAccessControlItem> accessControlList, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetPermissionsAsync"/> operation sets the POSIX permissions of a file or directory for its
    /// owner, group and others.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="permissions">
    /// Symbolic, such as <c>rwxr-x---</c>, or octal, such as <c>0750</c>. A trailing <c>+t</c> or leading <c>1
    ///</c> sets the sticky bit.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetPermissionsAsync(string fileSystemName, string path, string permissions, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetOwnerAsync"/> operation changes the owner or owning group of a file or directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="owner">
    /// The new owner, as a Microsoft Entra object id, or <c>null</c> to keep it.
    /// </param>
    /// <param name="group">
    /// Optional. The new group, as a Microsoft Entra object id, or <c>null</c> to keep it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Only a user with the Storage Blob Data Owner role can change the owner. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetOwnerAsync(string fileSystemName, string path, string? owner, string? group = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetAccessControlRecursiveAsync"/> operation replaces the access control list of a directory
    /// and everything inside it.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The directory, or a file.
    /// </param>
    /// <param name="accessControlList">
    /// The whole list to give every path.
    /// </param>
    /// <param name="continueOnFailure">
    /// Optional. <c>true</c> to go on past paths that cannot be changed and report them; <c>false</c>, the
    /// default, stops at the first one.
    /// </param>
    /// <param name="continuationToken">
    /// Optional. The token a change that stopped early returned, to continue from there.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeAccessControlChangeResult"/> with how many directories and files changed, the failures,
    /// and a token when it stopped early.
    /// </returns>
    /// <remarks>
    /// Azure changes the paths in batches, so a failure part way leaves the earlier batches changed. Only the owner
    /// or a user with the Storage Blob Data Owner role can change access control. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeAccessControlChangeResult> SetAccessControlRecursiveAsync(string fileSystemName, string path, IList<PathAccessControlItem> accessControlList, bool continueOnFailure = false, string? continuationToken = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateAccessControlRecursiveAsync"/> operation adds or changes entries in the access control
    /// lists of a directory and everything inside it, keeping the other entries, such as to give a new group
    /// access.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The directory, or a file.
    /// </param>
    /// <param name="accessControlList">
    /// The entries to add or change.
    /// </param>
    /// <param name="continueOnFailure">
    /// Optional. <c>true</c> to go on past paths that cannot be changed and report them; <c>false</c>, the
    /// default, stops at the first one.
    /// </param>
    /// <param name="continuationToken">
    /// Optional. The token a change that stopped early returned, to continue from there.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeAccessControlChangeResult"/> with how many directories and files changed, the failures,
    /// and a token when it stopped early.
    /// </returns>
    /// <remarks>
    /// Azure changes the paths in batches, so a failure part way leaves the earlier batches changed. Only the owner
    /// or a user with the Storage Blob Data Owner role can change access control. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeAccessControlChangeResult> UpdateAccessControlRecursiveAsync(string fileSystemName, string path, IList<PathAccessControlItem> accessControlList, bool continueOnFailure = false, string? continuationToken = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveAccessControlRecursiveAsync"/> operation removes entries from the access control lists
    /// of a directory and everything inside it, such as to take access away from a user.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The directory, or a file.
    /// </param>
    /// <param name="accessControlList">
    /// The entries to remove, such as <c>RemovePathAccessControlItem.ParseAccessControlList("user:&lt;object
    /// id&gt;")</c>.
    /// </param>
    /// <param name="continueOnFailure">
    /// Optional. <c>true</c> to go on past paths that cannot be changed and report them; <c>false</c>, the
    /// default, stops at the first one.
    /// </param>
    /// <param name="continuationToken">
    /// Optional. The token a change that stopped early returned, to continue from there.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeAccessControlChangeResult"/> with how many directories and files changed, the failures,
    /// and a token when it stopped early.
    /// </returns>
    /// <remarks>
    /// Azure changes the paths in batches, so a failure part way leaves the earlier batches changed. Only the owner
    /// or a user with the Storage Blob Data Owner role can change access control. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeAccessControlChangeResult> RemoveAccessControlRecursiveAsync(string fileSystemName, string path, IList<RemovePathAccessControlItem> accessControlList, bool continueOnFailure = false, string? continuationToken = null, CancellationToken cancellationToken = default);

    // Properties, metadata and tags

    /// <summary>
    /// The <see cref="GetDirectoryDetailsAsync"/> operation returns the owner, permissions, times and metadata of a
    /// directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeDirectoryDetails"/> for the directory.
    /// </returns>
    /// <remarks>
    /// Azure answers 404 <c>PathNotFound</c> when there is no such directory, or the path is a file. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeDirectoryDetails> GetDirectoryDetailsAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetPathMetadataAsync"/> operation replaces the metadata of a file or directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata; pass an empty dictionary to clear it.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the path. It is required while the path is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetPathMetadataAsync(string fileSystemName, string path, IDictionary<string, string> metadata, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetFileHttpHeadersAsync"/> operation replaces the content headers of a file, such as its
    /// content type and cache control.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="headers">
    /// The headers. A header left <c>null</c> is cleared.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the path. It is required while the path is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetFileHttpHeadersAsync(string fileSystemName, string filePath, PathHttpHeaders headers, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetPathTagsAsync"/> operation returns the index tags of a file.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IDictionary{TKey, TValue}"/> of the tags. Empty when there are none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IDictionary<string, string>> GetPathTagsAsync(string fileSystemName, string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetPathTagsAsync"/> operation replaces the index tags of a file. Tags can be searched across
    /// the account, unlike metadata.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="tags">
    /// Up to 10 tags. Keys and values are case-sensitive.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetPathTagsAsync(string fileSystemName, string path, IDictionary<string, string> tags, CancellationToken cancellationToken = default);

    // Writing in parts

    /// <summary>
    /// The <see cref="CreateFileAsync"/> operation creates an empty file, to write with
    /// <see cref="AppendFileAsync"/> and <see cref="FlushFileAsync"/>. Missing directories in the path are created.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="overwrite">
    /// Optional. <c>true</c> to replace a file that exists. The default, <c>false</c>, fails with 409 instead.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeUploadResult"/> with the ETag and time of the new file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<DataLakeUploadResult> CreateFileAsync(string fileSystemName, string filePath, bool overwrite = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AppendFileAsync"/> operation sends data to be added to a file at an offset. Nothing is
    /// visible until <see cref="FlushFileAsync"/> commits it.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="offset">
    /// Where the data goes, in bytes: the length of the file plus what was appended since.
    /// </param>
    /// <param name="content">
    /// The data, from its current position, up to 4000 MiB. The stream must be able to report its length.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the path. It is required while the path is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative.
    /// </exception>
    Task AppendFileAsync(string fileSystemName, string filePath, long offset, Stream content, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="FlushFileAsync"/> operation commits the appended data up to a position, which makes it
    /// visible and sets the length of the file.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="position">
    /// The new length of the file: the end of the last append to keep.
    /// </param>
    /// <param name="close">
    /// Optional. <c>true</c>, the default, tells Azure Storage events that the file is complete.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the path. It is required while the path is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeUploadResult"/> with the new ETag and time.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="position"/> is negative.
    /// </exception>
    Task<DataLakeUploadResult> FlushFileAsync(string fileSystemName, string filePath, long position, bool close = true, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="OpenWriteFileAsync"/> operation creates a file, or replaces one, and returns a stream that
    /// writes it, for content produced bit by bit.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the path. It is required while the path is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> that appends to the file as you write. Dispose it to commit the data.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream> OpenWriteFileAsync(string fileSystemName, string filePath, string? leaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ScheduleFileDeletionAsync"/> operation makes Azure delete a file at a set time, or cancels
    /// that.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="deleteOn">
    /// When to delete the file, or <c>null</c> to keep it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="deleteOn"/> is not in the future.
    /// </exception>
    Task ScheduleFileDeletionAsync(string fileSystemName, string filePath, DateTimeOffset? deleteOn, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueryFileAsync"/> operation runs a SQL query on a CSV, JSON or Parquet file in Azure and
    /// returns only the result, such as <c>SELECT * FROM BlobStorage WHERE _3 &gt; 100</c>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="query">
    /// The query. The file is <c>BlobStorage</c>; CSV columns are <c>_1</c>, <c>_2</c> and so on.
    /// </param>
    /// <param name="options">
    /// Optional. The formats of the file and the result. The default reads and writes CSV.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Stream"/> with the result, read from Azure as you read it. Dispose it when done.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<Stream> QueryFileAsync(string fileSystemName, string filePath, string query, DataLakeQueryOptions? options = null, CancellationToken cancellationToken = default);

    // Leases

    /// <summary>
    /// The <see cref="AcquirePathLeaseAsync"/> operation takes a lease on a file or directory, so that only the
    /// holder of the lease id can write or delete it.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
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
    /// A <see cref="string"/> with the lease id, to pass to the writes.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="leaseDuration"/> is outside 15 to 60 seconds.
    /// </exception>
    Task<string> AcquirePathLeaseAsync(string fileSystemName, string path, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewPathLeaseAsync"/> operation restarts the duration of a lease on a file or directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenewPathLeaseAsync(string fileSystemName, string path, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ChangePathLeaseAsync"/> operation changes the id of a lease on a file or directory, to hand
    /// it to another holder.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ChangePathLeaseAsync(string fileSystemName, string path, string leaseId, string newLeaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleasePathLeaseAsync"/> operation releases a lease on a file or directory, so that anyone
    /// can take a new one.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ReleasePathLeaseAsync(string fileSystemName, string path, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BreakPathLeaseAsync"/> operation ends a lease on a file or directory without its id, such as
    /// when the holder is gone.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="path">
    /// The path of a file or directory inside the file system.
    /// </param>
    /// <param name="breakPeriod">
    /// Optional. 0 to 60 seconds to let the holder finish. <c>null</c> lets a timed lease run out and ends an
    /// endless one at once.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TimeSpan"/> with how long until the lease ends. Zero means it has ended.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="breakPeriod"/> is outside 0 to 60 seconds.
    /// </exception>
    Task<TimeSpan> BreakPathLeaseAsync(string fileSystemName, string path, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AcquireFileSystemLeaseAsync"/> operation takes a lease on a file system, so that it cannot be
    /// deleted without the lease id.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="leaseDuration"/> is outside 15 to 60 seconds.
    /// </exception>
    Task<string> AcquireFileSystemLeaseAsync(string fileSystemName, TimeSpan? leaseDuration = null, string? proposedLeaseId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewFileSystemLeaseAsync"/> operation restarts the duration of a lease on a file system.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RenewFileSystemLeaseAsync(string fileSystemName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ChangeFileSystemLeaseAsync"/> operation changes the id of a lease on a file system.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ChangeFileSystemLeaseAsync(string fileSystemName, string leaseId, string newLeaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseFileSystemLeaseAsync"/> operation releases a lease on a file system.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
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
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ReleaseFileSystemLeaseAsync(string fileSystemName, string leaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="BreakFileSystemLeaseAsync"/> operation ends a lease on a file system without its id.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="breakPeriod">
    /// Optional. 0 to 60 seconds to let the holder finish. <c>null</c> lets a timed lease run out and ends an
    /// endless one at once.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="TimeSpan"/> with how long until the lease ends. Zero means it has ended.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, path or other argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="breakPeriod"/> is outside 0 to 60 seconds.
    /// </exception>
    Task<TimeSpan> BreakFileSystemLeaseAsync(string fileSystemName, TimeSpan? breakPeriod = null, CancellationToken cancellationToken = default);

    // Shared access signatures

    /// <summary>
    /// The <see cref="GenerateFileSasUri"/> operation creates a link that gives access to one file, without an
    /// account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is <see cref="DataLakeAccessPermissions.Read"/>.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the file with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. A signature bypasses access control lists. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateFileSasUri(string fileSystemName, string filePath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read);

    /// <summary>
    /// The <see cref="GenerateDirectorySasUri"/> operation creates a link that gives access to a directory and
    /// everything under it, without an account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is read and list.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the directory with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. A signature bypasses access control lists. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateDirectorySasUri(string fileSystemName, string directoryPath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List);

    /// <summary>
    /// The <see cref="GenerateFileSystemSasUri"/> operation creates a link that gives access to a whole file
    /// system, without an account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is read and list.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the file system with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. A signature bypasses access control lists. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateFileSystemSasUri(string fileSystemName, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List);

    /// <summary>
    /// The <see cref="GenerateAccountSasUri"/> operation creates a link that gives access to the Blob and Data Lake
    /// service of the whole account. No request is sent.
    /// </summary>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// What the link allows, such as <see cref="AccountSasPermissions.Read"/> |
    /// <see cref="AccountSasPermissions.List"/>.
    /// </param>
    /// <param name="resourceTypes">
    /// What the link reaches: the service, file systems (<see cref="AccountSasResourceTypes.Container"/>), or paths
    /// (<see cref="AccountSasResourceTypes.Object"/>).
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the service with the signature.
    /// </returns>
    /// <remarks>
    /// It is the widest link there is. Prefer a file, directory or file system link when one is enough. An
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

    /// <summary>
    /// The <see cref="GenerateFileUserDelegationSasUriAsync"/> operation creates a link to one file signed with a
    /// key from Microsoft Entra ID instead of the account key, for a client that signs in with an identity.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/01/events.json</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now: at most 7 days.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is <see cref="DataLakeAccessPermissions.Read"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the file with the signature.
    /// </returns>
    /// <remarks>
    /// The identity needs the Storage Blob Delegator role, or a data role that includes it, and the link grants no
    /// more than that identity may do. An <see cref="AzureStorageException"/> will be thrown if a failure occurs.
    /// It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive, or more than 7 days.
    /// </exception>
    Task<Uri> GenerateFileUserDelegationSasUriAsync(string fileSystemName, string filePath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GenerateDirectoryUserDelegationSasUriAsync"/> operation creates a link to a directory and
    /// everything under it, signed with a key from Microsoft Entra ID instead of the account key.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now: at most 7 days.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is read and list.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the directory with the signature.
    /// </returns>
    /// <remarks>
    /// The identity needs the Storage Blob Delegator role, or a data role that includes it, and the link grants no
    /// more than that identity may do. An <see cref="AzureStorageException"/> will be thrown if a failure occurs.
    /// It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive, or more than 7 days.
    /// </exception>
    Task<Uri> GenerateDirectoryUserDelegationSasUriAsync(string fileSystemName, string directoryPath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GenerateFileSystemUserDelegationSasUriAsync"/> operation creates a link to a whole file
    /// system, signed with a key from Microsoft Entra ID instead of the account key.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now: at most 7 days.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default is read and list.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the file system with the signature.
    /// </returns>
    /// <remarks>
    /// The identity needs the Storage Blob Delegator role, or a data role that includes it, and the link grants no
    /// more than that identity may do. An <see cref="AzureStorageException"/> will be thrown if a failure occurs.
    /// It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive, or more than 7 days.
    /// </exception>
    Task<Uri> GenerateFileSystemUserDelegationSasUriAsync(string fileSystemName, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List, CancellationToken cancellationToken = default);
}
