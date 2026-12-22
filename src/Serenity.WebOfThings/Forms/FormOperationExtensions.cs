namespace Serenity.WebOfThings.Forms;

/// <summary>
/// Represents the FormOperationExtensions class.
/// </summary>
public static class FormOperationExtensions
{
    private static readonly (FormOperation Flag, string WireName)[] OrderedMappings =
    [
        (FormOperation.ReadProperty, "readproperty"),
        (FormOperation.WriteProperty, "writeproperty"),
        (FormOperation.ObserveProperty, "observeproperty"),
        (FormOperation.UnobserveProperty, "unobserveproperty"),
        (FormOperation.InvokeAction, "invokeaction"),
        (FormOperation.QueryAction, "queryaction"),
        (FormOperation.CancelAction, "cancelaction"),
        (FormOperation.SubscribeEvent, "subscribeevent"),
        (FormOperation.UnsubscribeEvent, "unsubscribeevent"),
        (FormOperation.ReadAllProperties, "readallproperties"),
        (FormOperation.WriteAllProperties, "writeallproperties"),
        (FormOperation.ObserveAllProperties, "observeallproperties"),
        (FormOperation.UnobserveAllProperties, "unobserveallproperties"),
        (FormOperation.ReadMultipleProperties, "readmultipleproperties"),
        (FormOperation.WriteMultipleProperties, "writemultipleproperties"),
        (FormOperation.QueryAllActions, "queryallactions"),
        (FormOperation.SubscribeAllEvents, "subscribeallevents"),
        (FormOperation.UnsubscribeAllEvents, "unsubscribeallevents"),
    ];

    extension(FormOperation operations)
    {
        /// <summary>
        /// Converts the current value to the requested representation.
        /// </summary>
        /// <returns>The resulting instance or value.</returns>
        public IReadOnlyList<string> ToOpList()
        {
            if (operations == FormOperation.None)
                return [];

            var result = new List<string>();
            foreach (var (flag, wireName) in OrderedMappings)
            {
                if (operations.HasFlag(flag))
                    result.Add(wireName);
            }
            return result;
        }
    }

    extension(FormOperation)
    {
        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="readable">Specifies the readable value.</param>
        /// <param name="writable">Specifies the writable value.</param>
        /// <param name="observable">Specifies the observable value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static FormOperation FromPropertyAccess(
            bool readable = true,
            bool writable = false,
            bool observable = false
        )
        {
            var ops = FormOperation.None;
            if (readable)
                ops |= FormOperation.ReadProperty;
            if (writable)
                ops |= FormOperation.WriteProperty;
            if (observable)
                ops |= FormOperation.ObserveProperty;
            return ops;
        }
    }
}
