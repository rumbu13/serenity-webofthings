using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the StringSchema record.
/// </summary>
public sealed record StringSchema : DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public override string SchemaType { get; init; } = "string";

    /// <summary>
    /// Gets or initializes the MinLength value.
    /// </summary>
    [JsonPropertyName("minLength")]
    public int? MinLength { get; init; }

    /// <summary>
    /// Gets or initializes the MaxLength value.
    /// </summary>
    [JsonPropertyName("maxLength")]
    public int? MaxLength { get; init; }

    /// <summary>
    /// Gets or initializes the Pattern value.
    /// </summary>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; init; }

    /// <summary>
    /// Gets or initializes the Format value.
    /// </summary>
    [JsonPropertyName("format")]
    public string? Format { get; init; }

    /// <summary>
    /// Gets or initializes the ContentEncoding value.
    /// </summary>
    [JsonPropertyName("contentEncoding")]
    public string? ContentEncoding { get; init; }

    /// <summary>
    /// Gets or initializes the ContentMediaType value.
    /// </summary>
    [JsonPropertyName("contentMediaType")]
    public string? ContentMediaType { get; init; }
}
