using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the DigestSecurityScheme record.
/// </summary>
public sealed record DigestSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "digest";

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

    /// <summary>
    /// Gets or initializes the Qop value.
    /// </summary>
    [JsonPropertyName("qop")]
    public string? Qop { get; init; }
}
