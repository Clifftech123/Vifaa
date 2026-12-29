using Azure.Storage.Files.Shares.Models;
using Vifaa.Files.Models;

namespace Vifaa.Files.Internal;

/// <summary>Turns Azure SDK file data into <see cref="FileShareItem"/>.</summary>
internal static class FileShareItemMapper {
    /// <summary>
    /// Maps an Azure SDK ShareFileItem to the wrapper's FileShareItem model.
    /// </summary>
    /// <param name="item">The Azure SDK ShareFileItem.</param>
    /// <param name="shareName">The name of the share containing the item.</param>
    /// <param name="basePath">The base directory path (for constructing the full path).</param>
    /// <returns>A FileShareItem with mapped properties.</returns>
    internal static FileShareItem FromListing(ShareFileItem item, string shareName, string basePath) {
        var fullPath = string.IsNullOrWhiteSpace(basePath) ? item.Name : $"{basePath}/{item.Name}";

        return new FileShareItem {
            Name = item.Name,
            Path = fullPath,
            ShareName = shareName,
            IsDirectory = item.IsDirectory,
            Size = item.IsDirectory ? null : item.FileSize,
            LastModified = item.Properties?.LastModified,
            ETag = item.Properties?.ETag.ToString()
        };
    }
}
