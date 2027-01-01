
namespace Vifaa.Files.Internal;

/// <summary>Builds the shared access signature settings for a file or a share.</summary>
internal static class FileSasBuilderFactory {
    // Starting slightly in the past tolerates clock differences between machines.
    private static readonly TimeSpan s_clockSkew = TimeSpan.FromMinutes(5);

    internal static ShareSasBuilder Create(string shareName, string? filePath, TimeSpan expiresIn, FileAccessPermissions permissions, bool httpsOnly) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        if (permissions == FileAccessPermissions.None)
            throw new ArgumentException("Grant at least one permission.", nameof(permissions));
        if (filePath != null && permissions.HasFlag(FileAccessPermissions.List))
            throw new ArgumentException("Only a share signature can grant List.", nameof(permissions));

        var now = DateTimeOffset.UtcNow;
        var builder = new ShareSasBuilder {
            ShareName = shareName,
            FilePath = filePath,
            Resource = filePath == null ? "s" : "f",
            StartsOn = now - s_clockSkew,
            ExpiresOn = now + expiresIn,
            // The local emulator uses plain HTTP. Real accounts should never send a link that way.
            Protocol = httpsOnly ? SasProtocol.Https : SasProtocol.HttpsAndHttp
        };
        if (filePath == null) builder.SetPermissions(ToSharePermissions(permissions));
        else builder.SetPermissions(ToFilePermissions(permissions));
        return builder;
    }

    private static ShareSasPermissions ToSharePermissions(FileAccessPermissions permissions) {
        ShareSasPermissions result = default;
        if (permissions.HasFlag(FileAccessPermissions.Read)) result |= ShareSasPermissions.Read;
        if (permissions.HasFlag(FileAccessPermissions.Create)) result |= ShareSasPermissions.Create;
        if (permissions.HasFlag(FileAccessPermissions.Write)) result |= ShareSasPermissions.Write;
        if (permissions.HasFlag(FileAccessPermissions.Delete)) result |= ShareSasPermissions.Delete;
        if (permissions.HasFlag(FileAccessPermissions.List)) result |= ShareSasPermissions.List;
        return result;
    }

    private static ShareFileSasPermissions ToFilePermissions(FileAccessPermissions permissions) {
        ShareFileSasPermissions result = default;
        if (permissions.HasFlag(FileAccessPermissions.Read)) result |= ShareFileSasPermissions.Read;
        if (permissions.HasFlag(FileAccessPermissions.Create)) result |= ShareFileSasPermissions.Create;
        if (permissions.HasFlag(FileAccessPermissions.Write)) result |= ShareFileSasPermissions.Write;
        if (permissions.HasFlag(FileAccessPermissions.Delete)) result |= ShareFileSasPermissions.Delete;
        return result;
    }
}
