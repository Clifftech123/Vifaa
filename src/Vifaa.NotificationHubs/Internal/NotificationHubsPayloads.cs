using System.Text.Json;

namespace Vifaa.NotificationHubs.Internal;

/// <summary>Checks native payloads before they are sent. No error message quotes the payload.</summary>
internal static class NotificationHubsPayloads {
    internal static void RequireObject(string payload, string name) => Require(payload, name, requireMessage: false);

    // FCM v1 moved the whole payload under "message". The legacy format is retired.
    internal static void RequireFcmV1(string payload, string name) => Require(payload, name, requireMessage: true);

    private static void Require(string payload, string name, bool requireMessage) {
        Guard.NotBlank(payload, name);
        var valid = false;
        try {
            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;
            valid = root.ValueKind == JsonValueKind.Object &&
                    (!requireMessage || root.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.Object);
        }
        catch (JsonException) {
            // The parser's message can quote the payload, so it is not passed on.
        }

        if (!valid)
            throw new ArgumentException(requireMessage
                ? "An FCM v1 payload is a JSON object with a \"message\" object."
                : "The payload must be a JSON object.", name);
    }
}
