using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Serialization;

/// <summary>
/// Represents the WebOfThingsJsonOptions class.
/// </summary>
public static class WebOfThingsJsonOptions
{
    /// <summary>
    /// Gets or initializes the Default value.
    /// </summary>
    public static JsonSerializerOptions Default { get; } = CreateDefault();

    /// <summary>
    /// Creates a new instance.
    /// </summary>
    /// <returns>The resulting instance or value.</returns>
    public static JsonSerializerOptions CreateDefault() =>
        new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };
}
