using System.Text.Json;

namespace Vifaa.CosmosDB.Internal;

/// <summary>Builds the SDK options.</summary>
internal static class CosmosClientOptionsFactory {
    internal static CosmosClientOptions Create(VifaaRetryOptions retry) {
        // The web defaults give camelCase names, so an Id property is read from "id".
        var options = new CosmosClientOptions {
            UseSystemTextJsonSerializerWithOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        };
        if (!retry.Enabled) {
            options.MaxRetryAttemptsOnRateLimitedRequests = 0;
            return options;
        }

        retry.Validate();
        options.MaxRetryAttemptsOnRateLimitedRequests = retry.MaxRetryAttempts;
        // The SDK waits as long as Azure asks, so InitialDelay is not used. Its limit is on the total of all
        // waits, in whole seconds.
        options.MaxRetryWaitTimeOnRateLimitedRequests =
            TimeSpan.FromSeconds(Math.Ceiling(retry.MaxDelay.TotalSeconds * retry.MaxRetryAttempts));
        return options;
    }
}
