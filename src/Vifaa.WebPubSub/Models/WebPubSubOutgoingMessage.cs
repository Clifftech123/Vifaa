using System.Text;
using System.Text.Json;

namespace Vifaa.WebPubSub.Models;

/// <summary>A message to send to connected clients: text, JSON or bytes. The service accepts up to 1 MB.</summary>
/// <remarks>Create one with <see cref="FromText"/>, <see cref="FromJson{T}"/> or <see cref="FromBytes"/>. It can be sent more than once.</remarks>
public class WebPubSubOutgoingMessage {
    private WebPubSubOutgoingMessage(byte[] body, string contentType) {
        Body = body;
        ContentType = contentType;
    }

    /// <summary>The content type the message is sent with.</summary>
    public string ContentType { get; }

    internal byte[] Body { get; }

    /// <summary>Creates a plain text message, sent as <c>text/plain</c>.</summary>
    /// <param name="text">The text to send.</param>
    /// <returns>A <see cref="WebPubSubOutgoingMessage"/> with the text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <c>null</c>.</exception>
    public static WebPubSubOutgoingMessage FromText(string text) =>
        new(Encoding.UTF8.GetBytes(text ?? throw new ArgumentNullException(nameof(text))), "text/plain");

    /// <summary>Creates a JSON message from an object, sent as <c>application/json</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value to serialize.</param>
    /// <param name="serializerOptions">Optional. How to serialize. Property names are camel case when this is not set.</param>
    /// <returns>A <see cref="WebPubSubOutgoingMessage"/> with the JSON.</returns>
    /// <exception cref="NotSupportedException">The type cannot be serialized.</exception>
    /// <exception cref="JsonException">The value cannot be serialized, for example because it refers to itself.</exception>
    public static WebPubSubOutgoingMessage FromJson<T>(T value, JsonSerializerOptions? serializerOptions = null) =>
        new(JsonSerializer.SerializeToUtf8Bytes(value, serializerOptions ?? new JsonSerializerOptions(JsonSerializerDefaults.Web)),
            "application/json");

    /// <summary>Creates a binary message, sent as <c>application/octet-stream</c>.</summary>
    /// <param name="bytes">The bytes to send. They are copied.</param>
    /// <returns>A <see cref="WebPubSubOutgoingMessage"/> with the bytes.</returns>
    public static WebPubSubOutgoingMessage FromBytes(ReadOnlyMemory<byte> bytes) =>
        new(bytes.ToArray(), "application/octet-stream");
}
