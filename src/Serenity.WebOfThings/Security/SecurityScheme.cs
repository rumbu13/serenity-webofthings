using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the SecurityScheme record.
/// </summary>
[JsonConverter(typeof(SecuritySchemeJsonConverter))]
public abstract record SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    [JsonPropertyName("scheme")]
    public abstract string Scheme { get; init; }

    /// <summary>
    /// Gets or initializes the Description value.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets or initializes the Proxy value.
    /// </summary>
    [JsonPropertyName("proxy")]
    public Uri? Proxy { get; init; }

    /// <summary>
    /// Gets or initializes the ExtensionData value.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
