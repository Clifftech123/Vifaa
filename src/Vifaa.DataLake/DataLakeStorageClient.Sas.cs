namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    // A user delegation key, and so a link signed with it, lasts at most 7 days.
    private static readonly TimeSpan s_maxUserDelegation = TimeSpan.FromDays(7);

    /// <inheritdoc/>
    public Uri GenerateFileSasUri(string fileSystemName, string filePath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        EnsureCanSign(file.CanGenerateSasUri);
        return file.GenerateSasUri(DataLakeSasBuilderFactory.Create(fileSystemName, filePath, isDirectory: false, expiresIn, permissions, IsHttps(file.Uri)));
    }

    /// <inheritdoc/>
    public Uri GenerateDirectorySasUri(string fileSystemName, string directoryPath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List) {
        var directory = GetDirectory(fileSystemName, directoryPath, nameof(directoryPath));
        EnsureCanSign(directory.CanGenerateSasUri);
        return directory.GenerateSasUri(DataLakeSasBuilderFactory.Create(fileSystemName, directoryPath, isDirectory: true, expiresIn, permissions, IsHttps(directory.Uri)));
    }

    /// <inheritdoc/>
    public Uri GenerateFileSystemSasUri(string fileSystemName, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List) {
        var fileSystem = GetFileSystem(fileSystemName);
        EnsureCanSign(fileSystem.CanGenerateSasUri);
        return fileSystem.GenerateSasUri(DataLakeSasBuilderFactory.Create(fileSystemName, path: null, isDirectory: false, expiresIn, permissions, IsHttps(fileSystem.Uri)));
    }

    /// <inheritdoc/>
    public Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        EnsureCanSign(_serviceClient.CanGenerateAccountSasUri);
        return _serviceClient.GenerateAccountSasUri(permissions, DateTimeOffset.UtcNow + expiresIn, resourceTypes);
    }

    /// <inheritdoc/>
    public async Task<Uri> GenerateFileUserDelegationSasUriAsync(string fileSystemName, string filePath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        var builder = CreateUserDelegationBuilder(fileSystemName, filePath, isDirectory: false, expiresIn, permissions, file.Uri);
        var key = await GetUserDelegationKeyAsync(builder.ExpiresOn, cancellationToken).ConfigureAwait(false);
        return file.GenerateUserDelegationSasUri(builder, key);
    }

    /// <inheritdoc/>
    public async Task<Uri> GenerateDirectoryUserDelegationSasUriAsync(string fileSystemName, string directoryPath, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(fileSystemName, directoryPath, nameof(directoryPath));
        var builder = CreateUserDelegationBuilder(fileSystemName, directoryPath, isDirectory: true, expiresIn, permissions, directory.Uri);
        var key = await GetUserDelegationKeyAsync(builder.ExpiresOn, cancellationToken).ConfigureAwait(false);
        return directory.GenerateUserDelegationSasUri(builder, key);
    }

    /// <inheritdoc/>
    public async Task<Uri> GenerateFileSystemUserDelegationSasUriAsync(string fileSystemName, TimeSpan expiresIn, DataLakeAccessPermissions permissions = DataLakeAccessPermissions.Read | DataLakeAccessPermissions.List, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var builder = CreateUserDelegationBuilder(fileSystemName, path: null, isDirectory: false, expiresIn, permissions, fileSystem.Uri);
        var key = await GetUserDelegationKeyAsync(builder.ExpiresOn, cancellationToken).ConfigureAwait(false);
        return fileSystem.GenerateUserDelegationSasUri(builder, key);
    }

    private static DataLakeSasBuilder CreateUserDelegationBuilder(string fileSystemName, string? path, bool isDirectory, TimeSpan expiresIn, DataLakeAccessPermissions permissions, Uri address) {
        if (expiresIn > s_maxUserDelegation)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), expiresIn, "A user delegation link lasts at most 7 days.");
        return DataLakeSasBuilderFactory.Create(fileSystemName, path, isDirectory, expiresIn, permissions, IsHttps(address));
    }

    private async Task<UserDelegationKey> GetUserDelegationKeyAsync(DateTimeOffset expiresOn, CancellationToken cancellationToken) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => _serviceClient.GetUserDelegationKeyAsync(DateTimeOffset.UtcNow.AddMinutes(-5), expiresOn, cancellationToken),
            "Failed to get a user delegation key. It needs a client that signs in with an identity.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    private static bool IsHttps(Uri address) => address.Scheme == Uri.UriSchemeHttps;

    private static void EnsureCanSign(bool canSign) {
        if (!canSign)
            throw new InvalidOperationException("Creating a SAS link needs a client that signs in with the storage account key.");
    }
}
