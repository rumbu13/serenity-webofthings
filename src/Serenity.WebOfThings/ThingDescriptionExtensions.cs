using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Security;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings;

/// <summary>
/// Provides creation and fluent configuration extensions for <see cref="ThingDescription"/> instances.
/// </summary>
public static class ThingDescriptionExtensions
{
    extension(ThingDescription td)
    {
        /// <summary>
        /// Adds a JSON-LD context term mapping to the Thing Description.
        /// </summary>
        /// <param name="term">The context term name.</param>
        /// <param name="href">The absolute or relative IRI mapped to the term.</param>
        /// <returns>A copy of the Thing Description with the context term added.</returns>
        public ThingDescription WithContextTerm(string term, string href)
        {
            var contexts = td.Context.ToList();
            Dictionary<string, string>? termsDictionary = null;
            int termsIndex = -1;
            for (int i = 0; i < contexts.Count; i++)
            {
                if (contexts[i] is IReadOnlyDictionary<string, string> dictionary)
                {
                    termsDictionary = dictionary.ToDictionary();
                    termsIndex = i;
                    break;
                }
            }

            termsDictionary ??= new Dictionary<string, string>();
            termsDictionary[term] = href;
            if (termsIndex >= 0)
                contexts[termsIndex] = termsDictionary;
            else
                contexts.Add(termsDictionary);

            return td with
            {
                Context = contexts,
            };
        }

        /// <summary>
        /// Adds a semantic type to the Thing Description.
        /// </summary>
        /// <param name="semanticType">The semantic type IRI or compact IRI to add.</param>
        /// <returns>A copy of the Thing Description containing the semantic type.</returns>
        public ThingDescription WithType(string semanticType)
        {
            var types = td.Type?.ToList() ?? [];
            if (!types.Contains(semanticType))
                types.Add(semanticType);
            return td with { Type = types };
        }

        /// <summary>
        /// Adds or replaces a localized title on the Thing Description.
        /// </summary>
        /// <param name="lang">The language tag for the title.</param>
        /// <param name="value">The value to assign.</param>
        /// <returns>A copy of the Thing Description with the localized title configured.</returns>
        public ThingDescription WithTitle(string lang, string value)
        {
            var dict = td.Titles is null
                ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(td.Titles, StringComparer.OrdinalIgnoreCase);
            dict[lang] = value;
            return td with { Titles = dict };
        }

        /// <summary>
        /// Adds or replaces a localized description on the Thing Description.
        /// </summary>
        /// <param name="lang">The language tag for the description.</param>
        /// <param name="value">The value to assign.</param>
        /// <returns>A copy of the Thing Description with the localized description configured.</returns>
        public ThingDescription WithDescription(string lang, string value)
        {
            var dict = td.Descriptions is null
                ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(td.Descriptions, StringComparer.OrdinalIgnoreCase);
            dict[lang] = value;
            return td with { Descriptions = dict };
        }

        /// <summary>
        /// Sets the instance and optional model version information.
        /// </summary>
        /// <param name="instance">The version identifier of the Thing implementation.</param>
        /// <param name="model">The optional version identifier of the Thing model.</param>
        /// <returns>A copy of the Thing Description with version information configured.</returns>
        public ThingDescription WithVersion(string instance, string? model = null) =>
            td with
            {
                Version = new VersionInfo { Instance = instance, Model = model },
            };

        /// <summary>
        /// Adds or replaces a security scheme definition and optionally activates it.
        /// </summary>
        /// <param name="schemeName">The name used to reference the security scheme.</param>
        /// <param name="scheme">The security scheme definition.</param>
        /// <param name="activate">Whether to add the scheme name to the active security requirements.</param>
        /// <returns>A copy of the Thing Description with the security scheme configured.</returns>
        public ThingDescription WithSecurity(
            string schemeName,
            SecurityScheme scheme,
            bool activate = true
        )
        {
            var defs = new Dictionary<string, SecurityScheme>(td.SecurityDefinitions)
            {
                [schemeName] = scheme,
            };
            var active = td.Security.ToList();
            if (activate && !active.Contains(schemeName))
                active.Add(schemeName);
            return td with { SecurityDefinitions = defs, Security = active };
        }

        /// <summary>
        /// Configures a no-security scheme and activates it by default.
        /// </summary>
        /// <param name="schemeName">The name used to reference the no-security scheme.</param>
        /// <returns>A copy of the Thing Description with no-security configured.</returns>
        public ThingDescription WithNoSecurity(string schemeName = "nosec_sc") =>
            td.WithSecurity(schemeName, new NoSecurityScheme());

