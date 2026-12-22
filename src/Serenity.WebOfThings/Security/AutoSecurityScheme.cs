namespace Serenity.WebOfThings.Security;

/// <summary>
/// Represents the AutoSecurityScheme record.
/// </summary>
public sealed record AutoSecurityScheme : SecurityScheme
{
    /// <summary>
    /// Gets or initializes the Scheme value.
    /// </summary>
    public override string Scheme { get; init; } = "auto";
}
