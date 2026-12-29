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
    /// Validates that a share name is not null or empty.
    /// </summary>
    /// <param name="shareName">The share name to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the share name is null or whitespace.</exception>
    private static void ValidateShareName(string shareName) {
        if (string.IsNullOrWhiteSpace(shareName))
            throw new ArgumentNullException(nameof(shareName), "Share name cannot be null or empty.");
    }

    /// <summary>
    /// Validates that a path parameter is not null or empty.
    /// </summary>
    /// <param name="path">The path to validate.</param>
    /// <param name="paramName">The parameter name for error messaging.</param>
    /// <exception cref="ArgumentNullException">Thrown when the path is null or whitespace.</exception>
    private static void ValidatePath(string path, string paramName) {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentNullException(paramName, $"{paramName} cannot be null or empty.");
    }
}
