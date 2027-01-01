namespace Vifaa.DataLake.Models;

/// <summary>A deleted file system that soft delete still keeps.</summary>
public class DataLakeDeletedFileSystem {
    /// <summary>The name of the file system.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The version to pass when restoring it.</summary>
    public string VersionId { get; set; } = string.Empty;

    /// <summary>When it was deleted.</summary>
    public DateTimeOffset? DeletedOn { get; set; }

    /// <summary>How many days are left to restore it.</summary>
    public int? RemainingRetentionDays { get; set; }
}
