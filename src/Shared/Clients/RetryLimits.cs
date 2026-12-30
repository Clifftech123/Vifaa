#nullable enable
using System;

namespace Vifaa;

/// <summary>Keeps retry settings within what the Azure SDK clients accept.</summary>
internal static class RetryLimits {
    private const int MaxRetryAttempts = 100;
    private static readonly TimeSpan s_minDelay = TimeSpan.FromMilliseconds(1);
    // A very long wait cannot be timed and would end in an error.
    private static readonly TimeSpan s_maxDelay = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Returns the same settings with at most 100 retries, and delays from one millisecond to five minutes.
    /// </summary>
    /// <param name="retry">The retry settings of the application. Retries must be enabled.</param>
    /// <exception cref="ArgumentException">A retry limit is invalid.</exception>
    internal static VifaaRetryOptions WithinSdkLimits(this VifaaRetryOptions retry) {
        retry.Validate();
        return new VifaaRetryOptions {
            MaxRetryAttempts = Math.Min(retry.MaxRetryAttempts, MaxRetryAttempts),
            InitialDelay = Limit(retry.InitialDelay),
            MaxDelay = Limit(retry.MaxDelay)
        };
    }

    private static TimeSpan Limit(TimeSpan delay) =>
        delay < s_minDelay ? s_minDelay : delay > s_maxDelay ? s_maxDelay : delay;
}