        /// <summary>
        /// Adds a basic authentication security scheme.
        /// </summary>
        /// <param name="schemeName">The name used to reference the security scheme.</param>
        /// <param name="description">An optional human-readable description of the scheme.</param>
        /// <param name="activate">Whether to activate the scheme in the Thing Description.</param>
        /// <returns>A copy of the Thing Description with basic authentication configured.</returns>
        public ThingDescription WithBasicAuth(
            string schemeName = "basic_sc",
            string? description = null,
            bool activate = true
        ) =>
            td.WithSecurity(
                schemeName,
                new BasicSecurityScheme { Description = description },
                activate
            );

        /// <summary>
        /// Adds a bearer authentication security scheme.
        /// </summary>
        /// <param name="schemeName">The name used to reference the security scheme.</param>
        /// <param name="format">The optional format of the bearer token.</param>
        /// <param name="alg">The optional token algorithm.</param>
        /// <param name="authorization">The optional authorization server URI.</param>
        /// <param name="description">An optional human-readable description of the scheme.</param>
        /// <param name="activate">Whether to activate the scheme in the Thing Description.</param>
        /// <returns>A copy of the Thing Description with bearer authentication configured.</returns>
        public ThingDescription WithBearerAuth(
            string schemeName = "bearer_sc",
            string? format = null,
            string? alg = null,
            Uri? authorization = null,
            string? description = null,
            bool activate = true
        ) =>
            td.WithSecurity(
                schemeName,
                new BearerSecurityScheme
                {
                    Format = format,
                    Alg = alg,
                    Authorization = authorization,
                    Description = description,
                },
                activate
            );

        /// <summary>
        /// Adds an API-key security scheme that supplies the key in an HTTP header.
        /// </summary>
        /// <param name="headerName">The name of the HTTP header containing the API key.</param>
        /// <param name="schemeName">The name used to reference the security scheme.</param>
        /// <param name="description">An optional human-readable description of the scheme.</param>
        /// <param name="activate">Whether to activate the scheme in the Thing Description.</param>
        /// <returns>A copy of the Thing Description with API-key authentication configured.</returns>
        public ThingDescription WithApiKeyHeader(
            string headerName,
            string schemeName = "apikey_sc",
            string? description = null,
            bool activate = true
        ) =>
            td.WithSecurity(
                schemeName,
                new ApiKeySecurityScheme
                {
                    In = "header",
                    Name = headerName,
                    Description = description,
                },
                activate
            );

        /// <summary>
        /// Adds or replaces a property affordance.
        /// </summary>
        /// <param name="name">The property name.</param>
        /// <param name="property">The property affordance to add.</param>
        /// <returns>A copy of the Thing Description containing the property affordance.</returns>
        public ThingDescription WithProperty(string name, PropertyAffordance property)
        {
            var props = td.Properties is null
                ? new Dictionary<string, PropertyAffordance>()
                : new Dictionary<string, PropertyAffordance>(td.Properties);
            props[name] = property;
            return td with { Properties = props };
        }

        /// <summary>
        /// Creates and adds a read-only property affordance from a .NET type.
        /// </summary>
        /// <typeparam name="T">The data type represented by the property.</typeparam>
        /// <param name="name">The property name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable property title.</param>
        /// <param name="unit">An optional unit of measurement.</param>
        /// <param name="observable">Whether the property is observable.</param>
        /// <returns>A copy of the Thing Description containing the read-only property.</returns>
        public ThingDescription WithReadProperty<T>(
            string name,
            string href,
            string? title = null,
            string? unit = null,
            bool observable = false
        ) =>
            td.WithProperty(
                name,
                DataSchemaExtensions
                    .FromType<T>(title: title)
                    .AsReadOnly()
                    .WithUnitIfNotNull(unit)
                    .AsProperty(href, true, false, observable)
            );

        /// <summary>
        /// Creates and adds a readable and writable property affordance from a .NET type.
        /// </summary>
        /// <typeparam name="T">The data type represented by the property.</typeparam>
        /// <param name="name">The property name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable property title.</param>
        /// <param name="description">An optional human-readable property description.</param>
        /// <param name="unit">An optional unit of measurement.</param>
        /// <param name="observable">Whether the property is observable.</param>
        /// <returns>A copy of the Thing Description containing the read/write property.</returns>
        public ThingDescription WithReadWriteProperty<T>(
            string name,
            string href,
            string? title = null,
            string? description = null,
            string? unit = null,
            bool observable = false
        ) =>
            td.WithProperty(
                name,
                (
                    DataSchemaExtensions.FromType<T>(title: title, description: description) with
                    {
                        Unit = unit,
                        ReadOnly = false,
                    }
                ).AsProperty(href, true, true, observable)
            );

