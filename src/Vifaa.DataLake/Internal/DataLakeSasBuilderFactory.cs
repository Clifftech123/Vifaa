namespace Vifaa.DataLake.Internal;

/// <summary>Builds the shared access signature settings for a file, a directory or a file system.</summary>
internal static class DataLakeSasBuilderFactory {
    // Starting slightly in the past tolerates clock differences between machines.
    private static readonly TimeSpan s_clockSkew = TimeSpan.FromMinutes(5);

    internal static DataLakeSasBuilder Create(string fileSystemName, string? path, bool isDirectory, TimeSpan expiresIn, DataLakeAccessPermissions permissions, bool httpsOnly) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        if (permissions == DataLakeAccessPermissions.None)
            throw new ArgumentException("Grant at least one permission.", nameof(permissions));

        var now = DateTimeOffset.UtcNow;
        var builder = new DataLakeSasBuilder {
            FileSystemName = fileSystemName,
            StartsOn = now - s_clockSkew,
            ExpiresOn = now + expiresIn,
            // The local emulator uses plain HTTP. Real accounts should never send a link that way.
            Protocol = httpsOnly ? SasProtocol.Https : SasProtocol.HttpsAndHttp
        };
        if (path == null) {
            builder.Resource = "c";
            builder.SetPermissions(ToFileSystemPermissions(permissions));
        }
        else {
            builder.Path = path;
            // A directory signature covers everything below it; the SDK works out its depth.
            builder.IsDirectory = isDirectory;
            builder.Resource = isDirectory ? "d" : "b";
            builder.SetPermissions(ToPathPermissions(permissions));
        }
        return builder;
    }

    private static DataLakeSasPermissions ToPathPermissions(DataLakeAccessPermissions permissions) {
        DataLakeSasPermissions result = default;
        if (permissions.HasFlag(DataLakeAccessPermissions.Read)) result |= DataLakeSasPermissions.Read;
        if (permissions.HasFlag(DataLakeAccessPermissions.Add)) result |= DataLakeSasPermissions.Add;
        if (permissions.HasFlag(DataLakeAccessPermissions.Create)) result |= DataLakeSasPermissions.Create;
        if (permissions.HasFlag(DataLakeAccessPermissions.Write)) result |= DataLakeSasPermissions.Write;
        if (permissions.HasFlag(DataLakeAccessPermissions.Delete)) result |= DataLakeSasPermissions.Delete;
        if (permissions.HasFlag(DataLakeAccessPermissions.List)) result |= DataLakeSasPermissions.List;
        if (permissions.HasFlag(DataLakeAccessPermissions.Move)) result |= DataLakeSasPermissions.Move;
        if (permissions.HasFlag(DataLakeAccessPermissions.Execute)) result |= DataLakeSasPermissions.Execute;
        if (permissions.HasFlag(DataLakeAccessPermissions.ManageOwnership)) result |= DataLakeSasPermissions.ManageOwnership;
        if (permissions.HasFlag(DataLakeAccessPermissions.ManageAccessControl)) result |= DataLakeSasPermissions.ManageAccessControl;
        return result;
    }

    private static DataLakeFileSystemSasPermissions ToFileSystemPermissions(DataLakeAccessPermissions permissions) {
        DataLakeFileSystemSasPermissions result = default;
        if (permissions.HasFlag(DataLakeAccessPermissions.Read)) result |= DataLakeFileSystemSasPermissions.Read;
        if (permissions.HasFlag(DataLakeAccessPermissions.Add)) result |= DataLakeFileSystemSasPermissions.Add;
        if (permissions.HasFlag(DataLakeAccessPermissions.Create)) result |= DataLakeFileSystemSasPermissions.Create;
        if (permissions.HasFlag(DataLakeAccessPermissions.Write)) result |= DataLakeFileSystemSasPermissions.Write;
        if (permissions.HasFlag(DataLakeAccessPermissions.Delete)) result |= DataLakeFileSystemSasPermissions.Delete;
        if (permissions.HasFlag(DataLakeAccessPermissions.List)) result |= DataLakeFileSystemSasPermissions.List;
        if (permissions.HasFlag(DataLakeAccessPermissions.Move)) result |= DataLakeFileSystemSasPermissions.Move;
        if (permissions.HasFlag(DataLakeAccessPermissions.Execute)) result |= DataLakeFileSystemSasPermissions.Execute;
        if (permissions.HasFlag(DataLakeAccessPermissions.ManageOwnership)) result |= DataLakeFileSystemSasPermissions.ManageOwnership;
        if (permissions.HasFlag(DataLakeAccessPermissions.ManageAccessControl)) result |= DataLakeFileSystemSasPermissions.ManageAccessControl;
        return result;
    }
}
