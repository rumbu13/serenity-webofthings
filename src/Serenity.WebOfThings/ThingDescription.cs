using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Links;
using Serenity.WebOfThings.Security;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings;

/// <summary>
/// Represents the ThingDescription record.
/// </summary>
public sealed record ThingDescription
{
    /// <summary>
    /// Gets or initializes the Context value.
    /// </summary>
    [JsonPropertyName("@context")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<ContextDefinition> Context { get; init; } =
    ["https://www.w3.org/2022/wot/td/v2"];

    /// <summary>
    /// Gets or initializes the Type value.
    /// </summary>
    [JsonPropertyName("@type")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public IReadOnlyList<string>? Type { get; init; }

    /// <summary>
    /// Gets or initializes the Id value.
    /// </summary>
    [JsonPropertyName("id")]
    public Uri? Id { get; init; }

    /// <summary>
    /// Gets or initializes the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>
    /// Gets or initializes the Titles value.
    /// </summary>
    [JsonPropertyName("titles")]
    public IDictionary<string, string>? Titles { get; init; }

    /// <summary>
    /// Gets or initializes the Description value.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets or initializes the Descriptions value.
    /// </summary>
    [JsonPropertyName("descriptions")]
    public IDictionary<string, string>? Descriptions { get; init; }

    /// <summary>
    /// Gets or initializes the Base value.
    /// </summary>
    [JsonPropertyName("base")]
    public Uri? Base { get; init; }

    /// <summary>
    /// Gets or initializes the Version value.
    /// </summary>
    [JsonPropertyName("version")]
    public VersionInfo? Version { get; init; }

    /// <summary>
    /// Gets or initializes the Created value.
    /// </summary>
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// Gets or initializes the Modified value.
    /// </summary>
    [JsonPropertyName("modified")]
    public DateTimeOffset? Modified { get; init; }

    /// <summary>
    /// Gets or initializes the Support value.
    /// </summary>
    [JsonPropertyName("support")]
    public string? Support { get; init; }

    /// <summary>
    /// Gets or initializes the SecurityDefinitions value.
    /// </summary>
    [JsonPropertyName("securityDefinitions")]
    public required IDictionary<string, SecurityScheme> SecurityDefinitions { get; init; }

    /// <summary>
    /// Gets or initializes the Security value.
    /// </summary>
    [JsonPropertyName("security")]
    [JsonConverter(typeof(OneOrManyConverterFactory))]
    public required IReadOnlyList<string> Security { get; init; }

    /// <summary>
    /// Gets or initializes the Properties value.
    /// </summary>
    [JsonPropertyName("properties")]
    public IDictionary<string, PropertyAffordance>? Properties { get; init; }

    /// <summary>
    /// Gets or initializes the Actions value.
    /// </summary>
    [JsonPropertyName("actions")]
    public IDictionary<string, ActionAffordance>? Actions { get; init; }

    /// <summary>
    /// Gets or initializes the Events value.
    /// </summary>
    [JsonPropertyName("events")]
    public IDictionary<string, EventAffordance>? Events { get; init; }

    /// <summary>
    /// Gets or initializes the Links value.
    /// </summary>
    [JsonPropertyName("links")]
    public IReadOnlyList<Link>? Links { get; init; }

    /// <summary>
    /// Gets or initializes the Forms value.
    /// </summary>
    [JsonPropertyName("forms")]
    public IReadOnlyList<Form>? Forms { get; init; }

    /// <summary>
    /// Gets or initializes the ExtensionData value.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
