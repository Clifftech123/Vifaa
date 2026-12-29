using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Azlume.Core;
using Azlume.Core.Domain.Models;

namespace Azlume.Files;

public partial class FileShareClient {
    /// <summary>
    /// Gets a ShareFileClient for the specified file path.
    /// Handles both root-level files and files in nested directories.
    /// </summary>
    /// <param name="shareClient">The share client.</param>
    /// <param name="filePath">The file path (supports forward slashes and backslashes).</param>
    /// <returns>A ShareFileClient for the specified file.</returns>
    private static ShareFileClient GetFileClient(ShareClient shareClient, string filePath) {
        var parts = filePath.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1) {
            return shareClient.GetRootDirectoryClient().GetFileClient(parts[0]);
        }

        var directoryPath = string.Join("/", parts.Take(parts.Length - 1));
        var fileName = parts.Last();
        return shareClient.GetDirectoryClient(directoryPath).GetFileClient(fileName);
    }

    /// <summary>
    /// Recursively creates all parent directories for a given file path if they don't exist.
    /// This ensures that a file can be uploaded even if its parent directories don't exist yet.
    /// </summary>
    /// <param name="shareClient">The share client.</param>
    /// <param name="filePath">The file path whose parent directories should be created.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    private static async Task CreateParentDirectoriesAsync(ShareClient shareClient, string filePath, CancellationToken cancellationToken) {
        var parts = filePath.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length <= 1)
            return;

        var currentPath = "";
        for (int i = 0; i < parts.Length - 1; i++) {
            currentPath = string.IsNullOrEmpty(currentPath) ? parts[i] : $"{currentPath}/{parts[i]}";
            var directoryClient = shareClient.GetDirectoryClient(currentPath);
            await directoryClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        }
    }
}
