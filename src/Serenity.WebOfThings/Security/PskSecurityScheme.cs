using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the PskSecurityScheme record.
/// </summary>
public sealed record PskSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "psk";

    /// <summary>
    /// Gets or initializes the Identity value.
    /// </summary>
    [JsonPropertyName("identity")]
    public string? Identity { get; init; }
}
