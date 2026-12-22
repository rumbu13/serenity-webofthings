using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Represents the DataSchema record.
/// </summary>
[JsonConverter(typeof(DataSchemaJsonConverter))]
public abstract record DataSchema
{
    /// <summary>
    /// Gets or initializes the SchemaType value.
    /// </summary>
    [JsonPropertyName("type")]
    public abstract string SchemaType { get; init; }

    /// <summary>
    /// Gets or initializes the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Gets or initializes the Description value.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets or initializes the Unit value.
    /// </summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// Gets or initializes the ReadOnly value.
    /// </summary>
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// Gets or initializes the WriteOnly value.
    /// </summary>
    [JsonPropertyName("writeOnly")]
    public bool? WriteOnly { get; init; }

    /// <summary>
    /// Gets or initializes the Const value.
    /// </summary>
    [JsonPropertyName("const")]
    public JsonElement? Const { get; init; }

    /// <summary>
    /// Gets or initializes the Default value.
    /// </summary>
    [JsonPropertyName("default")]
    public JsonElement? Default { get; init; }

    /// <summary>
    /// Gets or initializes the Enum value.
    /// </summary>
    [JsonPropertyName("enum")]
    public IReadOnlyList<JsonElement>? Enum { get; init; }

    /// <summary>
    /// Gets or initializes the OneOf value.
    /// </summary>
    [JsonPropertyName("oneOf")]
    public IReadOnlyList<DataSchema>? OneOf { get; init; }

    /// <summary>
    /// Gets or initializes the ExtensionData value.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
