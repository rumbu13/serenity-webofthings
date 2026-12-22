namespace Serenity.WebOfThings.Links;

/// <summary>
/// Represents the RelationshipExtensions class.
/// </summary>
public static class RelationshipExtensions
{
    extension(ThingDescription td)
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="rel">Specifies the rel value.</param>
        /// <param name="type">Specifies the type value.</param>
        /// <param name="sizes">Specifies the sizes value.</param>
        /// <param name="hrefLang">Specifies the hrefLang value.</param>
        /// <returns>The resulting instance or value.</returns>
        public ThingDescription WithLink(
            string href,
            string? rel = null,
            string? type = null,
            string? sizes = null,
            IReadOnlyList<string>? hrefLang = null
        )
        {
            var links = td.Links is null ? [] : td.Links.ToList();
            links.Add(
                new Link
                {
                    Href = href,
                    Rel = rel,
                    Type = type,
                    Sizes = sizes,
                    HrefLang = hrefLang,
                }
            );
            return td with { Links = links };
        }

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="type">Specifies the type value.</param>
        /// <returns>The resulting instance or value.</returns>
        public ThingDescription WithCollection(string href, string? type = "application/td+json") =>
            td.WithLink(href, rel: LinkRelations.Collection, type: type);

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="type">Specifies the type value.</param>
        /// <returns>The resulting instance or value.</returns>
        public ThingDescription WithItem(string href, string? type = "application/td+json") =>
            td.WithLink(href, rel: LinkRelations.Item, type: type);

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="type">Specifies the type value.</param>
        /// <param name="sizes">Specifies the sizes value.</param>
        /// <returns>The resulting instance or value.</returns>
        public ThingDescription WithIcon(string href, string? type = null, string? sizes = null) =>
            td.WithLink(href, rel: LinkRelations.Icon, type: type, sizes: sizes);

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="type">Specifies the type value.</param>
        /// <returns>The resulting instance or value.</returns>
        public ThingDescription WithServiceDoc(string href, string? type = "text/html") =>
            td.WithLink(href, rel: LinkRelations.ServiceDoc, type: type);

        /// <summary>
        /// Gets links matching the relationship.
        /// </summary>
        /// <param name="rel">Specifies the rel value.</param>
        /// <returns>The resulting instance or value.</returns>
        public IEnumerable<Link> LinksByRel(string rel) =>
            td.Links?.Where(l => string.Equals(l.Rel, rel, StringComparison.Ordinal)) ?? [];

        /// <summary>
        /// Gets the linked URIs matching the relationship.
        /// </summary>
        /// <param name="rel">Specifies the rel value.</param>
        /// <returns>The resulting instance or value.</returns>
        public IEnumerable<Uri> LinkedUris(string rel) =>
            td.LinksByRel(rel)
                .Select(l =>
                    Uri.TryCreate(l.Href, UriKind.RelativeOrAbsolute, out var uri) ? uri : null
                )
                .OfType<Uri>();
    }
}
