namespace Vifaa.Blobs.Internal;

/// <summary>Checks that page blob offsets and sizes fall on 512-byte pages, as Azure requires.</summary>
internal static class PageAlignment {
    internal const int PageSize = 512;

    internal static void Require(long value, string paramName) {
        if (value < 0 || value % PageSize != 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"Use a non-negative multiple of {PageSize}.");
    }
}
