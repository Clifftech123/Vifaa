namespace Vifaa.Queues;

/// <summary>
/// Works with Azure Queue Storage: queues, their metadata and access policies, sending, receiving, updating and
/// deleting messages, service settings and shared access signatures.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa(...).AddQueueStorage()</c> and inject this interface.</para>
/// <para>Failed requests to Azure throw <see cref="AzureStorageException"/>, which carries the HTTP status and the Azure error code.</para>
/// <para>See <see href="https://learn.microsoft.com/azure/storage/queues/storage-queues-introduction">Introduction to Azure Queue Storage</see>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/queues.md">the Vifaa Queues guide</see>.</para>
/// </remarks>
public interface IQueueStorageClient {
    /// <summary>
    /// The <see cref="GetQueuesAsync"/> operation returns an async sequence of the names of the queues in the
    /// storage account. Use <c>await foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the queue names, fetched from Azure page by page as you read
    /// them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    IAsyncEnumerable<string> GetQueuesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="CreateQueueIfNotExistsAsync"/> operation creates a queue, if it does not already exist.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue was created; <c>false</c> if it already existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<bool> CreateQueueIfNotExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteQueueAsync"/> operation deletes a queue and every message in it, if the queue
    /// exists. Azure can take a while to finish. Until then, a queue with the same name cannot be created.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<bool> DeleteQueueAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueueExistsAsync"/> operation checks whether a queue exists in the storage account.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the queue exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<bool> QueueExistsAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetApproximateMessageCountAsync"/> operation returns roughly how many messages a queue
    /// holds. Azure does not promise an exact number. It includes messages that are hidden for now.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="int"/> with the approximate number of messages.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task<int> GetApproximateMessageCountAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendMessageAsync(string, string, TimeSpan?, TimeSpan?, CancellationToken)"/> operation
    /// adds a text message to a queue. A message can be up to 64 KiB.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageText">
    /// The text of the message.
    /// </param>
    /// <param name="visibilityTimeout">
    /// Optional. How long until the message can be received. It can be received at once when this is not set.
    /// </param>
    /// <param name="timeToLive">
    /// Optional. How long the message is kept. The default is 7 days.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueMessageReceipt"/> that can be used to update or delete the message.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueMessageReceipt> SendMessageAsync(string queueName, string messageText, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendMessageAsync(string, byte[], TimeSpan?, TimeSpan?, CancellationToken)"/> operation
    /// adds binary content to a queue. The bytes are stored as Base64 text, which counts towards the 64 KiB
    /// limit. Read them back with <see cref="QueueMessageDetails.GetBytes"/>.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="content">
    /// The bytes to send.
    /// </param>
    /// <param name="visibilityTimeout">
    /// Optional. How long until the message can be received. It can be received at once when this is not set.
    /// </param>
    /// <param name="timeToLive">
    /// Optional. How long the message is kept. The default is 7 days.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueMessageReceipt"/> that can be used to update or delete the message.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueMessageReceipt> SendMessageAsync(string queueName, byte[] content, TimeSpan? visibilityTimeout = null, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendMessagesAsync"/> operation adds several text messages to a queue, one at a time. The
    /// work stops at the first failure. Messages sent before it stay in the queue, and the exception says how
    /// many there were.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageTexts">
    /// The texts of the messages.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of <see cref="QueueMessageReceipt"/> values, one for each message, in order.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<QueueMessageReceipt>> SendMessagesAsync(string queueName, IEnumerable<string> messageTexts, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReceiveMessagesAsync"/> operation takes messages from the front of a queue and hides them
    /// from other receivers. Delete each message once you have handled it. If you do not, it can be received
    /// again when the visibility timeout ends.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return, from 1 to 32. The default is 1.
    /// </param>
    /// <param name="visibilityTimeout">
    /// Optional. How long the messages stay hidden. The default is 30 seconds.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the messages, which is empty when none can be received.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxMessages"/> is not between 1 and 32.
    /// </exception>
    Task<IReadOnlyList<QueueMessageDetails>> ReceiveMessagesAsync(string queueName, int maxMessages = 1, TimeSpan? visibilityTimeout = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PeekMessagesAsync"/> operation reads messages at the front of a queue without hiding
    /// them. Peeked messages have no pop receipt, so they cannot be updated or deleted.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="maxMessages">
    /// The most messages to return, from 1 to 32. The default is 1.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A list of the messages, which is empty when there are none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxMessages"/> is not between 1 and 32.
    /// </exception>
    Task<IReadOnlyList<QueueMessageDetails>> PeekMessagesAsync(string queueName, int maxMessages = 1, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteMessageAsync"/> operation removes a message that you received.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageId">
    /// The <see cref="QueueMessageDetails.MessageId"/> of the message.
    /// </param>
    /// <param name="popReceipt">
    /// The <see cref="QueueMessageDetails.PopReceipt"/> returned when the message was received, or by the last update.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or receipt is <c>null</c>, empty or not valid.
    /// </exception>
    Task DeleteMessageAsync(string queueName, string messageId, string popReceipt, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpdateMessageAsync"/> operation replaces the text of a received message and sets how long
    /// it stays hidden. Use it to keep a message hidden while long work continues. The old pop receipt stops
    /// working.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="messageId">
    /// The <see cref="QueueMessageDetails.MessageId"/> of the message.
    /// </param>
    /// <param name="popReceipt">
    /// The <see cref="QueueMessageDetails.PopReceipt"/> returned when the message was received, or by the last update.
    /// </param>
    /// <param name="messageText">
    /// The new text of the message.
    /// </param>
    /// <param name="visibilityTimeout">
    /// How long the message stays hidden from now.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueMessageReceipt"/> with the new pop receipt.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or receipt is <c>null</c>, empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<QueueMessageReceipt> UpdateMessageAsync(string queueName, string messageId, string popReceipt, string messageText, TimeSpan visibilityTimeout, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ClearMessagesAsync"/> operation deletes every message in a queue. This cannot be undone.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue: 3 to 63 lowercase letters, numbers and hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is <c>null</c>, empty or not a name that Azure accepts.
    /// </exception>
    Task ClearMessagesAsync(string queueName, CancellationToken cancellationToken = default);

    // Queue settings

    /// <summary>
    /// The <see cref="GetQueueMetadataAsync"/> operation returns the metadata of a queue.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IDictionary{TKey, TValue}"/> of the metadata, whose keys ignore case.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IDictionary<string, string>> GetQueueMetadataAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetQueueMetadataAsync"/> operation replaces the metadata of a queue.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="metadata">
    /// The name and value pairs to store. They replace all existing metadata; pass an empty dictionary to clear it.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetQueueMetadataAsync(string queueName, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetQueueAccessPolicyAsync"/> operation returns the stored access policies of a queue, which
    /// shared access signatures can refer to.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="QueueSignedIdentifier"/>, one for each policy.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<QueueSignedIdentifier>> GetQueueAccessPolicyAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetQueueAccessPolicyAsync"/> operation replaces the stored access policies of a queue.
    /// Changing or removing a policy changes or revokes every signature made from it.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="policies">
    /// Up to 5 policies, each with an id and its permissions and times. An empty list removes them all.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// A new policy can take up to 30 seconds to apply. An <see cref="AzureStorageException"/> will be thrown if a
    /// failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetQueueAccessPolicyAsync(string queueName, IEnumerable<QueueSignedIdentifier> policies, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetServicePropertiesAsync"/> operation returns the Queue service settings of the account:
    /// logging, metrics and CORS rules.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueServiceProperties"/> with the settings.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    Task<QueueServiceProperties> GetServicePropertiesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SetServicePropertiesAsync"/> operation replaces the Queue service settings of the account.
    /// Read them with <see cref="GetServicePropertiesAsync"/>, change them, then pass them here.
    /// </summary>
    /// <param name="properties">
    /// The settings. A setting left <c>null</c> keeps its current value.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and
    /// the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name or another argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SetServicePropertiesAsync(QueueServiceProperties properties, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetServiceStatisticsAsync"/> operation returns the state of geo-replication to the secondary
    /// region, and when the secondary was last in sync.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="QueueServiceStatistics"/> with the replication state.
    /// </returns>
    /// <remarks>
    /// Only an account with read access to the secondary region (RA-GRS or RA-GZRS) has statistics, and the client
    /// must use the secondary address. An <see cref="AzureStorageException"/> will be thrown if a failure occurs.
    /// It carries the HTTP status and the Azure error code.
    /// </remarks>
    Task<QueueServiceStatistics> GetServiceStatisticsAsync(CancellationToken cancellationToken = default);

    // Shared access signatures

    /// <summary>
    /// The <see cref="GenerateQueueSasUri"/> operation creates a link that gives access to one queue, without an
    /// account key, until it expires. No request is sent.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default, <see cref="QueueAccessPermissions.Read"/>, lets it peek.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the queue with the signature. HTTPS only, except for the local emulator.
    /// </returns>
    /// <remarks>
    /// Anyone with the link has the access, so keep it short-lived. An <see cref="AzureStorageException"/> will be
    /// thrown if a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateQueueSasUri(string queueName, TimeSpan expiresIn, QueueAccessPermissions permissions = QueueAccessPermissions.Read);

    /// <summary>
    /// The <see cref="GenerateAccountSasUri"/> operation creates a link that gives access to the Queue service of
    /// the whole account. No request is sent.
    /// </summary>
    /// <param name="expiresIn">
    /// How long the link works, counted from now.
    /// </param>
    /// <param name="permissions">
    /// What the link allows, such as <see cref="AccountSasPermissions.Read"/> |
    /// <see cref="AccountSasPermissions.Process"/>.
    /// </param>
    /// <param name="resourceTypes">
    /// What the link reaches: the service, queues (<see cref="AccountSasResourceTypes.Container"/>), or messages
    /// (<see cref="AccountSasResourceTypes.Object"/>).
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the Queue service with the signature.
    /// </returns>
    /// <remarks>
    /// It is the widest link there is. Prefer a queue link when one is enough. An
    /// <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status and the
    /// Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The client does not sign in with the account key.
    /// </exception>
    Uri GenerateAccountSasUri(TimeSpan expiresIn, AccountSasPermissions permissions, AccountSasResourceTypes resourceTypes);

    /// <summary>
    /// The <see cref="GenerateQueueUserDelegationSasUriAsync"/> operation creates a link to one queue signed with a
    /// key from Microsoft Entra ID instead of the account key, for a client that signs in with an identity.
    /// </summary>
    /// <param name="queueName">
    /// The name of the queue.
    /// </param>
    /// <param name="expiresIn">
    /// How long the link works, counted from now: at most 7 days.
    /// </param>
    /// <param name="permissions">
    /// Optional. What the link allows. The default, <see cref="QueueAccessPermissions.Read"/>, lets it peek.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Uri"/> to the queue with the signature.
    /// </returns>
    /// <remarks>
    /// The identity needs a role that can get a user delegation key, such as Storage Queue Data Contributor, and
    /// the link grants no more than that identity may do. An <see cref="AzureStorageException"/> will be thrown if
    /// a failure occurs. It carries the HTTP status and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The queue name is not valid, or no permission was given.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="expiresIn"/> is not positive, or more than 7 days.
    /// </exception>
    Task<Uri> GenerateQueueUserDelegationSasUriAsync(string queueName, TimeSpan expiresIn, QueueAccessPermissions permissions = QueueAccessPermissions.Read, CancellationToken cancellationToken = default);
}
