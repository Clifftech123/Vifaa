using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Vifaa.EventHubs.Tests.Unit;

/// <summary>The real client against the SDK's processor with its connection replaced. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class ProcessingTests {
    private static readonly TimeSpan s_limit = TimeSpan.FromSeconds(20);

    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly Mock<BlobContainerClient> _container = new();
    private readonly Mock<BlobClient> _checkpointBlob = new();
    private readonly List<string> _checkpoints = [];
    private readonly List<EventHubsProcessingError> _errors = [];
    private readonly CancellationTokenSource _stop = new();
    private readonly StandInProcessorClient _sdk;

    public ProcessingTests() {
        _container.Setup(x => x.GetBlobClient(It.IsAny<string>())).Returns(_checkpointBlob.Object);
        _checkpointBlob.Setup(x => x.SetMetadataAsync(It.IsAny<IDictionary<string, string>>(), null, It.IsAny<CancellationToken>()))
            .Callback<IDictionary<string, string>, BlobRequestConditions, CancellationToken>(
                (metadata, _, _) => _checkpoints.Add(metadata["sequencenumber"]))
            .ReturnsAsync(Response.FromValue(BlobsModelFactory.BlobInfo(default, default), Mock.Of<Response>()));
        _sdk = new StandInProcessorClient(_container.Object);
    }

    private static EventData Event(long number, string body = "order") =>
        EventHubsModelFactory.EventData(BinaryData.FromString(body), partitionKey: "customer-7", sequenceNumber: number, offsetString: $"{number}00");

    private Task LogAsync(EventHubsProcessingError error) {
        lock (_errors) _errors.Add(error);
        return Task.CompletedTask;
    }

    private async Task<Task> StartAsync(Func<EventHubsReceivedEvent, CancellationToken, Task> eventHandler,
        Func<EventHubsProcessingError, Task>? errorHandler = null) {
        var run = EventHubsProcessingClient.FromClient(_sdk).ProcessEventsAsync(eventHandler, errorHandler ?? LogAsync, _stop.Token);
        await _sdk.Started.Task.WaitAsync(s_limit);
        return run;
    }

    [Fact]
    public async Task AnEventArrivesWithItsDetailsAndIsCheckpointedWhenAsked() {
        var text = _faker.Commerce.ProductName();
        var received = new List<EventHubsReceivedEvent>();
        var run = await StartAsync(async (receivedEvent, _) => {
            received.Add(receivedEvent);
            if (receivedEvent.SequenceNumber == 6) await receivedEvent.CheckpointAsync();
        });

        await _sdk.DeliverAsync("3", Event(5, text), Event(6));
        await _stop.CancelAsync();
        await run.WaitAsync(s_limit);

        Assert.Equal((text, "3", "customer-7", 5L, "500"),
            (received[0].Body.ToString(), received[0].PartitionId, received[0].PartitionKey, received[0].SequenceNumber, received[0].Offset));
        Assert.Equal(["6"], _checkpoints);
        Assert.Empty(_errors);
        Assert.Equal(1, _sdk.Stops);
    }

    [Fact]
    public async Task AFailedEventIsNotSkippedByALaterCheckpoint() {
        var failure = new InvalidOperationException("no such order");
        var handled = new List<long>();
        var run = await StartAsync(async (receivedEvent, _) => {
            handled.Add(receivedEvent.SequenceNumber);
            if (receivedEvent.SequenceNumber == 2) throw failure;
            await receivedEvent.CheckpointAsync();
        });

        await _sdk.DeliverAsync("0", Event(1), Event(2), Event(3));
        await _sdk.DeliverAsync("1", Event(8));

        Assert.Same(failure, await Assert.ThrowsAsync<InvalidOperationException>(() => run.WaitAsync(s_limit)));
        Assert.Equal([1, 2], handled);
        Assert.Equal(["1"], _checkpoints);
        Assert.Equal(1, _sdk.Stops);
    }

    [Fact]
    public async Task ASecondHandlerFailureGoesToTheErrorHandler() {
        var bothRunning = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstFailed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var run = await StartAsync(async (receivedEvent, _) => {
            if (receivedEvent.PartitionId == "0") {
                await bothRunning.Task;
                throw new InvalidOperationException("first");
            }
            bothRunning.SetResult();
            await firstFailed.Task;
            throw new FormatException("second");
        });

        var first = _sdk.DeliverAsync("0", Event(1));
        var second = _sdk.DeliverAsync("1", Event(1));
        await first.WaitAsync(s_limit);
        firstFailed.SetResult();
        await second.WaitAsync(s_limit);

        await Assert.ThrowsAsync<InvalidOperationException>(() => run.WaitAsync(s_limit));
        var error = Assert.Single(_errors);
        Assert.IsType<FormatException>(error.Exception);
        Assert.Equal("1", error.PartitionId);
    }

    [Fact]
    public async Task AHandlerTimeoutIsAFailureAndNotACleanStop() {
        var run = await StartAsync((_, _) => throw new TaskCanceledException("the database timed out"));

        await _sdk.DeliverAsync("0", Event(1));

        await Assert.ThrowsAsync<TaskCanceledException>(() => run.WaitAsync(s_limit));
    }

    [Fact]
    public async Task CancellingWaitsForTheRunningHandlerWhichCanStillCheckpoint() {
        var handling = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var handled = 0;
        var run = await StartAsync(async (receivedEvent, _) => {
            handled++;
            handling.SetResult();
            await finish.Task;
            await receivedEvent.CheckpointAsync();
        });

        _ = _sdk.DeliverAsync("0", Event(1), Event(2));
        await handling.Task.WaitAsync(s_limit);
        await _stop.CancelAsync();
        await Task.Delay(100);
        Assert.False(run.IsCompleted);
        finish.SetResult();
        await run.WaitAsync(s_limit);

        Assert.Equal(1, handled);
        Assert.Equal(["1"], _checkpoints);
    }

    [Fact]
    public async Task AHandlerThatObeysItsTokenStopsCleanly() {
        var handling = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var run = await StartAsync(async (_, cancellationToken) => {
            handling.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
        });

        _ = _sdk.DeliverAsync("0", Event(1));
        await handling.Task.WaitAsync(s_limit);
        await _stop.CancelAsync();
        await run.WaitAsync(s_limit);

        Assert.Empty(_checkpoints);
        Assert.Empty(_errors);
    }

    [Fact]
    public async Task AHandlerThatObeysTheTokenOfTheCallerStopsCleanly() {
        var handling = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var run = await StartAsync(async (_, _) => {
            handling.SetResult();
            await Task.Delay(Timeout.Infinite, _stop.Token);
        });

        var delivery = _sdk.DeliverAsync("0", Event(1));
        await handling.Task.WaitAsync(s_limit);
        await _stop.CancelAsync();
        await run.WaitAsync(s_limit);
        await delivery.WaitAsync(s_limit);

        Assert.Empty(_checkpoints);
        Assert.Empty(_errors);
    }

    [Fact]
    public async Task ACheckpointThatTimesOutOnEveryAttemptIsAnAzureServiceException() {
        var timeouts = new AggregateException("Retry failed.", new TaskCanceledException(), new TaskCanceledException());
        _checkpointBlob.Setup(x => x.SetMetadataAsync(It.IsAny<IDictionary<string, string>>(), null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(timeouts);
        var run = await StartAsync((receivedEvent, _) => receivedEvent.CheckpointAsync());

        await _sdk.DeliverAsync("0", Event(1));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => run.WaitAsync(s_limit));
        Assert.Same(timeouts, error.InnerException);
    }

    [Fact]
    public async Task AFailureThatReadingRecoversFromGoesToTheErrorHandler() {
        var original = new EventHubsException(true, "orders", EventHubsException.FailureReason.ServiceCommunicationProblem);
        var run = await StartAsync((_, _) => Task.CompletedTask);

        await _sdk.RaiseErrorAsync(original, "2");
        Assert.False(run.IsCompleted);
        await _stop.CancelAsync();
        await run.WaitAsync(s_limit);

        var error = Assert.Single(_errors);
        var exception = Assert.IsType<AzureServiceException>(error.Exception);
        Assert.Equal(("ServiceCommunicationProblem", "2", "Receive"), (exception.ErrorCode, error.PartitionId, error.Operation));
        Assert.Same(original, exception.InnerException);
    }

    [Fact]
    public async Task ThrowingFromTheErrorHandlerStopsProcessing() {
        var run = await StartAsync((_, _) => Task.CompletedTask, error => throw error.Exception);

        await _sdk.RaiseErrorAsync(new UnauthorizedAccessException("role removed"));

        var thrown = await Assert.ThrowsAsync<AzureServiceException>(() => run.WaitAsync(s_limit));
        Assert.Equal("Unauthorized", thrown.ErrorCode);
        Assert.Equal(1, _sdk.Stops);
    }

    [Fact]
    public async Task AFailureThatEndsTheProcessorIsThrown() {
        var run = await StartAsync((_, _) => Task.CompletedTask);

        await _sdk.RaiseErrorAsync(new EventHubsException(false, "orders", EventHubsException.FailureReason.InvalidClientState));

        var thrown = await Assert.ThrowsAsync<AzureServiceException>(() => run.WaitAsync(s_limit));
        Assert.Equal("InvalidClientState", thrown.ErrorCode);
    }

    [Fact]
    public async Task AProcessorThatStopsByItselfDoesNotLeaveYouWaiting() {
        var run = await StartAsync((_, _) => Task.CompletedTask);

        _sdk.StopByItself();

        var thrown = await Assert.ThrowsAsync<AzureServiceException>(() => run.WaitAsync(s_limit));
        Assert.Contains("stopped unexpectedly", thrown.Message);
    }

    [Fact]
    public async Task AMissingContainerIsReportedWithItsCode() {
        // This is how the SDK's checkpoint store reports it: the code is only on the inner error.
        _checkpointBlob.Setup(x => x.SetMetadataAsync(It.IsAny<IDictionary<string, string>>(), null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(404, "gone", "ContainerNotFound", null));
        _checkpointBlob.Setup(x => x.UploadAsync(It.IsAny<Stream>(), null, It.IsAny<IDictionary<string, string>>(), null, null, null, default, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(404, "gone", "ContainerNotFound", null));
        var run = await StartAsync((receivedEvent, _) => receivedEvent.CheckpointAsync());

        await _sdk.DeliverAsync("0", Event(1));

        var thrown = await Assert.ThrowsAsync<AzureServiceException>(() => run.WaitAsync(s_limit));
        Assert.Equal(("ContainerNotFound", 404), (thrown.ErrorCode, thrown.StatusCode));
    }

    [Fact]
    public async Task AFailureToStartIsThrownAndTheProcessorIsStopped() {
        _sdk.OnStart = _ => throw new AggregateException(new RequestFailedException(403, "no role", "AuthorizationPermissionMismatch", null));

        var thrown = await Assert.ThrowsAsync<AzureServiceException>(() => EventHubsProcessingClient.FromClient(_sdk)
            .ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, _stop.Token).WaitAsync(s_limit));

        Assert.Equal(("AuthorizationPermissionMismatch", 403), (thrown.ErrorCode, thrown.StatusCode));
        Assert.Equal(1, _sdk.Stops);
    }

    [Fact]
    public async Task AFailedSignInIsAnAzureServiceException() {
        _sdk.OnStart = _ => throw new AggregateException(new Azure.Identity.AuthenticationFailedException("no identity"));

        var thrown = await Assert.ThrowsAsync<AzureServiceException>(() => EventHubsProcessingClient.FromClient(_sdk)
            .ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, _stop.Token).WaitAsync(s_limit));

        Assert.Equal("AuthenticationFailed", thrown.ErrorCode);
    }

    [Fact]
    public async Task CancellingWhileStartingStillStopsTheProcessor() {
        _sdk.OnStart = async cancellationToken => {
            await _stop.CancelAsync();
            await Task.Delay(Timeout.Infinite, cancellationToken);
        };

        await EventHubsProcessingClient.FromClient(_sdk)
            .ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, _stop.Token).WaitAsync(s_limit);

        Assert.Equal(1, _sdk.Stops);
    }

    [Fact]
    public async Task AnAlreadyCancelledTokenStartsNothing() {
        await _stop.CancelAsync();

        await EventHubsProcessingClient.FromClient(_sdk).ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, _stop.Token);

        Assert.Equal(0, _sdk.Stops);
        Assert.False(_sdk.Started.Task.IsCompleted);
    }

    [Fact]
    public async Task AFailureToStopGoesToTheErrorHandler() {
        _sdk.StopFailure = new RequestFailedException(503, "busy", "ServerBusy", null);
        var run = await StartAsync((_, _) => Task.CompletedTask);

        await _stop.CancelAsync();
        await run.WaitAsync(s_limit);

        Assert.Equal("ServerBusy", Assert.IsType<AzureServiceException>(Assert.Single(_errors).Exception).ErrorCode);
    }

    [Fact]
    public async Task OneClientProcessesOnceAtATimeAndCanStartAgain() {
        var client = EventHubsProcessingClient.FromClient(_sdk);
        using var firstStop = new CancellationTokenSource();
        var run = client.ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, firstStop.Token);

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync));
        await firstStop.CancelAsync();
        await run.WaitAsync(s_limit);

        await _stop.CancelAsync();
        await client.ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, _stop.Token);
    }

    [Fact]
    public async Task AnSdkClientWithHandlersOfItsOwnIsLeftAlone() {
        _sdk.ProcessErrorAsync += _ => Task.CompletedTask;

        await Assert.ThrowsAsync<InvalidOperationException>(() => EventHubsProcessingClient.FromClient(_sdk)
            .ProcessEventsAsync((_, _) => Task.CompletedTask, LogAsync, _stop.Token));

        Assert.Equal(0, _sdk.Stops);
        _sdk.ProcessEventAsync += _ => Task.CompletedTask; // Fails if the client left its own handler behind.
    }

    [Fact]
    public async Task ModelsCanBeMadeForTests() {
        var checkpointed = false;
        var receivedEvent = EventHubsReceivedEvent.Create(BinaryData.FromString("order"), "4", 9, checkpoint: _ => {
            checkpointed = true;
            return Task.CompletedTask;
        });
        await receivedEvent.CheckpointAsync();
        await EventHubsReceivedEvent.Create(BinaryData.FromString("order")).CheckpointAsync();

        Assert.True(checkpointed);
        Assert.Equal(("order", "4", 9L), (receivedEvent.Body.ToString(), receivedEvent.PartitionId, receivedEvent.SequenceNumber));
        Assert.Equal("Receive", EventHubsProcessingError.Create(new TimeoutException(), "Receive").Operation);
    }

    [Fact]
    public async Task BadArgumentsAreRejected() {
        var client = EventHubsProcessingClient.FromClient(_sdk);

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.ProcessEventsAsync(null!, LogAsync));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.ProcessEventsAsync((_, _) => Task.CompletedTask, null!));
        Assert.Throws<ArgumentNullException>(() => EventHubsProcessingClient.FromClient(null!));
        Assert.Throws<ArgumentNullException>(() => EventHubsReceivedEvent.Create(null!));
        Assert.Throws<ArgumentNullException>(() => EventHubsProcessingError.Create(null!, "Receive"));
    }
}
