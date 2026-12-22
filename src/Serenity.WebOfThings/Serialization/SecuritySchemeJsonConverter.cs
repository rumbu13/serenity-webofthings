using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Security;

namespace Serenity.WebOfThings.Serialization;

/// <summary>
/// Represents the SecuritySchemeJsonConverter class.
/// </summary>
/// <typeparam name="SecurityScheme">The type of the SecurityScheme parameter.</typeparam>
public sealed class SecuritySchemeJsonConverter : JsonConverter<SecurityScheme>
{
    /// <summary>
    /// Reads the value from JSON and returns the deserialized result.
    /// </summary>
    /// <param name="reader">Specifies the reader value.</param>
    /// <param name="typeToConvert">Specifies the typeToConvert value.</param>
    /// <param name="options">Specifies the options value.</param>
    /// <returns>The resulting instance or value.</returns>
    public override SecurityScheme? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (
            !root.TryGetProperty("scheme", out var schemeProp)
            || schemeProp.ValueKind != JsonValueKind.String
        )
            throw new JsonException(
                "SecurityScheme JSON object is missing a string 'scheme' discriminator."
            );

        var scheme = schemeProp.GetString();
        var concreteOpts = options.ForConcrete();

        return scheme switch
        {
            "nosec" => root.Deserialize<NoSecurityScheme>(concreteOpts),
            "basic" => root.Deserialize<BasicSecurityScheme>(concreteOpts),
            "bearer" => root.Deserialize<BearerSecurityScheme>(concreteOpts),
            "apikey" => root.Deserialize<ApiKeySecurityScheme>(concreteOpts),
            "auto" => root.Deserialize<AutoSecurityScheme>(concreteOpts),
            "combo" => root.Deserialize<ComboSecurityScheme>(concreteOpts),
            "digest" => root.Deserialize<DigestSecurityScheme>(concreteOpts),
            "psk" => root.Deserialize<PskSecurityScheme>(concreteOpts),
            "oauth2" => root.Deserialize<OAuth2SecurityScheme>(concreteOpts),
            _ => throw new JsonException($"Unsupported SecurityScheme 'scheme': '{scheme}'."),
        };
    }

    /// <summary>
    /// Writes the value to JSON using the supplied serializer context.
    /// </summary>
    /// <param name="writer">Specifies the writer value.</param>
    /// <param name="value">The value to assign.</param>
    /// <param name="options">Specifies the options value.</param>
    public override void Write(
        Utf8JsonWriter writer,
        SecurityScheme value,
        JsonSerializerOptions options
    )
    {
        var concreteOpts = options.ForConcrete();
        switch (value)
        {
            case NoSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case BasicSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case BearerSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case ApiKeySecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case AutoSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;

            case ComboSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;

            case DigestSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;

            case PskSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;

            case OAuth2SecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            default:
                throw new JsonException(
                    $"Unsupported SecurityScheme runtime type: {value.GetType().Name}"
                );
        }
    }
}
