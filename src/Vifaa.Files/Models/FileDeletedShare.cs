namespace Vifaa.Files.Models;

/// <summary>A deleted share that soft delete still keeps.</summary>
public class FileDeletedShare {
    /// <summary>The name of the share.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The version to pass when restoring the share.</summary>
    public string VersionId { get; set; } = string.Empty;

    /// <summary>When the share was deleted.</summary>
    public DateTimeOffset? DeletedOn { get; set; }

    /// <summary>How many days are left to restore it.</summary>
    public int? RemainingRetentionDays { get; set; }
}
