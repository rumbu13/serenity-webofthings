using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the ApiKeySecurityScheme record.
/// </summary>
public sealed record ApiKeySecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "apikey";

    /// <summary>
    /// Gets or initializes the In value.
    /// </summary>
    [JsonPropertyName("in")]
    public string? In { get; init; }

    /// <summary>
    /// Gets or initializes the Name value.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
