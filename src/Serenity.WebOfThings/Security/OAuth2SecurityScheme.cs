using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the OAuth2SecurityScheme record.
/// </summary>
public sealed record OAuth2SecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "oauth2";

    /// <summary>
    /// Gets or initializes the Authorization value.
    /// </summary>
    [JsonPropertyName("authorization")]
    public Uri? Authorization { get; init; }

    /// <summary>
    /// Gets or initializes the Token value.
    /// </summary>
    [JsonPropertyName("token")]
    public Uri? Token { get; init; }

    /// <summary>
    /// Gets or initializes the Refresh value.
    /// </summary>
    [JsonPropertyName("refresh")]
    public Uri? Refresh { get; init; }

    /// <summary>
    /// Gets or initializes the Scopes value.
    /// </summary>
    [JsonPropertyName("scopes")]
    public IReadOnlyList<string>? Scopes { get; init; }

    /// <summary>
    /// Gets or initializes the Flow value.
    /// </summary>
    [JsonPropertyName("flow")]
    public required string Flow { get; init; }
}
