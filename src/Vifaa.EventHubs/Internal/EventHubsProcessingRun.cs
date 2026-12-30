namespace Vifaa.EventHubs.Internal;

/// <summary>
/// One run of the SDK's event processor, from start to stop. It decides when the run ends and what the caller is
/// told: the first failure, or nothing when the caller cancelled.
/// </summary>
internal sealed class EventHubsProcessingRun {
    private static readonly TimeSpan s_checkInterval = TimeSpan.FromSeconds(1);

    private readonly EventProcessorClient _processorClient;
    private readonly Func<EventHubsReceivedEvent, CancellationToken, Task> _eventHandler;
    private readonly Func<EventHubsProcessingError, Task> _errorHandler;
    private readonly CancellationToken _cancellationToken;

    // Faulted by the first failure. Its waiters must not run inside a handler: stopping waits for handlers.
    private readonly TaskCompletionSource<bool> _failed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource<bool> _errorHandlersDone = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly object _gate = new();
    private int _runningErrorHandlers;
    private bool _ended;

    internal EventHubsProcessingRun(EventProcessorClient processorClient,
        Func<EventHubsReceivedEvent, CancellationToken, Task> eventHandler,
        Func<EventHubsProcessingError, Task> errorHandler, CancellationToken cancellationToken) {
        _processorClient = processorClient;
        _eventHandler = eventHandler;
        _errorHandler = errorHandler;
        _cancellationToken = cancellationToken;
    }

    internal async Task RunAsync() {
        if (_cancellationToken.IsCancellationRequested) return;

        AttachHandlers();
        try {
            await EventHubsRequestExecutor.ExecuteAsync(
                () => _processorClient.StartProcessingAsync(_cancellationToken),
                $"Failed to start processing events from '{_processorClient.EventHubName}'.", _cancellationToken).ConfigureAwait(false);
            await WaitForEndAsync().ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_cancellationToken.IsCancellationRequested) {
            // Cancelling is how a run is stopped, also while it is still starting.
        }
        catch (Exception error) {
            _failed.TrySetException(error);
        }

        // Always needed: when starting is cancelled, the SDK leaves the processor running in the background.
        await StopAsync().ConfigureAwait(false);
        await EndErrorHandlersAsync().ConfigureAwait(false);
        if (_failed.Task.IsCompleted) await _failed.Task.ConfigureAwait(false);
    }

    private void AttachHandlers() {
        try {
            _processorClient.ProcessEventAsync += OnEventAsync;
        }
        catch (NotSupportedException error) {
            throw HandlersTaken(error);
        }

        try {
            _processorClient.ProcessErrorAsync += OnErrorAsync;
        }
        catch (NotSupportedException error) {
            _processorClient.ProcessEventAsync -= OnEventAsync;
            throw HandlersTaken(error);
        }
    }

    private static InvalidOperationException HandlersTaken(Exception error) =>
        new("The EventProcessorClient already has handlers. Leave ProcessEventAsync and ProcessErrorAsync unset.", error);

    private async Task WaitForEndAsync() {
        var stoppedBefore = false;
        while (!_cancellationToken.IsCancellationRequested && !_failed.Task.IsCompleted) {
            await Task.WhenAny(_failed.Task, Task.Delay(s_checkInterval, _cancellationToken)).ConfigureAwait(false);

            // The SDK can stop by itself, and not every cause reaches the error handler. Without this check the
            // caller would wait forever. A second look gives an error that explains the stop time to arrive.
            var stopped = !_processorClient.IsRunning;
            if (stopped && stoppedBefore)
                throw new AzureServiceException($"Processing events from '{_processorClient.EventHubName}' stopped unexpectedly.");
            stoppedBefore = stopped;
        }
    }

    private async Task StopAsync() {
        try {
            try {
                // Waits for running handlers and gives up the partitions, so that others can take them at once.
                await _processorClient.StopProcessingAsync(CancellationToken.None).ConfigureAwait(false);
            }
            finally {
                _processorClient.ProcessEventAsync -= OnEventAsync;
                _processorClient.ProcessErrorAsync -= OnErrorAsync;
            }
        }
        catch (Exception error) {
            // Nothing is lost: the partitions become free when the ownership expires.
            await ReportAsync(EventHubsProcessingErrorMapper.ToEventHubsProcessingError(error, "Stop processing", null)).ConfigureAwait(false);
        }
    }

    // The SDK hands over events in groups, and after an exception it carries on with the rest of the group. A later
    // checkpoint would then skip the failed event for good. So nothing is thrown here, and nothing more is handled.
    private async Task OnEventAsync(ProcessEventArgs args) {
        if (!args.HasEvent || _failed.Task.IsCompleted || _cancellationToken.IsCancellationRequested) return;
        // Another consumer has this partition now, and reads the event itself.
        if (args.CancellationToken.IsCancellationRequested) return;

        try {
            await _eventHandler(EventHubsReceivedEventMapper.ToEventHubsReceivedEvent(args), args.CancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (args.CancellationToken.IsCancellationRequested || _cancellationToken.IsCancellationRequested) {
            // The handler stopped because it was asked to, through its own token or the one of the caller, which is
            // cancelled first. Without a checkpoint, the event is read again.
        }
        catch (Exception error) {
            if (!_failed.TrySetException(error))
                await ReportAsync(new EventHubsProcessingError(error, "Handle event", args.Partition.PartitionId)).ConfigureAwait(false);
        }
    }

    private async Task OnErrorAsync(ProcessErrorEventArgs args) {
        var error = EventHubsProcessingErrorMapper.ToEventHubsProcessingError(args.Exception, args.Operation, args.PartitionId);

        // With this reason the SDK stops the processor. Anything else it recovers from by itself.
        if (args.Exception is EventHubsException { Reason: EventHubsException.FailureReason.InvalidClientState } &&
            _failed.TrySetException(error.Exception))
            return;
        await ReportAsync(error).ConfigureAwait(false);
    }

    private async Task ReportAsync(EventHubsProcessingError error) {
        lock (_gate) {
            if (_ended) return;
            _runningErrorHandlers++;
        }

        try {
            await _errorHandler(error).ConfigureAwait(false);
        }
        catch (Exception handlerError) {
            _failed.TrySetException(handlerError);
        }
        finally {
            lock (_gate) {
                _runningErrorHandlers--;
                if (_ended && _runningErrorHandlers == 0) _errorHandlersDone.TrySetResult(true);
            }
        }
    }

    // The SDK does not wait for error handlers. Waiting here means that none runs after the caller has moved on.
    private Task EndErrorHandlersAsync() {
        lock (_gate) {
            _ended = true;
            return _runningErrorHandlers == 0 ? Task.CompletedTask : _errorHandlersDone.Task;
        }
    }
}
