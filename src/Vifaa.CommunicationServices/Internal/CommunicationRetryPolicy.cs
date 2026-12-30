using Azure.Core;
using Azure.Core.Pipeline;

namespace Vifaa.CommunicationServices.Internal;

/// <summary>
/// Retries reads only. Sending is a POST, and a repeated POST can send a second email or SMS message.
/// </summary>
internal sealed class CommunicationRetryPolicy : RetryPolicy {
    private CommunicationRetryPolicy(int maxRetries, DelayStrategy delayStrategy) : base(maxRetries, delayStrategy) {
    }

    internal static void Apply(ClientOptions options, VifaaRetryOptions retry) {
        if (!retry.Enabled) {
            options.Retry.MaxRetries = 0;
            return;
        }

        retry.Validate();
        options.RetryPolicy = new CommunicationRetryPolicy(Math.Min(retry.MaxRetryAttempts, 100),
            DelayStrategy.CreateExponentialDelayStrategy(Limit(retry.InitialDelay), Limit(retry.MaxDelay)));
    }

    protected override bool ShouldRetry(HttpMessage message, Exception? exception) =>
        IsRead(message) && base.ShouldRetry(message, exception);

    protected override ValueTask<bool> ShouldRetryAsync(HttpMessage message, Exception? exception) =>
        IsRead(message) ? base.ShouldRetryAsync(message, exception) : new ValueTask<bool>(false);

    private static bool IsRead(HttpMessage message) => message.Request.Method == RequestMethod.Get;

    // A very long delay cannot be waited for by the runtime.
    private static TimeSpan Limit(TimeSpan delay) => delay > TimeSpan.FromMinutes(5) ? TimeSpan.FromMinutes(5) : delay;
}
