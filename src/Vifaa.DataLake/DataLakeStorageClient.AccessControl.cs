namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <inheritdoc/>
    public async Task<PathAccessControl> GetAccessControlAsync(string fileSystemName, string path, bool userPrincipalName = false, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => target.GetAccessControlAsync(userPrincipalName, cancellationToken: cancellationToken),
            $"Failed to get the access control of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task SetAccessControlListAsync(string fileSystemName, string path, IList<PathAccessControlItem> accessControlList, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        RequireAcl(accessControlList, nameof(accessControlList));
        await StorageRequestExecutor.ExecuteAsync(
            () => target.SetAccessControlListAsync(accessControlList, cancellationToken: cancellationToken),
            $"Failed to set the access control list of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetPermissionsAsync(string fileSystemName, string path, string permissions, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        Guard.NotBlank(permissions, nameof(permissions));
        var parsed = ParsePermissions(permissions);
        await StorageRequestExecutor.ExecuteAsync(
            () => target.SetPermissionsAsync(parsed, cancellationToken: cancellationToken),
            $"Failed to set the permissions of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetOwnerAsync(string fileSystemName, string path, string? owner, string? group = null, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        if (string.IsNullOrWhiteSpace(owner) && string.IsNullOrWhiteSpace(group))
            throw new ArgumentException("Give an owner, a group or both.", nameof(owner));
        await StorageRequestExecutor.ExecuteAsync(
            () => target.SetPermissionsAsync(permissions: null, owner, group, cancellationToken: cancellationToken),
            $"Failed to set the owner of '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DataLakeAccessControlChangeResult> SetAccessControlRecursiveAsync(string fileSystemName, string path, IList<PathAccessControlItem> accessControlList, bool continueOnFailure = false, string? continuationToken = null, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        RequireAcl(accessControlList, nameof(accessControlList));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => target.SetAccessControlRecursiveAsync(accessControlList, continuationToken, new AccessControlChangeOptions { ContinueOnFailure = continueOnFailure }, cancellationToken),
            $"Failed to set the access control lists under '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return ToChangeResult(response.Value);
    }

    /// <inheritdoc/>
    public async Task<DataLakeAccessControlChangeResult> UpdateAccessControlRecursiveAsync(string fileSystemName, string path, IList<PathAccessControlItem> accessControlList, bool continueOnFailure = false, string? continuationToken = null, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        RequireAcl(accessControlList, nameof(accessControlList));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => target.UpdateAccessControlRecursiveAsync(accessControlList, continuationToken, new AccessControlChangeOptions { ContinueOnFailure = continueOnFailure }, cancellationToken),
            $"Failed to update the access control lists under '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return ToChangeResult(response.Value);
    }

    /// <inheritdoc/>
    public async Task<DataLakeAccessControlChangeResult> RemoveAccessControlRecursiveAsync(string fileSystemName, string path, IList<RemovePathAccessControlItem> accessControlList, bool continueOnFailure = false, string? continuationToken = null, CancellationToken cancellationToken = default) {
        var target = GetPath(fileSystemName, path);
        if (accessControlList == null) throw new ArgumentNullException(nameof(accessControlList));
        if (accessControlList.Count == 0) throw new ArgumentException("Give at least one entry.", nameof(accessControlList));
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => target.RemoveAccessControlRecursiveAsync(accessControlList, continuationToken, new AccessControlChangeOptions { ContinueOnFailure = continueOnFailure }, cancellationToken),
            $"Failed to remove access control entries under '{path}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return ToChangeResult(response.Value);
    }

    // A file and a directory take the same path requests, so one client serves both.
    private DataLakePathClient GetPath(string fileSystemName, string path) => GetDirectory(fileSystemName, path, nameof(path));

    private static void RequireAcl(IList<PathAccessControlItem> accessControlList, string paramName) {
        if (accessControlList == null) throw new ArgumentNullException(paramName);
        if (accessControlList.Count == 0) throw new ArgumentException("Give at least one entry.", paramName);
    }

    // Symbolic such as "rwxr-x---", or octal such as "0750".
    private static PathPermissions ParsePermissions(string permissions) {
        try {
            return permissions.All(char.IsDigit)
                ? PathPermissions.ParseOctalPermissions(permissions)
                : PathPermissions.ParseSymbolicPermissions(permissions);
        }
        catch (Exception error) when (error is ArgumentException or FormatException or IndexOutOfRangeException) {
            throw new ArgumentException("Use symbolic permissions such as rwxr-x--- or octal ones such as 0750.", nameof(permissions), error);
        }
    }

    private static DataLakeAccessControlChangeResult ToChangeResult(AccessControlChangeResult result) => new() {
        DirectoriesChanged = result.Counters.ChangedDirectoriesCount,
        FilesChanged = result.Counters.ChangedFilesCount,
        FailureCount = result.Counters.FailedChangesCount,
        Failures = (result.BatchFailures ?? []).Select(failure => (failure.Name, failure.IsDirectory, failure.ErrorMessage)).ToList(),
        ContinuationToken = result.ContinuationToken
    };
}
