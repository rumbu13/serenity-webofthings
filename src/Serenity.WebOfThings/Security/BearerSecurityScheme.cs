using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the BearerSecurityScheme record.
/// </summary>
public sealed record BearerSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "bearer";

    /// <summary>
    /// Gets or initializes the Authorization value.
    /// </summary>
    [JsonPropertyName("authorization")]
    public Uri? Authorization { get; init; }

    /// <summary>
    /// Gets or initializes the Alg value.
    /// </summary>
    [JsonPropertyName("alg")]
    public string? Alg { get; init; }

    /// <summary>
    /// Gets or initializes the Format value.
    /// </summary>
    [JsonPropertyName("format")]
    public string? Format { get; init; }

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