        /// <summary>
        /// Creates and adds a write-only property affordance from a .NET type.
        /// </summary>
        /// <typeparam name="T">The data type represented by the property.</typeparam>
        /// <param name="name">The property name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable property title.</param>
        /// <param name="description">An optional human-readable property description.</param>
        /// <param name="unit">An optional unit of measurement.</param>
        /// <returns>A copy of the Thing Description containing the write-only property.</returns>
        public ThingDescription WithWritableProperty<T>(
            string name,
            string href,
            string? title = null,
            string? description = null,
            string? unit = null
        ) =>
            td.WithProperty(
                name,
                (
                    DataSchemaExtensions.FromType<T>(title: title, description: description) with
                    {
                        Unit = unit,
                        WriteOnly = true,
                    }
                ).AsProperty(href, false, true, false)
            );

        /// <summary>
        /// Creates and adds an action affordance with typed input and output schemas.
        /// </summary>
        /// <typeparam name="TInput">The type of the TInput parameter.</typeparam>
        /// <typeparam name="TOutput">The type of the TOutput parameter.</typeparam>
        /// <param name="name">The action name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable action title.</param>
        /// <param name="description">An optional human-readable action description.</param>
        /// <param name="safe">Whether the action is considered safe.</param>
        /// <param name="idempotent">Whether the action is considered idempotent.</param>
        /// <returns>A copy of the Thing Description containing the action affordance.</returns>
        public ThingDescription WithAction<TInput, TOutput>(
            string name,
            string href,
            string? title = null,
            string? description = null,
            bool? safe = null,
            bool? idempotent = null
        ) =>
            td.WithAction(
                name,
                InteractionAffordance.CreateAction(
                    href,
                    title,
                    description,
                    DataSchemaExtensions.FromType<TInput>(),
                    DataSchemaExtensions.FromType<TOutput>(),
                    safe,
                    idempotent
                )
            );

        /// <summary>
        /// Creates and adds an action affordance with a typed input schema and no output schema.
        /// </summary>
        /// <typeparam name="TInput">The type of the TInput parameter.</typeparam>
        /// <param name="name">The action name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable action title.</param>
        /// <param name="description">An optional human-readable action description.</param>
        /// <param name="safe">Whether the action is considered safe.</param>
        /// <param name="idempotent">Whether the action is considered idempotent.</param>
        /// <returns>A copy of the Thing Description containing the action affordance.</returns>
        public ThingDescription WithAction<TInput>(
            string name,
            string href,
            string? title = null,
            string? description = null,
            bool? safe = null,
            bool? idempotent = null
        ) =>
            td.WithAction(
                name,
                AffordanceExtensions.CreateAction(
                    href,
                    title,
                    description,
                    DataSchemaExtensions.FromType<TInput>(),
                    null,
                    safe,
                    idempotent
                )
            );

        /// <summary>
        /// Creates and adds an action affordance without input or output schemas.
        /// </summary>
        /// <param name="name">The action name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable action title.</param>
        /// <param name="description">An optional human-readable action description.</param>
        /// <param name="safe">Whether the action is considered safe.</param>
        /// <param name="idempotent">Whether the action is considered idempotent.</param>
        /// <returns>A copy of the Thing Description containing the action affordance.</returns>
        public ThingDescription WithAction(
            string name,
            string href,
            string? title = null,
            string? description = null,
            bool? safe = null,
            bool? idempotent = null
        ) =>
            td.WithAction(
                name,
                AffordanceExtensions.CreateAction(
                    href,
                    title,
                    description,
                    null,
                    null,
                    safe,
                    idempotent
                )
            );

        /// <summary>
        /// Adds or replaces an action affordance.
        /// </summary>
        /// <param name="name">The action name.</param>
        /// <param name="action">The action affordance to add.</param>
        /// <returns>A copy of the Thing Description containing the action affordance.</returns>
        public ThingDescription WithAction(string name, ActionAffordance action)
        {
            var actions = td.Actions is null
                ? new Dictionary<string, ActionAffordance>()
                : new Dictionary<string, ActionAffordance>(td.Actions);
            actions[name] = action;
            return td with { Actions = actions };
        }

