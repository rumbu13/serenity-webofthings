using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Affordances;

/// <summary>
/// Represents the InteractionAffordance record.
/// </summary>
public abstract record InteractionAffordance : IInteractionAffordance
{
    /// <summary>
    /// Gets or initializes the Type value.
    /// </summary>
    [JsonPropertyName("@type")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<string>? Type { get; init; }

    /// <summary>
    /// Gets or initializes the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Gets or initializes the Titles value.
    /// </summary>
    [JsonPropertyName("titles")]
    public IDictionary<string, string>? Titles { get; init; }

    /// <summary>
    /// Gets or initializes the Description value.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets or initializes the Descriptions value.
    /// </summary>
    [JsonPropertyName("descriptions")]
    public IDictionary<string, string>? Descriptions { get; init; }

    /// <summary>
    /// Gets or initializes the Forms value.
    /// </summary>
    [JsonPropertyName("forms")]
    public required IReadOnlyList<Form> Forms { get; init; }

    /// <summary>
    /// Gets or initializes the UriVariables value.
    /// </summary>
    [JsonPropertyName("uriVariables")]
    public IDictionary<string, DataSchema>? UriVariables { get; init; }

    /// <summary>
    /// Gets or initializes the ExtensionData value.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
