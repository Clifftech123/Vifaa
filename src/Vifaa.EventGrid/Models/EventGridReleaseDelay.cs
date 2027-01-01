namespace Vifaa.EventGrid.Models;

/// <summary>How long a released event waits before it can be received again.</summary>
public enum EventGridReleaseDelay {
    /// <summary>It can be received again at once.</summary>
    None = 0,

    /// <summary>Ten seconds.</summary>
    TenSeconds = 10,

    /// <summary>One minute.</summary>
    OneMinute = 60,

    /// <summary>Ten minutes.</summary>
    TenMinutes = 600,

    /// <summary>One hour.</summary>
    OneHour = 3600
}
