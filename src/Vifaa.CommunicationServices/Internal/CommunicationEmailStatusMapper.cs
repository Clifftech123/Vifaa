using System.Text.Json;

namespace Vifaa.CommunicationServices.Internal;

/// <summary>Turns the service's answer about a send operation into a <see cref="CommunicationEmailStatus"/>.</summary>
/// <remarks>The state is read from the response, because the SDK gives no value until an operation succeeds.</remarks>
internal static class CommunicationEmailStatusMapper {
    internal static CommunicationEmailStatus ToCommunicationEmailStatus(Guid operationId, Response response) =>
        new(operationId, ToCommunicationEmailState(response));

    internal static CommunicationEmailStatus ToFailedCommunicationEmailStatus(Guid operationId, RequestFailedException error) {
        var response = error.GetRawResponse();
        var canceled = response != null && ToCommunicationEmailState(response) == CommunicationEmailState.Canceled;
        return new(operationId, canceled ? CommunicationEmailState.Canceled : CommunicationEmailState.Failed, error.ErrorCode);
    }

    private static CommunicationEmailState ToCommunicationEmailState(Response response) {
        using var document = JsonDocument.Parse(response.Content.ToMemory());
        var status = document.RootElement.ValueKind == JsonValueKind.Object &&
            document.RootElement.TryGetProperty("status", out var property) && property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;
        return status switch {
            "NotStarted" => CommunicationEmailState.NotStarted,
            "Running" => CommunicationEmailState.Running,
            "Succeeded" => CommunicationEmailState.OutForDelivery,
            "Failed" => CommunicationEmailState.Failed,
            "Canceled" => CommunicationEmailState.Canceled,
            _ => CommunicationEmailState.Unknown
        };
    }
}
