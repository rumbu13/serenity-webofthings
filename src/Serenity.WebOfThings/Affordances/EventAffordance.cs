using System.Text.Json.Serialization;
using Serenity.WebOfThings.Schemas;

namespace Serenity.WebOfThings.Affordances;

/// <summary>
/// Represents the EventAffordance record.
/// </summary>
public sealed record EventAffordance : InteractionAffordance
{
    /// <summary>
    /// Gets or initializes the Subscription value.
    /// </summary>
    [JsonPropertyName("subscription")]
    public DataSchema? Subscription { get; init; }

    /// <summary>
    /// Gets or initializes the Data value.
    /// </summary>
    [JsonPropertyName("data")]
    public DataSchema? Data { get; init; }

    /// <summary>
    /// Gets or initializes the Cancellation value.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public DataSchema? Cancellation { get; init; }
}
