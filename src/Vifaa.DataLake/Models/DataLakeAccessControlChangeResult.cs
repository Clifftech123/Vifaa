namespace Vifaa.DataLake.Models;

/// <summary>What a recursive change of access control lists did.</summary>
public class DataLakeAccessControlChangeResult {
    /// <summary>The directories that were changed.</summary>
    public long DirectoriesChanged { get; set; }

    /// <summary>The files that were changed.</summary>
    public long FilesChanged { get; set; }

    /// <summary>The paths that could not be changed, such as ones whose owner the caller is not.</summary>
    public long FailureCount { get; set; }

    /// <summary>The paths that failed, up to the first ones Azure reports, with the reason for each.</summary>
    public IReadOnlyList<(string Path, bool IsDirectory, string Error)> Failures { get; set; } = [];

    /// <summary>When the change stopped early, the token to continue it with; otherwise <c>null</c>.</summary>
    public string? ContinuationToken { get; set; }
}
