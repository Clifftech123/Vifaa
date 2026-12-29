#nullable enable
using Azure.Core;

namespace Vifaa;

/// <summary>Applies Vifaa settings to the options of an Azure SDK client.</summary>
internal static class ClientOptionsExtensions {
    /// <summary>Tells the Azure SDK how to retry failed requests.</summary>
    /// <param name="clientOptions">The options of the client being created.</param>
    /// <param name="retry">The retry settings to apply.</param>
    /// <exception cref="ArgumentException">A retry limit is invalid.</exception>
    internal static void ApplyRetry(this ClientOptions clientOptions, VifaaRetryOptions retry) {
        if (!retry.Enabled) {
            clientOptions.Retry.MaxRetries = 0;
            return;
        }

        retry.Validate();
        clientOptions.Retry.Mode = RetryMode.Exponential;
        clientOptions.Retry.MaxRetries = retry.MaxRetryAttempts;
        clientOptions.Retry.Delay = retry.InitialDelay;
        clientOptions.Retry.MaxDelay = retry.MaxDelay;
    }
}
