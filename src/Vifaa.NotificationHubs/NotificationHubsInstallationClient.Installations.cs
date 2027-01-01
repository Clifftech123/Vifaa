using System.Text.Json;
using System.Text.RegularExpressions;

namespace Vifaa.NotificationHubs;

public partial class NotificationHubsInstallationClient {
    private const int MaxInstallationTags = 60;
    private static readonly Regex s_templateName = new(@"\A[A-Za-z0-9_.\-]{1,64}\z", RegexOptions.CultureInvariant);

    /// <inheritdoc/>
    public Task SetInstallationAsync(NotificationHubsInstallation installation, CancellationToken cancellationToken = default) {
        if (installation == null) throw new ArgumentNullException(nameof(installation));
        RequireInstallationId(installation.InstallationId, nameof(installation));
        Guard.NotBlank(installation.PushChannel, nameof(installation));
        if (installation.Tags.Count > MaxInstallationTags)
            throw new ArgumentException($"An installation has at most {MaxInstallationTags} tags.", nameof(installation));
        foreach (var tag in installation.Tags) NotificationHubsTagExpressions.RequireTag(tag, nameof(installation));
        foreach (var name in installation.Templates.Keys) RequireTemplateName(name, nameof(installation));
        var sdk = NotificationHubsInstallationMapper.ToInstallation(installation);
        // The message never names the installation or its channel: both identify a device.
        return RunAsync(() => _hubClient.CreateOrUpdateInstallationAsync(sdk, cancellationToken), "Failed to set the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<NotificationHubsInstallation> GetInstallationAsync(string installationId, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        var installation = await NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.GetInstallationAsync(installationId, cancellationToken),
            "Failed to read the installation.", cancellationToken).ConfigureAwait(false);
        return NotificationHubsInstallationMapper.ToNotificationHubsInstallation(installation);
    }

    /// <inheritdoc/>
    public Task<bool> InstallationExistsAsync(string installationId, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        return NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.InstallationExistsAsync(installationId, cancellationToken),
            "Failed to check whether the installation exists.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task DeleteInstallationAsync(string installationId, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        return RunAsync(() => _hubClient.DeleteInstallationAsync(installationId, cancellationToken), "Failed to delete the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task AddInstallationTagsAsync(string installationId, IEnumerable<string> tags, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        if (tags == null) throw new ArgumentNullException(nameof(tags));
        var all = tags.Distinct(StringComparer.Ordinal).ToList();
        if (all.Count is 0 or > MaxInstallationTags) throw new ArgumentException($"Give 1 to {MaxInstallationTags} tags.", nameof(tags));
        foreach (var tag in all) NotificationHubsTagExpressions.RequireTag(tag, nameof(tags));
        var operations = all.Select(tag => new PartialUpdateOperation { Operation = UpdateOperationType.Add, Path = "/tags", Value = tag }).ToList();
        return PatchAsync(installationId, operations, "Failed to add tags to the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task RemoveInstallationTagAsync(string installationId, string tag, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        NotificationHubsTagExpressions.RequireTag(tag, nameof(tag));
        return PatchAsync(installationId, [new PartialUpdateOperation { Operation = UpdateOperationType.Remove, Path = $"/tags/{tag}" }],
            "Failed to remove a tag from the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task UpdateInstallationPushChannelAsync(string installationId, string pushChannel, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        Guard.NotBlank(pushChannel, nameof(pushChannel));
        return PatchAsync(installationId, [new PartialUpdateOperation { Operation = UpdateOperationType.Replace, Path = "/pushChannel", Value = pushChannel }],
            "Failed to update the push channel of the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task SetInstallationTemplateAsync(string installationId, string templateName, NotificationHubsInstallationTemplate template, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        RequireTemplateName(templateName, nameof(templateName));
        if (template == null) throw new ArgumentNullException(nameof(template));
        Guard.NotBlank(template.Body, nameof(template));
        // The service takes the template as JSON, with the names it documents.
        var value = JsonSerializer.Serialize(new { body = template.Body, headers = template.Headers });
        return PatchAsync(installationId, [new PartialUpdateOperation { Operation = UpdateOperationType.Add, Path = $"/templates/{templateName}", Value = value }],
            "Failed to set a template of the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task RemoveInstallationTemplateAsync(string installationId, string templateName, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        RequireTemplateName(templateName, nameof(templateName));
        return PatchAsync(installationId, [new PartialUpdateOperation { Operation = UpdateOperationType.Remove, Path = $"/templates/{templateName}" }],
            "Failed to remove a template of the installation.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task PatchInstallationAsync(string installationId, IEnumerable<PartialUpdateOperation> operations, CancellationToken cancellationToken = default) {
        RequireInstallationId(installationId, nameof(installationId));
        if (operations == null) throw new ArgumentNullException(nameof(operations));
        var all = operations.ToList();
        if (all.Count == 0 || all.Any(operation => operation == null || string.IsNullOrWhiteSpace(operation.Path)))
            throw new ArgumentException("Give at least one operation, each with a path.", nameof(operations));
        return PatchAsync(installationId, all, "Failed to update the installation.", cancellationToken);
    }

    private Task PatchAsync(string installationId, IList<PartialUpdateOperation> operations, string failureMessage, CancellationToken cancellationToken) =>
        RunAsync(() => _hubClient.PatchInstallationAsync(installationId, operations, cancellationToken), failureMessage, cancellationToken);

    // The id becomes part of the request address.
    private static void RequireInstallationId(string installationId, string parameterName) {
        Guard.NotBlank(installationId, parameterName);
        if (installationId.Length > 256 || installationId.Any(character => character <= ' ' || character is '/' or '\\' or '?' or '#' or '%'))
            throw new ArgumentException("An installation id has up to 256 characters, without spaces or / \\ ? # %.", parameterName);
    }

    private static void RequireTemplateName(string templateName, string parameterName) {
        if (templateName == null || !s_templateName.IsMatch(templateName))
            throw new ArgumentException("A template name has up to 64 letters, numbers and the characters _ . -.", parameterName);
    }
}
