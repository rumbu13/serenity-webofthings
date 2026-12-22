using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Schemas;

namespace Serenity.WebOfThings.Affordances;

/// <summary>
/// Represents the IInteractionAffordance interface.
/// </summary>
public interface IInteractionAffordance
{
    IReadOnlyList<string>? Type { get; init; }
    string? Title { get; init; }
    IDictionary<string, string>? Titles { get; init; }
    string? Description { get; init; }
    IDictionary<string, string>? Descriptions { get; init; }
    IReadOnlyList<Form> Forms { get; init; }
    IDictionary<string, DataSchema>? UriVariables { get; init; }
}
