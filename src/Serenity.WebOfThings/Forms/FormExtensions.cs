namespace Serenity.WebOfThings.Forms;

/// <summary>
/// Represents the FormExtensions class.
/// </summary>
public static class FormExtensions
{
    extension(Form)
    {
        /// <summary>
        /// Reads the value from JSON and returns the deserialized result.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="observable">Specifies the observable value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static Form Read(
            string href,
            bool observable = false,
            string contentType = "application/json"
        )
        {
            var ops = observable
                ? FormOperation.ReadProperty | FormOperation.ObserveProperty
                : FormOperation.ReadProperty;

            return new Form
            {
                Href = href,
                ContentType = contentType,
                Op = ops.ToOpList(),
            };
        }

        /// <summary>
        /// Reads the value from JSON and returns the deserialized result.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="observable">Specifies the observable value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static Form ReadWrite(
            string href,
            bool observable = false,
            string contentType = "application/json"
        )
        {
            var ops = FormOperation.ReadProperty | FormOperation.WriteProperty;
            if (observable)
                ops |= FormOperation.ObserveProperty;

            return new Form
            {
                Href = href,
                ContentType = contentType,
                Op = ops.ToOpList(),
            };
        }

        /// <summary>
        /// Performs the Invoke operation.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static Form Invoke(string href, string contentType = "application/json") =>
            new()
            {
                Href = href,
                ContentType = contentType,
                Op = FormOperation.InvokeAction.ToOpList(),
            };

        /// <summary>
        /// Performs the Subscribe operation.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static Form Subscribe(string href, string contentType = "application/json") =>
            new()
            {
                Href = href,
                ContentType = contentType,
                Op = FormOperation.SubscribeEvent.ToOpList(),
            };
    }

    extension(Form form)
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="subprotocol">Specifies the subprotocol value.</param>
        /// <returns>The resulting instance or value.</returns>
        public Form WithSubprotocol(string subprotocol) => form with { Subprotocol = subprotocol };

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public Form WithResponseContentType(string contentType) =>
            form with
            {
                Response = new ExpectedResponse { ContentType = contentType },
            };

        /// <summary>
        /// Writes the value to JSON using the supplied serializer context.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static Form Write(string href, string contentType = "application/json") =>
            new()
            {
                Href = href,
                ContentType = contentType,
                Op = FormOperation.WriteProperty.ToOpList(),
            };
    }
}
