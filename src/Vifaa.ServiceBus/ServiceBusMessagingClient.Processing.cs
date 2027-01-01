namespace Vifaa.ServiceBus;

public partial class ServiceBusMessagingClient {
    /// <inheritdoc/>
    public Task ProcessMessagesAsync(string queueName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        return RunProcessorAsync(() => _serviceBusClient.CreateProcessor(queueName, ToProcessorOptions(options)), messageHandler, errorHandler, cancellationToken);
    }

    /// <inheritdoc/>
    public Task ProcessSubscriptionMessagesAsync(string topicName, string subscriptionName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return RunProcessorAsync(() => _serviceBusClient.CreateProcessor(topicName, subscriptionName, ToProcessorOptions(options)), messageHandler, errorHandler, cancellationToken);
    }

    /// <inheritdoc/>
    public Task ProcessSessionMessagesAsync(string queueName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(queueName, nameof(queueName));
        return RunSessionProcessorAsync(() => _serviceBusClient.CreateSessionProcessor(queueName, ToSessionProcessorOptions(options)), messageHandler, errorHandler, cancellationToken);
    }

    /// <inheritdoc/>
    public Task ProcessSubscriptionSessionMessagesAsync(string topicName, string subscriptionName, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler, Func<ServiceBusProcessingError, Task> errorHandler, ServiceBusProcessingOptions? options = null, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return RunSessionProcessorAsync(() => _serviceBusClient.CreateSessionProcessor(topicName, subscriptionName, ToSessionProcessorOptions(options)), messageHandler, errorHandler, cancellationToken);
    }

    private async Task RunProcessorAsync(Func<ServiceBusProcessor> create, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler,
        Func<ServiceBusProcessingError, Task> errorHandler, CancellationToken cancellationToken) {
        if (messageHandler == null) throw new ArgumentNullException(nameof(messageHandler));
        if (errorHandler == null) throw new ArgumentNullException(nameof(errorHandler));
        ThrowIfDisposed();
        await using var processor = create();
        processor.ProcessMessageAsync += args =>
            messageHandler(new ServiceBusDelivery(args.Message, new ProcessorSettler(args)), args.CancellationToken);
        processor.ProcessErrorAsync += args => errorHandler(ToError(args));
        await RunUntilCancelledAsync(processor.StartProcessingAsync, processor.StopProcessingAsync, processor.EntityPath, cancellationToken).ConfigureAwait(false);
    }

    private async Task RunSessionProcessorAsync(Func<ServiceBusSessionProcessor> create, Func<ServiceBusDelivery, CancellationToken, Task> messageHandler,
        Func<ServiceBusProcessingError, Task> errorHandler, CancellationToken cancellationToken) {
        if (messageHandler == null) throw new ArgumentNullException(nameof(messageHandler));
        if (errorHandler == null) throw new ArgumentNullException(nameof(errorHandler));
        ThrowIfDisposed();
        await using var processor = create();
        processor.ProcessMessageAsync += args =>
            messageHandler(new ServiceBusDelivery(args.Message, new SessionProcessorSettler(args)), args.CancellationToken);
        processor.ProcessErrorAsync += args => errorHandler(ToError(args));
        await RunUntilCancelledAsync(processor.StartProcessingAsync, processor.StopProcessingAsync, processor.EntityPath, cancellationToken).ConfigureAwait(false);
    }

    // Processing runs until the caller cancels; stopping then waits for the handlers that are still running.
    private static async Task RunUntilCancelledAsync(Func<CancellationToken, Task> start, Func<CancellationToken, Task> stop, string entityPath, CancellationToken cancellationToken) {
        await ServiceBusRequestExecutor.ExecuteAsync(() => start(cancellationToken), $"Failed to start processing '{entityPath}'.").ConfigureAwait(false);
        try {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
        }
        finally {
            await ServiceBusRequestExecutor.ExecuteAsync(() => stop(CancellationToken.None), $"Failed to stop processing '{entityPath}'.").ConfigureAwait(false);
        }
    }

    private static ServiceBusProcessingError ToError(ProcessErrorEventArgs args) {
        var exception = args.Exception is ServiceBusException failure
            ? new AzureServiceException($"Processing '{args.EntityPath}' failed.", failure.Reason.ToString(), null, failure)
            : args.Exception;
        return new ServiceBusProcessingError(exception, args.ErrorSource.ToString(), args.EntityPath);
    }

    private static ServiceBusProcessorOptions ToProcessorOptions(ServiceBusProcessingOptions? options) {
        options ??= new ServiceBusProcessingOptions();
        options.Validate();
        return new ServiceBusProcessorOptions {
            MaxConcurrentCalls = options.MaxConcurrentCalls,
            AutoCompleteMessages = options.AutoCompleteMessages,
            MaxAutoLockRenewalDuration = options.MaxAutoLockRenewalDuration,
            PrefetchCount = options.PrefetchCount
        };
    }

    private static ServiceBusSessionProcessorOptions ToSessionProcessorOptions(ServiceBusProcessingOptions? options) {
        options ??= new ServiceBusProcessingOptions();
        options.Validate();
        var sessionOptions = new ServiceBusSessionProcessorOptions {
            MaxConcurrentCallsPerSession = options.MaxConcurrentCalls,
            MaxConcurrentSessions = options.MaxConcurrentSessions,
            AutoCompleteMessages = options.AutoCompleteMessages,
            MaxAutoLockRenewalDuration = options.MaxAutoLockRenewalDuration,
            PrefetchCount = options.PrefetchCount
        };
        if (options.SessionIdleTimeout != null) sessionOptions.SessionIdleTimeout = options.SessionIdleTimeout;
        return sessionOptions;
    }
}
