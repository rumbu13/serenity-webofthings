using System.Text.Json.Serialization;

namespace Serenity.WebOfThings;

/// <summary>
/// Represents the VersionInfo record.
/// </summary>
public sealed record VersionInfo
{
    /// <summary>
    /// Gets or initializes the Instance value.
    /// </summary>
    [JsonPropertyName("instance")]
    public required string Instance { get; init; }

    /// <summary>
    /// Gets or initializes the Model value.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; init; }
}
