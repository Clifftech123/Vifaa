using System.Runtime.CompilerServices;

namespace Vifaa.NotificationHubs;

public partial class NotificationHubsInstallationClient {
    // The service returns at most 100 registrations a page.
    private const int PageSize = 100;

    /// <inheritdoc/>
    public async Task<T> SetRegistrationAsync<T>(T registration, CancellationToken cancellationToken = default) where T : RegistrationDescription {
        if (registration == null) throw new ArgumentNullException(nameof(registration));
        if (string.IsNullOrEmpty(registration.RegistrationId)) {
            // A new registration needs an id from the hub first.
            registration.RegistrationId = await NotificationHubsRequestExecutor.ExecuteAsync(
                () => _hubClient.CreateRegistrationIdAsync(cancellationToken), "Failed to create a registration id.", cancellationToken).ConfigureAwait(false);
        }
        return await NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.CreateOrUpdateRegistrationAsync(registration, cancellationToken),
            "Failed to set the registration.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<RegistrationDescription> GetRegistrationAsync(string registrationId, CancellationToken cancellationToken = default) {
        Guard.Identifier(registrationId, nameof(registrationId));
        return NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.GetRegistrationAsync<RegistrationDescription>(registrationId, cancellationToken),
            "Failed to read the registration.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> RegistrationExistsAsync(string registrationId, CancellationToken cancellationToken = default) {
        Guard.Identifier(registrationId, nameof(registrationId));
        return NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.RegistrationExistsAsync(registrationId, cancellationToken),
            "Failed to check whether the registration exists.", cancellationToken);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<RegistrationDescription> GetRegistrationsAsync(CancellationToken cancellationToken = default) =>
        PageAsync((token, top) => _hubClient.GetAllRegistrationsAsync(token, top, cancellationToken), "Failed to list the registrations.", cancellationToken);

    /// <inheritdoc/>
    public IAsyncEnumerable<RegistrationDescription> GetRegistrationsByTagAsync(string tag, CancellationToken cancellationToken = default) {
        NotificationHubsTagExpressions.RequireTag(tag, nameof(tag));
        return PageAsync((token, top) => _hubClient.GetRegistrationsByTagAsync(tag, token, top, cancellationToken),
            "Failed to list the registrations with a tag.", cancellationToken);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<RegistrationDescription> GetRegistrationsByChannelAsync(string pushChannel, CancellationToken cancellationToken = default) {
        Guard.NotBlank(pushChannel, nameof(pushChannel));
        return PageAsync((token, top) => _hubClient.GetRegistrationsByChannelAsync(pushChannel, token, top, cancellationToken),
            "Failed to list the registrations of a channel.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteRegistrationAsync(string registrationId, CancellationToken cancellationToken = default) {
        Guard.Identifier(registrationId, nameof(registrationId));
        try {
            await RunAsync(() => _hubClient.DeleteRegistrationAsync(registrationId, cancellationToken), "Failed to delete the registration.", cancellationToken)
                .ConfigureAwait(false);
        }
        // Deleting what is already gone is not a failure.
        catch (AzureServiceException error) when (error.StatusCode == 404) {
        }
    }

    /// <inheritdoc/>
    public Task DeleteRegistrationsByChannelAsync(string pushChannel, CancellationToken cancellationToken = default) {
        Guard.NotBlank(pushChannel, nameof(pushChannel));
        return RunAsync(() => _hubClient.DeleteRegistrationsByChannelAsync(pushChannel, cancellationToken),
            "Failed to delete the registrations of a channel.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<NotificationHubJob> SubmitJobAsync(NotificationHubJob job, CancellationToken cancellationToken = default) {
        if (job == null) throw new ArgumentNullException(nameof(job));
        if (job.OutputContainerUri == null) throw new ArgumentException("Set OutputContainerUri to a writable Blob container SAS address.", nameof(job));
        return NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.SubmitNotificationHubJobAsync(job, cancellationToken),
            "Failed to submit the job.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<NotificationHubJob> GetJobAsync(string jobId, CancellationToken cancellationToken = default) {
        Guard.Identifier(jobId, nameof(jobId));
        return NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.GetNotificationHubJobAsync(jobId, cancellationToken),
            "Failed to read the job.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<NotificationHubJob>> GetJobsAsync(CancellationToken cancellationToken = default) {
        var jobs = await NotificationHubsRequestExecutor.ExecuteAsync(() => _hubClient.GetNotificationHubJobsAsync(cancellationToken),
            "Failed to list the jobs.", cancellationToken).ConfigureAwait(false);
        return jobs.ToList();
    }

    private static async IAsyncEnumerable<RegistrationDescription> PageAsync(
        Func<string?, int, Task<ICollectionQueryResult<RegistrationDescription>>> page, string failureMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken) {
        string? continuationToken = null;
        do {
            var result = await NotificationHubsRequestExecutor.ExecuteAsync(() => page(continuationToken, PageSize), failureMessage, cancellationToken)
                .ConfigureAwait(false);
            foreach (var registration in result) yield return registration;
            continuationToken = result.ContinuationToken;
        } while (!string.IsNullOrEmpty(continuationToken));
    }
}
