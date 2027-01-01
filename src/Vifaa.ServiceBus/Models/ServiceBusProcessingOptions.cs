namespace Vifaa.ServiceBus.Models;

/// <summary>How messages are processed in the background.</summary>
public class ServiceBusProcessingOptions {
    /// <summary>How many messages are handled at once. The default is 1. With sessions, the count is per session.</summary>
    public int MaxConcurrentCalls { get; set; } = 1;

    /// <summary>
    /// Whether a message is completed when its handler returns without an exception. The default is <c>true</c>.
    /// A message whose handler throws is abandoned, so it is delivered again.
    /// </summary>
    public bool AutoCompleteMessages { get; set; } = true;

    /// <summary>How long the lock of a message being handled is renewed for. The default is 5 minutes.</summary>
    public TimeSpan MaxAutoLockRenewalDuration { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>How many messages to fetch ahead of the handlers. The default, 0, fetches none ahead.</summary>
    public int PrefetchCount { get; set; }

    /// <summary>With sessions, how many sessions are handled at once. The default is 8.</summary>
    public int MaxConcurrentSessions { get; set; } = 8;

    /// <summary>
    /// With sessions, how long to wait for the next message of a session before moving to another. <c>null</c>, the
    /// default, lets the Azure SDK decide.
    /// </summary>
    public TimeSpan? SessionIdleTimeout { get; set; }

    internal void Validate() {
        if (MaxConcurrentCalls < 1) throw new ArgumentOutOfRangeException(nameof(MaxConcurrentCalls), "Use at least 1.");
        if (MaxConcurrentSessions < 1) throw new ArgumentOutOfRangeException(nameof(MaxConcurrentSessions), "Use at least 1.");
        if (PrefetchCount < 0) throw new ArgumentOutOfRangeException(nameof(PrefetchCount), "Use 0 or more.");
        if (MaxAutoLockRenewalDuration < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(MaxAutoLockRenewalDuration), "Use zero or more.");
        if (SessionIdleTimeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(SessionIdleTimeout), "Use a positive time.");
    }
}
