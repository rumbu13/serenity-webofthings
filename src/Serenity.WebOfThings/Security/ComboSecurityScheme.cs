using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the ComboSecurityScheme record.
/// </summary>
public sealed record ComboSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "combo";

    /// <summary>
    /// Gets or initializes the OneOf value.
    /// </summary>
    [JsonPropertyName("oneOf")]
    public IReadOnlyList<string>? OneOf { get; init; }

    /// <summary>
    /// Gets or initializes the AllOf value.
    /// </summary>
    [JsonPropertyName("allOf")]
    public IReadOnlyList<string>? AllOf { get; init; }
}
