using System.Text.Json.Serialization;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Links;

/// <summary>
/// Represents the Link record.
/// </summary>
public sealed record Link
{
    /// <summary>
    /// Gets or initializes the Href value.
    /// </summary>
    [JsonPropertyName("href")]
    public required string Href { get; init; }

    /// <summary>
    /// Gets or initializes the Rel value.
    /// </summary>
    [JsonPropertyName("rel")]
    public string? Rel { get; init; }

    /// <summary>
    /// Gets or initializes the Type value.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Gets or initializes the Sizes value.
    /// </summary>
    [JsonPropertyName("sizes")]
    public string? Sizes { get; init; }

    /// <summary>
    /// Gets or initializes the HrefLang value.
    /// </summary>
    [JsonPropertyName("hreflang")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<string>? HrefLang { get; init; }
}
