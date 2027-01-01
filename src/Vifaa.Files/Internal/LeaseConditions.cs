namespace Vifaa.Files.Internal;

/// <summary>Builds the request conditions that carry a lease id, or none when there is no lease.</summary>
internal static class LeaseConditions {
    internal static ShareFileRequestConditions? For(string? leaseId) =>
        leaseId == null ? null : new ShareFileRequestConditions { LeaseId = leaseId };
}
