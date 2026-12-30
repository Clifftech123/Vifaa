namespace Vifaa.DataLake;

/// <summary>Everyday work with Azure Data Lake Storage Gen2: directories, listings, uploads, downloads and renames.</summary>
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
    /// The <see cref="UploadFileAsync(string, string, Stream, string, bool, CancellationToken)"/> operation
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
    Task<DataLakeUploadResult> UploadFileAsync(string fileSystemName, string filePath, Stream content, string? contentType = null, bool overwrite = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, byte[], string, bool, CancellationToken)"/> operation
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
    Task<DataLakeUploadResult> UploadFileAsync(string fileSystemName, string filePath, byte[] content, string? contentType = null, bool overwrite = true, CancellationToken cancellationToken = default);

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
    Task<bool> DeleteFileAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default);
}
