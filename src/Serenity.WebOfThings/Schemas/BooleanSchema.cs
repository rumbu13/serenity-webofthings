using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the BooleanSchema record.
/// </summary>
public sealed record BooleanSchema : DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public override string SchemaType { get; init; } = "boolean";
}
