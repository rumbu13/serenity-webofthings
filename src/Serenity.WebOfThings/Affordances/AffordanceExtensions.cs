using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Schemas;

namespace Serenity.WebOfThings.Affordances;

/// <summary>
/// Represents the AffordanceExtensions class.
/// </summary>
public static partial class AffordanceExtensions
{
    extension<TAffordance>(TAffordance affordance)
        where TAffordance : InteractionAffordance
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="form">Specifies the form value.</param>
        /// <returns>The resulting instance or value.</returns>
        public TAffordance WithForm(Form form)
        {
            var forms = affordance.Forms.ToList();
            forms.Add(form);
            return affordance with { Forms = forms };
        }

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="variableName">Specifies the variableName value.</param>
        /// <param name="schema">Specifies the schema value.</param>
        /// <returns>The resulting instance or value.</returns>
        public TAffordance WithUriVariable(string variableName, DataSchema schema)
        {
            var vars = affordance.UriVariables is null
                ? new Dictionary<string, DataSchema>()
                : new Dictionary<string, DataSchema>(affordance.UriVariables);

            vars[variableName] = schema;
            return affordance with { UriVariables = vars };
        }
    }

    extension(InteractionAffordance affordance)
    {
        /// <summary>
        /// Finds the requested items.
        /// </summary>
        /// <returns>The resulting instance or value.</returns>
        public IReadOnlyList<string> FindUnboundUriVariables()
        {
            var declared = affordance.UriVariables?.Keys.ToHashSet(StringComparer.Ordinal) ?? [];
            var missing = new HashSet<string>(StringComparer.Ordinal);

            foreach (var form in affordance.Forms)
            {
                var span = form.Href.AsSpan();
                while (true)
                {
                    int start = span.IndexOf('{');
                    if (start < 0)
                        break;

                    span = span[(start + 1)..];
                    int end = span.IndexOf('}');
                    if (end < 0)
                        break;

                    var inner = span[..end].Trim();
                    if (
                        inner.Length > 0
                        && inner[0] is '+' or '#' or '.' or '/' or ';' or '?' or '&'
                    )
                        inner = inner[1..];

                    foreach (var range in inner.Split(','))
                    {
                        var variable = inner[range].Trim();

                        var modifierIndex = variable.IndexOfAny(':', '*');

                        if (modifierIndex >= 0)
                            variable = variable[..modifierIndex];

                        var name = variable.ToString();
                        if (name.Length > 0 && !declared.Contains(name))
                            missing.Add(name);
                    }

                    span = span[(end + 1)..];
                }
            }

            return [.. missing];
        }
    }

    extension(IInteractionAffordance)
    {
        /// <summary>
        /// Creates a new instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="output">Specifies the output value.</param>
        /// <param name="safe">Specifies the safe value.</param>
        /// <param name="idempotent">Specifies the idempotent value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static ActionAffordance CreateAction(
            string href,
            string? title = null,
            string? description = null,
            DataSchema? input = null,
            DataSchema? output = null,
            bool? safe = null,
            bool? idempotent = null,
            string contentType = "application/json"
        ) =>
            new()
            {
                Title = title,
                Description = description,
                Input = input,
                Output = output,
                Safe = safe,
                Idempotent = idempotent,
                Forms = [FormExtensions.Invoke(href, contentType)],
            };

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="data">Specifies the data value.</param>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <param name="subscription">Specifies the subscription value.</param>
        /// <param name="cancellation">Specifies the cancellation value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static EventAffordance CreateEvent(
            string href,
            DataSchema? data = null,
            string? title = null,
            string? description = null,
            DataSchema? subscription = null,
            DataSchema? cancellation = null,
            string contentType = "application/json"
        ) =>
            new()
            {
                Title = title,
                Description = description,
                Subscription = subscription,
                Data = data,
                Cancellation = cancellation,
                Forms = [FormExtensions.Subscribe(href, contentType)],
            };
    }
}
