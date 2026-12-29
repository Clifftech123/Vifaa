namespace Vifaa.Blobs.Internal;

/// <summary>Converts <see cref="BlobAccessPermissions"/> to the Azure SDK type.</summary>
internal static class BlobAccessPermissionsExtensions {
    internal static BlobSasPermissions ToSasPermissions(this BlobAccessPermissions permissions) {
        BlobSasPermissions result = default;
        if (permissions.HasFlag(BlobAccessPermissions.Read)) result |= BlobSasPermissions.Read;
        if (permissions.HasFlag(BlobAccessPermissions.Add)) result |= BlobSasPermissions.Add;
        if (permissions.HasFlag(BlobAccessPermissions.Create)) result |= BlobSasPermissions.Create;
        if (permissions.HasFlag(BlobAccessPermissions.Write)) result |= BlobSasPermissions.Write;
        if (permissions.HasFlag(BlobAccessPermissions.Delete)) result |= BlobSasPermissions.Delete;
        if (permissions.HasFlag(BlobAccessPermissions.List)) result |= BlobSasPermissions.List;
        return result;
    }
}
