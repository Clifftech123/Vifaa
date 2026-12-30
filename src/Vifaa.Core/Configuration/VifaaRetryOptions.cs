namespace Vifaa;

/// <summary>
/// How the Azure SDK retries a request that failed for a passing reason. The wait grows after each attempt.
/// </summary>
public class VifaaRetryOptions {
    /// <summary>The number of retries after the first attempt. The default is 3.</summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>The wait before the first retry. The default is 1 second.</summary>
    public TimeSpan InitialDelay { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>The longest wait between two attempts. The default is 30 seconds.</summary>
    public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Whether failed requests are retried at all. The default is <c>true</c>.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>A new instance with 3 retries, starting at 1 second. It suits most applications.</summary>
    public static VifaaRetryOptions Default => new VifaaRetryOptions();

    /// <summary>A new instance that never retries, so a failure is reported at once.</summary>
    public static VifaaRetryOptions None => new VifaaRetryOptions { Enabled = false };

    /// <summary>A new instance with 5 retries, starting at half a second and waiting at most 10 seconds.</summary>
    public static VifaaRetryOptions Aggressive => new VifaaRetryOptions {
        MaxRetryAttempts = 5,
        InitialDelay = TimeSpan.FromMilliseconds(500),
        MaxDelay = TimeSpan.FromSeconds(10)
    };

    /// <summary>
    /// The <see cref="Validate"/> operation checks that the limits make sense.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// A limit is negative, or <see cref="MaxDelay"/> is shorter than <see cref="InitialDelay"/>.
    /// </exception>
    public void Validate() {
        if (MaxRetryAttempts < 0) throw new ArgumentException("Retry attempts cannot be negative.", nameof(MaxRetryAttempts));
        if (InitialDelay < TimeSpan.Zero) throw new ArgumentException("The initial delay cannot be negative.", nameof(InitialDelay));
        if (MaxDelay < InitialDelay) throw new ArgumentException("The maximum delay cannot be shorter than the initial delay.", nameof(MaxDelay));
    }
}
