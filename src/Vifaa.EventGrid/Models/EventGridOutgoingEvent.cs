using System.Text.Json;

namespace Vifaa.EventGrid.Models;

/// <summary>An event to publish, in the CloudEvents 1.0 format. Its content is JSON, text or bytes.</summary>
/// <remarks>
/// <para>Create one with <see cref="FromJson{T}"/>, <see cref="FromText"/> or <see cref="FromBytes"/>.</para>
/// <para>
/// The <see cref="Id"/> and <see cref="Time"/> are set when the event is created and stay the same however often it
/// is sent. To try again after a failure, send the same object, so that receivers can recognise a duplicate.
/// </para>
/// </remarks>
public class EventGridOutgoingEvent {
    // Shared, because System.Text.Json keeps what it learns about each type in the options.
    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    private string _id = Guid.NewGuid().ToString();

    private EventGridOutgoingEvent(string source, string type, byte[] data, string dataContentType, bool isJson) {
        Guard.NotBlank(source, nameof(source));
        Guard.NotBlank(type, nameof(type));
        Source = source;
        Type = type;
        Data = data;
        DataContentType = dataContentType;
        IsJson = isJson;
    }

    /// <summary>
    /// The identifier of the event. The default is a new GUID. Together with <see cref="Source"/> it must be unique
    /// for each distinct event, because receivers use the two to recognise duplicates.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">The value is empty.</exception>
    public string Id {
        get => _id;
        set {
            Guard.NotBlank(value, nameof(value));
            _id = value;
        }
    }

    /// <summary>
    /// Where the event happened, such as <c>/orders/web</c>. When you publish to a domain, it is the name of the topic
    /// in the domain that receives the event.
    /// </summary>
    public string Source { get; }

    /// <summary>What happened, such as <c>Contoso.Orders.OrderPlaced</c>. Subscriptions can filter on it.</summary>
    public string Type { get; }

    /// <summary>When the event happened. The default is the time the object was created.</summary>
    public DateTimeOffset Time { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Optional. What the event is about, such as <c>orders/42</c>. Subscriptions can filter on how it starts and ends.</summary>
    public string? Subject { get; set; }

    /// <summary>Optional. The address of the schema that the content follows.</summary>
    public string? DataSchema { get; set; }

    /// <summary>The content type of the data, such as <c>application/json</c>.</summary>
    public string DataContentType { get; }

    /// <summary>
    /// Your own attributes, sent next to the standard ones. A name has only lowercase letters and digits, and is not the
    /// name of a standard attribute. A value is a <see cref="string"/>, <see cref="bool"/>, <see cref="int"/>, <see cref="Uri"/>,
    /// <see cref="DateTime"/>, <see cref="DateTimeOffset"/> or <see cref="byte"/> array. They are checked when the event is sent.
    /// </summary>
    public IDictionary<string, object> ExtensionAttributes { get; } = new Dictionary<string, object>();

    /// <summary>
    /// Optional. The version of the data's shape, for a topic that takes the Event Grid format. The default is
    /// <c>1.0</c>. CloudEvents topics ignore it.
    /// </summary>
    public string? DataVersion { get; set; }

    internal byte[] Data { get; }

    /// <summary>Whether <see cref="Data"/> is JSON to place in the event as it is. Other data is sent as base64.</summary>
    internal bool IsJson { get; }

    /// <summary>Creates an event whose content is an object, serialized as JSON.</summary>
    /// <typeparam name="T">The type of the content.</typeparam>
    /// <param name="source">Where the event happened, such as <c>/orders/web</c>. For a domain, the name of the topic in it.</param>
    /// <param name="type">What happened, such as <c>Contoso.Orders.OrderPlaced</c>.</param>
    /// <param name="data">The content to serialize.</param>
    /// <param name="serializerOptions">Optional. How to serialize. Property names are camel case when this is not set.</param>
    /// <returns>An <see cref="EventGridOutgoingEvent"/> with the content type <c>application/json</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="type"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="source"/> or <paramref name="type"/> is empty.</exception>
    /// <exception cref="NotSupportedException">The type cannot be serialized.</exception>
    /// <exception cref="JsonException">The content cannot be serialized, for example because it refers to itself.</exception>
    public static EventGridOutgoingEvent FromJson<T>(string source, string type, T data, JsonSerializerOptions? serializerOptions = null) =>
        new(source, type, JsonSerializer.SerializeToUtf8Bytes(data, serializerOptions ?? s_jsonOptions),
            "application/json", isJson: true);

    /// <summary>Creates an event whose content is plain text.</summary>
    /// <param name="source">Where the event happened, such as <c>/orders/web</c>. For a domain, the name of the topic in it.</param>
    /// <param name="type">What happened, such as <c>Contoso.Orders.OrderPlaced</c>.</param>
    /// <param name="text">The text.</param>
    /// <returns>An <see cref="EventGridOutgoingEvent"/> with the content type <c>text/plain</c>.</returns>
    /// <exception cref="ArgumentNullException">A required argument is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="source"/> or <paramref name="type"/> is empty.</exception>
    public static EventGridOutgoingEvent FromText(string source, string type, string text) =>
        // CloudEvents carries text as a JSON string; the content type says that it is text.
        new(source, type, JsonSerializer.SerializeToUtf8Bytes(text ?? throw new ArgumentNullException(nameof(text))), "text/plain", isJson: true);

    /// <summary>Creates an event whose content is bytes. They are sent as base64, which makes them a third larger.</summary>
    /// <param name="source">Where the event happened, such as <c>/orders/web</c>. For a domain, the name of the topic in it.</param>
    /// <param name="type">What happened, such as <c>Contoso.Orders.OrderPlaced</c>.</param>
    /// <param name="bytes">The bytes. They are copied.</param>
    /// <param name="contentType">What the bytes are, such as <c>image/png</c>. The default is <c>application/octet-stream</c>.</param>
    /// <returns>An <see cref="EventGridOutgoingEvent"/> with the bytes.</returns>
    /// <exception cref="ArgumentNullException">A required argument is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="source"/>, <paramref name="type"/> or <paramref name="contentType"/> is empty.</exception>
    public static EventGridOutgoingEvent FromBytes(string source, string type, ReadOnlyMemory<byte> bytes, string contentType = "application/octet-stream") {
        Guard.NotBlank(contentType, nameof(contentType));
        return new(source, type, bytes.ToArray(), contentType, isJson: false);
    }
}
