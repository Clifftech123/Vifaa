namespace Vifaa.EventGrid.Models;

/// <summary>Which lock tokens an acknowledge, release, reject or renew applied to, and which it did not.</summary>
public class EventGridSettlementResult {
    /// <summary>The tokens that were settled or renewed.</summary>
    public IReadOnlyList<string> SucceededLockTokens { get; set; } = [];

    /// <summary>The tokens that were not, such as ones whose lock expired, with the reason for each.</summary>
    public IReadOnlyList<(string LockToken, string? ErrorCode, string? Message)> FailedLockTokens { get; set; } = [];
}
