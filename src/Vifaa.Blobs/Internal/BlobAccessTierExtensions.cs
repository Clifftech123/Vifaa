namespace Vifaa.Blobs.Internal;

/// <summary>Converts <see cref="BlobAccessTier"/> to the Azure SDK type.</summary>
internal static class BlobAccessTierExtensions {
    internal static AccessTier ToAccessTier(this BlobAccessTier accessTier) => accessTier switch {
        BlobAccessTier.Hot => AccessTier.Hot,
        BlobAccessTier.Cool => AccessTier.Cool,
        BlobAccessTier.Cold => AccessTier.Cold,
        BlobAccessTier.Archive => AccessTier.Archive,
        _ => throw new ArgumentOutOfRangeException(nameof(accessTier))
    };
}
