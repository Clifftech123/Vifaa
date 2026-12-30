using Azure.Core.Pipeline;
using Azure.Storage.Queues;

namespace Vifaa.Queues.Tests.Unit;

[Trait("Category", "Unit")]
public class FailureTests {
    [Fact]
    public async Task AnUnreachableServiceThrowsTheStorageException() {
        // Nothing listens on port 1, so every attempt fails before reaching a service.
        var queues = new QueueStorageClient(
            StorageOptions.CreateFromConnectionString(
                "DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=a2V5;QueueEndpoint=http://127.0.0.1:1/devstoreaccount1;"),
            new VifaaRetryOptions { MaxRetryAttempts = 1, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.Zero });

        await Assert.ThrowsAsync<AzureStorageException>(() => queues.QueueExistsAsync("orders"));
    }

    [Fact]
    public async Task AServiceThatNeverAnswersThrowsTheStorageException() =>
        await Assert.ThrowsAsync<AzureStorageException>(() => Silent(retries: 1).QueueExistsAsync("orders"));

    [Fact]
    public async Task ATimeoutWithoutRetriesAlsoThrowsTheStorageException() {
        var error = await Assert.ThrowsAsync<AzureStorageException>(() => Silent(retries: 0).QueueExistsAsync("orders"));

        Assert.Equal(0, error.StatusCode);
    }

    [Fact]
    public async Task CancellingIsStillReportedAsCancellation() {
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => Silent(retries: 0, timeout: TimeSpan.FromMinutes(1)).QueueExistsAsync("orders", cancellation.Token));
    }

    [Fact]
    public async Task AFailedSignInThrowsTheStorageException() {
        var options = new QueueClientOptions { Transport = new HttpClientTransport(new HttpClient(new CannotSignIn())) };
        options.Retry.MaxRetries = 0;
        var queues = QueueStorageClient.FromClient(new QueueServiceClient("UseDevelopmentStorage=true", options));

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => queues.QueueExistsAsync("orders"));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }

    private sealed class CannotSignIn : HttpMessageHandler {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new Azure.Identity.AuthenticationFailedException("no identity");
    }

    private static QueueStorageClient Silent(int retries, TimeSpan? timeout = null) {
        var options = new QueueClientOptions { Transport = new HttpClientTransport(new HttpClient(new NeverAnswers())) };
        options.Retry.MaxRetries = retries;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.NetworkTimeout = timeout ?? TimeSpan.FromMilliseconds(50);
        return QueueStorageClient.FromClient(new QueueServiceClient("UseDevelopmentStorage=true", options));
    }

    private sealed class NeverAnswers : HttpMessageHandler {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new InvalidOperationException("Unreachable.");
        }
    }
}

