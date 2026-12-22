using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the BasicSecurityScheme record.
/// </summary>
public sealed record BasicSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "basic";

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
