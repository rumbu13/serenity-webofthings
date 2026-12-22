using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the NumberSchema record.
/// </summary>
public sealed record NumberSchema : DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public override string SchemaType { get; init; } = "number";

    /// <summary>
    /// Gets or initializes the Minimum value.
    /// </summary>
    [JsonPropertyName("minimum")]
    public double? Minimum { get; init; }

    /// <summary>
    /// Gets or initializes the Maximum value.
    /// </summary>
    [JsonPropertyName("maximum")]
    public double? Maximum { get; init; }

    /// <summary>
    /// Gets or initializes the MultipleOf value.
    /// </summary>
    [JsonPropertyName("multipleOf")]
    public double? MultipleOf { get; init; }

    /// <summary>
    /// Gets or initializes the ExclusiveMinimum value.
    /// </summary>
    [JsonPropertyName("exclusiveMinimum")]
    public double? ExclusiveMinimum { get; init; }

    /// <summary>
    /// Gets or initializes the ExclusiveMaximum value.
    /// </summary>
    [JsonPropertyName("exclusiveMaximum")]
    public double? ExclusiveMaximum { get; init; }
}
