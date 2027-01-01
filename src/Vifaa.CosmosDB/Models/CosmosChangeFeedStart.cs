namespace Vifaa.CosmosDB.Models;

/// <summary>Where a new read of the change feed starts.</summary>
public sealed class CosmosChangeFeedStart {
    private readonly DateTimeOffset? _time;
    private readonly bool _fromBeginning;

    private CosmosChangeFeedStart(bool fromBeginning, DateTimeOffset? time) {
        _fromBeginning = fromBeginning;
        _time = time;
    }

    /// <summary>From the oldest change the container still has.</summary>
    public static CosmosChangeFeedStart Beginning { get; } = new(true, null);

    /// <summary>From changes made after now.</summary>
    public static CosmosChangeFeedStart Now { get; } = new(false, null);

    /// <summary>The <see cref="Time"/> operation starts from changes made after a point in time.</summary>
    /// <param name="startTime">The point in time.</param>
    /// <returns>A <see cref="CosmosChangeFeedStart"/> at that time.</returns>
    public static CosmosChangeFeedStart Time(DateTimeOffset startTime) => new(false, startTime);

    internal ChangeFeedStartFrom ToStartFrom() =>
        _fromBeginning ? ChangeFeedStartFrom.Beginning()
        : _time is { } time ? ChangeFeedStartFrom.Time(time.UtcDateTime)
        : ChangeFeedStartFrom.Now();

    // The SDK documents the minimum time as the way to start a processor from the beginning.
    internal ChangeFeedProcessorBuilder ApplyTo(ChangeFeedProcessorBuilder builder) =>
        _fromBeginning ? builder.WithStartTime(DateTime.MinValue.ToUniversalTime())
        : _time is { } time ? builder.WithStartTime(time.UtcDateTime)
        : builder;
}
