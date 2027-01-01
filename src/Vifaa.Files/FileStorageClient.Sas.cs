
namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <inheritdoc/>
    public Uri GenerateFileSasUri(string shareName, string filePath, TimeSpan expiresIn, FileAccessPermissions permissions = FileAccessPermissions.Read) {
        var file = GetFile(shareName, filePath);
        EnsureCanSign(file.CanGenerateSasUri);
        return file.GenerateSasUri(FileSasBuilderFactory.Create(shareName, file.Path, expiresIn, permissions, file.Uri.Scheme == Uri.UriSchemeHttps));
    }

    /// <inheritdoc/>
    public Uri GenerateShareSasUri(string shareName, TimeSpan expiresIn, FileAccessPermissions permissions = FileAccessPermissions.Read) {
        var share = GetShare(shareName);
        EnsureCanSign(share.CanGenerateSasUri);
        return share.GenerateSasUri(FileSasBuilderFactory.Create(shareName, filePath: null, expiresIn, permissions, share.Uri.Scheme == Uri.UriSchemeHttps));
    }

    /// <inheritdoc/>
    public Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        EnsureCanSign(_serviceClient.CanGenerateAccountSasUri);
        return _serviceClient.GenerateAccountSasUri(permissions, DateTimeOffset.UtcNow + expiresIn, resourceTypes);
    }

    private static void EnsureCanSign(bool canSign) {
        if (!canSign)
            throw new InvalidOperationException("Creating a SAS link needs a client that signs in with the storage account key.");
    }
}
