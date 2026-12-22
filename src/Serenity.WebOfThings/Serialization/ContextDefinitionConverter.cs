using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Serialization;

/// <summary>
/// Represents the ContextDefinitionConverter class.
/// </summary>
/// <typeparam name="ContextDefinition">The type of the ContextDefinition parameter.</typeparam>
public sealed class ContextDefinitionConverter : JsonConverter<ContextDefinition>
{
    /// <summary>
    /// Reads the value from JSON and returns the deserialized result.
    /// </summary>
    /// <param name="reader">Specifies the reader value.</param>
    /// <param name="typeToConvert">Specifies the typeToConvert value.</param>
    /// <param name="options">Specifies the options value.</param>
    /// <returns>The resulting instance or value.</returns>
    public override ContextDefinition Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.StartObject => JsonSerializer.Deserialize<
                IReadOnlyDictionary<string, string>
            >(ref reader, options) ?? throw new JsonException("Invalid context definition"),
            _ => throw new JsonException(
                $"Unexpected token {reader.TokenType} for context definition."
            ),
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
        ContextDefinition value,
        JsonSerializerOptions options
    )
    {
        switch (value)
        {
            case string uri:
                writer.WriteStringValue(uri.ToString());
                break;
            case IReadOnlyDictionary<string, string> dictionary:
                JsonSerializer.Serialize(writer, dictionary, options);
                break;
        }
    }
}
