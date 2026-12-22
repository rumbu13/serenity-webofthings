using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the IntegerSchema record.
/// </summary>
public sealed record IntegerSchema : DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public override string SchemaType { get; init; } = "integer";

    /// <summary>
    /// Gets or initializes the Minimum value.
    /// </summary>
    [JsonPropertyName("minimum")]
    public long? Minimum { get; init; }

    /// <summary>
    /// Gets or initializes the Maximum value.
    /// </summary>
    [JsonPropertyName("maximum")]
    public long? Maximum { get; init; }

    /// <summary>
    /// Gets or initializes the MultipleOf value.
    /// </summary>
    [JsonPropertyName("multipleOf")]
    public long? MultipleOf { get; init; }

    /// <summary>
    /// Gets or initializes the ExclusiveMinimum value.
    /// </summary>
    [JsonPropertyName("exclusiveMinimum")]
    public long? ExclusiveMinimum { get; init; }

    /// <summary>
    /// Gets or initializes the ExclusiveMaximum value.
    /// </summary>
    [JsonPropertyName("exclusiveMaximum")]
    public long? ExclusiveMaximum { get; init; }
}
