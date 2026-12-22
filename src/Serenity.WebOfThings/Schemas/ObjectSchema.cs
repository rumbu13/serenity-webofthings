using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the ObjectSchema record.
/// </summary>
public sealed record ObjectSchema : DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public override string SchemaType { get; init; } = "object";

    /// <summary>
    /// Gets or initializes the Properties value.
    /// </summary>
    [JsonPropertyName("properties")]
    public IDictionary<string, DataSchema>? Properties { get; init; }

    /// <summary>
    /// Gets or initializes the Required value.
    /// </summary>
    [JsonPropertyName("required")]
    public IReadOnlyList<string>? Required { get; init; }
}
