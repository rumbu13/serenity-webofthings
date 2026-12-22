using System.Text.Json.Serialization;
using Serenity.WebOfThings.Schemas;

namespace Serenity.WebOfThings.Affordances;

/// <summary>
/// Represents the ActionAffordance record.
/// </summary>
public sealed record ActionAffordance : InteractionAffordance
{
    /// <summary>
    /// Gets or initializes the Input value.
    /// </summary>
    [JsonPropertyName("input")]
    public DataSchema? Input { get; init; }

    /// <summary>
    /// Gets or initializes the Output value.
    /// </summary>
    [JsonPropertyName("output")]
    public DataSchema? Output { get; init; }

    /// <summary>
    /// Gets or initializes the Safe value.
    /// </summary>
    [JsonPropertyName("safe")]
    public bool? Safe { get; init; }

    /// <summary>
    /// Gets or initializes the Idempotent value.
    /// </summary>
    [JsonPropertyName("idempotent")]
    public bool? Idempotent { get; init; }

    /// <summary>
    /// Gets or initializes the Synchronous value.
    /// </summary>
    [JsonPropertyName("synchronous")]
    public bool? Synchronous { get; init; }
}
