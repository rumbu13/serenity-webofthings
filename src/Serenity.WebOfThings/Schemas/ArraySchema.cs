using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the ArraySchema record.
/// </summary>
public sealed record ArraySchema : DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public override string SchemaType { get; init; } = "array";

    /// <summary>
    /// Gets or initializes the Items value.
    /// </summary>
    [JsonPropertyName("items")]
    public DataSchema? Items { get; init; }

    /// <summary>
    /// Gets or initializes the MinItems value.
    /// </summary>
    [JsonPropertyName("minItems")]
    public int? MinItems { get; init; }

    /// <summary>
    /// Gets or initializes the MaxItems value.
    /// </summary>
    [JsonPropertyName("maxItems")]
    public int? MaxItems { get; init; }
}
