using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Serialization;

/// <summary>
/// Represents the OneOrManyConverterFactory class.
/// </summary>
public sealed class OneOrManyConverterFactory : JsonConverterFactory
{
    /// <summary>
    /// Determines whether this converter can process the requested type.
    /// </summary>
    /// <param name="typeToConvert">Specifies the typeToConvert value.</param>
    /// <returns>The resulting instance or value.</returns>
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsGenericType
        && typeToConvert.GetGenericTypeDefinition() == typeof(IReadOnlyList<>);

    /// <summary>
    /// Creates a new instance.
    /// </summary>
    /// <param name="typeToConvert">Specifies the typeToConvert value.</param>
    /// <param name="options">Specifies the options value.</param>
    /// <returns>The resulting instance or value.</returns>
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        Type itemType = typeToConvert.GetGenericArguments()[0];
        Type converterType = typeof(OneOrManyConverter<>).MakeGenericType(itemType);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private sealed class OneOrManyConverter<T> : JsonConverter<IReadOnlyList<T>>
    {
        /// <summary>
        /// Reads the value from JSON and returns the deserialized result.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        /// <param name="typeToConvert">Specifies the typeToConvert value.</param>
        /// <param name="options">Specifies the options value.</param>
        /// <returns>The resulting instance or value.</returns>
        public override IReadOnlyList<T> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
                return [];

            if (reader.TokenType == JsonTokenType.StartArray)
                return JsonSerializer.Deserialize<T[]>(ref reader, options) ?? [];

            T? single = JsonSerializer.Deserialize<T>(ref reader, options);
            return single is null ? [] : [single];
        }

        /// <summary>
        /// Writes the value to JSON using the supplied serializer context.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        /// <param name="value">The value to assign.</param>
        /// <param name="options">Specifies the options value.</param>
        public override void Write(
            Utf8JsonWriter writer,
            IReadOnlyList<T> value,
            JsonSerializerOptions options
        )
        {
            JsonSerializer.Serialize<IEnumerable<T>>(writer, value, options);
        }
    }
}
