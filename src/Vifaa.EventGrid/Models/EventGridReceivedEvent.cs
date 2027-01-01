using System.Text.Json;

namespace Vifaa.EventGrid.Models;

/// <summary>An event received from a namespace topic subscription, with the lock token to settle it with.</summary>
public class EventGridReceivedEvent {
    // Shared, because System.Text.Json keeps what it learns about each type in the options.
    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>The id of the event.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Where the event comes from.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>The type of the event, such as <c>Contoso.Orders.Created</c>.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>What the event is about, if the sender said.</summary>
    public string? Subject { get; set; }

    /// <summary>When the event happened, if the sender said.</summary>
    public DateTimeOffset? Time { get; set; }

    /// <summary>The content type of the data, such as <c>application/json</c>.</summary>
    public string? DataContentType { get; set; }

    /// <summary>The data, as sent.</summary>
    public byte[] Data { get; set; } = [];

    /// <summary>The token that acknowledges, releases, rejects or renews the event. It expires with the lock.</summary>
    public string LockToken { get; set; } = string.Empty;

    /// <summary>How many times the event has been received, this time included.</summary>
    public int DeliveryCount { get; set; }

    /// <summary>The <see cref="GetData{T}"/> operation reads the data as JSON.</summary>
    /// <typeparam name="T">The type to read the data into.</typeparam>
    /// <param name="serializerOptions">Optional. How to read the JSON. The default uses camelCase names.</param>
    /// <returns>The data as a <typeparamref name="T"/>.</returns>
    /// <exception cref="JsonException">The data is not JSON of that shape.</exception>
    public T? GetData<T>(JsonSerializerOptions? serializerOptions = null) =>
        JsonSerializer.Deserialize<T>(Data, serializerOptions ?? s_jsonOptions);
}
