namespace Vifaa.NotificationHubs;

/// <summary>
/// Registers devices with Azure Notification Hubs from the back end: installations with their tags and templates,
/// the older registrations, and bulk import and export jobs.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddNotificationHubsInstallations(...)</c> and inject this interface.</para>
/// <para>Microsoft recommends installations over registrations for new apps. Registrations use the SDK's <see cref="RegistrationDescription"/> types.</para>
/// <para>Vifaa never writes an installation id, push channel or tag to an exception message: they identify devices and people.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/notificationhubs.md">the Vifaa Notification Hubs guide</see>.</para>
/// </remarks>
public interface INotificationHubsInstallationClient {

    /// <summary>
    /// The <see cref="SetInstallationAsync"/> operation creates an installation, or replaces it with the same id.
    /// The hub may take a few seconds to apply it.
    /// </summary>
    /// <param name="installation">
    /// The installation: its id, platform, push channel, tags and templates.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts it.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetInstallationAsync(NotificationHubsInstallation installation, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetInstallationAsync"/> operation reads an installation.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="NotificationHubsInstallation"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<NotificationHubsInstallation> GetInstallationAsync(string installationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="InstallationExistsAsync"/> operation checks whether an installation exists.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when it exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> InstallationExistsAsync(string installationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteInstallationAsync"/> operation deletes an installation, such as when the user signs
    /// out. It does nothing if there is none.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the delete.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeleteInstallationAsync(string installationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AddInstallationTagsAsync"/> operation adds tags to an installation, keeping the ones it has.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="tags">
    /// The tags to add: 1 to 60.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task AddInstallationTagsAsync(string installationId, IEnumerable<string> tags, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveInstallationTagAsync"/> operation removes one tag from an installation.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="tag">
    /// The tag to remove.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RemoveInstallationTagAsync(string installationId, string tag, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateInstallationPushChannelAsync"/> operation replaces the push channel of an installation,
    /// such as after the push service gave the app a new token.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="pushChannel">
    /// The new device token or channel.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task UpdateInstallationPushChannelAsync(string installationId, string pushChannel, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetInstallationTemplateAsync"/> operation adds or replaces one template of an installation.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="templateName">
    /// The name of the template: up to 64 letters, numbers and <c>_ . -</c>.
    /// </param>
    /// <param name="template">
    /// The template body and headers.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetInstallationTemplateAsync(string installationId, string templateName, NotificationHubsInstallationTemplate template, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RemoveInstallationTemplateAsync"/> operation removes one template from an installation.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="templateName">
    /// The name of the template: up to 64 letters, numbers and <c>_ . -</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the change.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task RemoveInstallationTemplateAsync(string installationId, string templateName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PatchInstallationAsync"/> operation applies several changes to an installation in one
    /// request, as JSON Patch operations.
    /// </summary>
    /// <param name="installationId">
    /// The id of the installation.
    /// </param>
    /// <param name="operations">
    /// The operations, such as replacing <c>/userId</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the hub accepts the changes.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task PatchInstallationAsync(string installationId, IEnumerable<PartialUpdateOperation> operations, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetRegistrationAsync"/> operation creates a registration, or replaces the one with its id.
    /// Without an id, the hub gives it one.
    /// </summary>
    /// <typeparam name="T">
    /// The kind of registration, such as <see cref="FcmV1RegistrationDescription"/> or
    /// <see cref="AppleTemplateRegistrationDescription"/>.
    /// </typeparam>
    /// <param name="registration">
    /// The registration.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The registration as stored, with its id and ETag.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<T> SetRegistrationAsync<T>(T registration, CancellationToken cancellationToken = default) where T : RegistrationDescription;

    /// <summary>
    /// The <see cref="GetRegistrationAsync"/> operation reads a registration.
    /// </summary>
    /// <param name="registrationId">
    /// The id of the registration.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="RegistrationDescription"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<RegistrationDescription> GetRegistrationAsync(string registrationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RegistrationExistsAsync"/> operation checks whether a registration exists.
    /// </summary>
    /// <param name="registrationId">
    /// The id of the registration.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// <c>true</c> when it exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> RegistrationExistsAsync(string registrationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRegistrationsAsync"/> operation lists every registration of the hub, page by page.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="RegistrationDescription"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    IAsyncEnumerable<RegistrationDescription> GetRegistrationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRegistrationsByTagAsync"/> operation lists the registrations with a tag, page by page.
    /// </summary>
    /// <param name="tag">
    /// The tag.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="RegistrationDescription"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<RegistrationDescription> GetRegistrationsByTagAsync(string tag, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRegistrationsByChannelAsync"/> operation lists the registrations of a device, page by
    /// page.
    /// </summary>
    /// <param name="pushChannel">
    /// The device token or channel the push service gave the app.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="RegistrationDescription"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<RegistrationDescription> GetRegistrationsByChannelAsync(string pushChannel, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteRegistrationAsync"/> operation deletes a registration. It does nothing if there is
    /// none.
    /// </summary>
    /// <param name="registrationId">
    /// The id of the registration.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when it is deleted.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeleteRegistrationAsync(string registrationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteRegistrationsByChannelAsync"/> operation deletes every registration of a device, such
    /// as one the push service reported as gone.
    /// </summary>
    /// <param name="pushChannel">
    /// The device token or channel the push service gave the app.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when they are deleted.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeleteRegistrationsByChannelAsync(string pushChannel, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SubmitJobAsync"/> operation starts a job that exports every registration to Blob Storage, or
    /// imports registrations from a file there.
    /// </summary>
    /// <param name="job">
    /// The job: its type, the input file for an import, and a writable SAS address of the output container.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="NotificationHubJob"/> with its id.
    /// </returns>
    /// <remarks>
    /// Needs the Standard tier. A repeated request would start a second job, so it is never retried. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<NotificationHubJob> SubmitJobAsync(NotificationHubJob job, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetJobAsync"/> operation reads the progress of a job.
    /// </summary>
    /// <param name="jobId">
    /// The id of the job.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The <see cref="NotificationHubJob"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, tag, identifier or value is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<NotificationHubJob> GetJobAsync(string jobId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetJobsAsync"/> operation lists the jobs of the hub.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// The jobs.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs.
    /// </remarks>
    Task<IReadOnlyList<NotificationHubJob>> GetJobsAsync(CancellationToken cancellationToken = default);
}