        /// <summary>
        /// Creates and adds an event affordance with a typed data schema.
        /// </summary>
        /// <typeparam name="TData">The type of the TData parameter.</typeparam>
        /// <param name="name">The event name.</param>
        /// <param name="href">The form target URI.</param>
        /// <param name="title">An optional human-readable event title.</param>
        /// <param name="description">An optional human-readable event description.</param>
        /// <returns>A copy of the Thing Description containing the event affordance.</returns>
        public ThingDescription WithEvent<TData>(
            string name,
            string href,
            string? title = null,
            string? description = null
        ) =>
            td.WithEvent(
                name,
                AffordanceExtensions.CreateEvent(
                    href,
                    DataSchemaExtensions.FromType<TData>(),
                    title,
                    description
                )
            );

        /// <summary>
        /// Adds or replaces an event affordance.
        /// </summary>
        /// <param name="name">The event name.</param>
        /// <param name="event">The event affordance to add.</param>
        /// <returns>A copy of the Thing Description containing the event affordance.</returns>
        public ThingDescription WithEvent(string name, EventAffordance @event)
        {
            var events = td.Events is null
                ? new Dictionary<string, EventAffordance>()
                : new Dictionary<string, EventAffordance>(td.Events);
            events[name] = @event;
            return td with { Events = events };
        }

        /// <summary>
        /// Adds or replaces an extension JSON data value.
        /// </summary>
        /// <typeparam name="T">The type of the T parameter.</typeparam>
        /// <param name="key">The extension data property name.</param>
        /// <param name="value">The value to serialize and store.</param>
        /// <returns>A copy of the Thing Description containing the extension value.</returns>
        public ThingDescription WithExtension<T>(string key, T value)
        {
            var ext = td.ExtensionData is null
                ? new Dictionary<string, JsonElement>()
                : new Dictionary<string, JsonElement>(td.ExtensionData);
            ext[key] = JsonSerializer.SerializeToElement(value, WebOfThingsJsonOptions.Default);
            return td with { ExtensionData = ext };
        }

        /// <summary>
        /// Attempts to deserialize an extension JSON data value.
        /// </summary>
        /// <typeparam name="T">The type of the T parameter.</typeparam>
        /// <param name="key">The extension data property name.</param>
        /// <param name="value">When successful, the deserialized extension value; otherwise, the default value.</param>
        /// <param name="options">Optional JSON serializer options. Uses the library defaults when omitted.</param>
        /// <returns><see langword="true"/> if the extension exists and deserializes successfully; otherwise, <see langword="false"/>.</returns>
        public bool TryGetExtension<T>(
            string key,
            out T? value,
            JsonSerializerOptions? options = null
        )
        {
            if (td.ExtensionData is not null && td.ExtensionData.TryGetValue(key, out var element))
            {
                value = element.Deserialize<T>(options ?? WebOfThingsJsonOptions.Default);
                return true;
            }
            value = default;
            return false;
        }

        /// <summary>
        /// Deserializes an extension JSON data value, or returns the default value when it is unavailable.
        /// </summary>
        /// <typeparam name="T">The type of the T parameter.</typeparam>
        /// <param name="key">The extension data property name.</param>
        /// <param name="options">Optional JSON serializer options. Uses the library defaults when omitted.</param>
        /// <returns>The deserialized extension value, or the default value of <typeparamref name="T"/>.</returns>
        public T? GetExtension<T>(string key, JsonSerializerOptions? options = null) =>
            td.TryGetExtension<T>(key, out var value, options) ? value : default;
    }

    extension(ThingDescription)
    {
        /// <summary>
        /// Creates a new <see cref="ThingDescription"/> instance with the specified title and optional identifiers.
        /// </summary>
        /// <param name="title">The required human-readable title of the Thing.</param>
        /// <param name="id">An optional unique identifier for the Thing.</param>
        /// <param name="base">An optional base URI used to resolve relative form and link URIs.</param>
        /// <returns>A newly initialized Thing Description with empty security definitions and active security requirements.</returns>
        public static ThingDescription Create(string title, Uri? id = null, Uri? @base = null)
        {
            return new ThingDescription
            {
                Id = id,
                Title = title,
                Base = @base,
                SecurityDefinitions = new Dictionary<string, SecurityScheme>(),
                Security = [],
            };
        }
    }
}
