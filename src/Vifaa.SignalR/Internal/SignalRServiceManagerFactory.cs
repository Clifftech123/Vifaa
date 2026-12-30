using System.Text.Json;
using Azure.Core;
using Azure.Core.Serialization;
using Microsoft.Azure.SignalR;

namespace Vifaa.SignalR.Internal;

/// <summary>Builds the SDK's service manager from the Vifaa settings.</summary>
internal static class SignalRServiceManagerFactory {
    internal static ServiceManager Create(SignalRMessagingOptions options, VifaaRetryOptions retry, TokenCredential? credential = null) {
        var retryOptions = SignalRRetryOptionsFactory.Create(retry);
        return new ServiceManagerBuilder().WithOptions(sdk => {
            // One REST request for each call. No connection is held open.
            sdk.ServiceTransportType = ServiceTransportType.Transient;
            if (options.Endpoint != null)
                sdk.ServiceEndpoints = new[] { new ServiceEndpoint(options.Endpoint, credential ?? new DefaultAzureCredential()) };
            else
                sdk.ConnectionString = options.ConnectionString;
            sdk.RetryOptions = retryOptions;
            sdk.UseJsonObjectSerializer(new JsonObjectSerializer(
                options.SerializerOptions ?? new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        }).BuildServiceManager();
    }
}
