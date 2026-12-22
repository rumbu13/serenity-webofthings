namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the NoSecurityScheme record.
/// </summary>
public sealed record NoSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "nosec";
}
