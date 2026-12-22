using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Forms;

/// <summary>
/// Represents the Form record.
/// </summary>
public sealed record Form
{
    /// <summary>
    /// Gets or initializes the Href value.
    /// </summary>
    [JsonPropertyName("href")]
    public required string Href { get; init; }

    /// <summary>
    /// Gets or initializes the ContentType value.
    /// </summary>
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    /// <summary>
    /// Gets or initializes the ContentCoding value.
    /// </summary>
    [JsonPropertyName("contentCoding")]
    public string? ContentCoding { get; init; }

    /// <summary>
    /// Gets or initializes the Op value.
    /// </summary>
    [JsonPropertyName("op")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<string>? Op { get; init; }

    /// <summary>
    /// Gets or initializes the Subprotocol value.
    /// </summary>
    [JsonPropertyName("subprotocol")]
    public string? Subprotocol { get; init; }

    /// <summary>
    /// Gets or initializes the Security value.
    /// </summary>
    [JsonPropertyName("security")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<string>? Security { get; init; }

    /// <summary>
    /// Gets or initializes the Scopes value.
    /// </summary>
    [JsonPropertyName("scopes")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<string>? Scopes { get; init; }

    /// <summary>
    /// Gets or initializes the Response value.
    /// </summary>
    [JsonPropertyName("response")]
    public ExpectedResponse? Response { get; init; }

    /// <summary>
    /// Gets or initializes the AdditionalResponses value.
    /// </summary>
    [JsonPropertyName("additionalResponses")]
    public IReadOnlyList<ExpectedResponse>? AdditionalResponses { get; init; }

    /// <summary>
    /// Gets or initializes the ExtensionData value.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
