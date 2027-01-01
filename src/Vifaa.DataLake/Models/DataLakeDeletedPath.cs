namespace Vifaa.DataLake.Models;

/// <summary>A deleted file or directory that soft delete still keeps.</summary>
public class DataLakeDeletedPath {
    /// <summary>The path it had.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>The id to pass when restoring it. A path deleted more than once has one for each deletion.</summary>
    public string DeletionId { get; set; } = string.Empty;

    /// <summary>When it was deleted.</summary>
    public DateTimeOffset? DeletedOn { get; set; }

    /// <summary>How many days are left to restore it.</summary>
    public int? RemainingRetentionDays { get; set; }
}
