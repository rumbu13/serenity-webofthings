using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Extension methods for <see cref="DataSchema"/> and related types.
/// </summary>
public static partial class DataSchemaExtensions
{
    extension<TSchema>(TSchema schema)
        where TSchema : DataSchema
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <typeparam name="TValue">The type of the supplied value.</typeparam>
        /// <param name="value">The value to assign.</param>
        /// <returns>The resulting instance or value.</returns>
        public TSchema WithDefault<TValue>(TValue value) =>
            schema with
            {
                Default = JsonSerializer.SerializeToElement(value),
            };

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <typeparam name="TValue">The type of the supplied value.</typeparam>
        /// <param name="value">The value to assign.</param>
        /// <returns>The resulting instance or value.</returns>
        public TSchema WithConst<TValue>(TValue value) =>
            schema with
            {
                Const = JsonSerializer.SerializeToElement(value),
            };

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="unit">Specifies the unit value.</param>
        /// <returns>The resulting instance or value.</returns>
        public TSchema WithUnit(string unit) => schema with { Unit = unit };

        /// <summary>
        /// Creates a fluent representation using the current value.
        /// </summary>
        /// <param name="readOnly">Specifies the readOnly value.</param>
        /// <returns>The resulting instance or value.</returns>
        public TSchema AsReadOnly(bool readOnly = true) => schema with { ReadOnly = readOnly };

        /// <summary>
        /// Creates a fluent representation using the current value.
        /// </summary>
        /// <param name="writeOnly">Specifies the writeOnly value.</param>
        /// <returns>The resulting instance or value.</returns>
        public TSchema AsWriteOnly(bool writeOnly = true) => schema with { WriteOnly = writeOnly };

        internal TSchema WithUnitIfNotNull(string? unit) =>
            unit is null ? schema : schema.WithUnit(unit);

        /// <summary>
        /// Creates a fluent representation using the current value.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="operations">Specifies the operations value.</param>
        /// <param name="observable">Specifies the observable value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public PropertyAffordance AsProperty(
            string href,
            FormOperation operations = FormOperation.ReadProperty,
            bool? observable = null,
            string contentType = "application/json"
        ) =>
            new()
            {
                SchemaType = schema.SchemaType,
                Title = schema.Title,
                Description = schema.Description,
                Unit = schema.Unit,
                ReadOnly = schema.ReadOnly,
                WriteOnly = schema.WriteOnly,
                Const = schema.Const,
                Default = schema.Default,
                Enum = schema.Enum,
                OneOf = schema.OneOf,
                Observable = observable
                    ?? (operations.HasFlag(FormOperation.ObserveProperty) ? true : null),
                ExtensionData = GetSchemaExtensions(schema),
                Forms =
                [
                    new Form
                    {
                        Href = href,
                        ContentType = contentType,
                        Op = operations.ToOpList(),
                    },
                ],
            };

        /// <summary>
        /// Creates a fluent representation using the current value.
        /// </summary>
        /// <param name="href">Specifies the href value.</param>
        /// <param name="readable">Specifies the readable value.</param>
        /// <param name="writable">Specifies the writable value.</param>
        /// <param name="observable">Specifies the observable value.</param>
        /// <param name="contentType">Specifies the contentType value.</param>
        /// <returns>The resulting instance or value.</returns>
        public PropertyAffordance AsProperty(
            string href,
            bool readable,
            bool writable = false,
            bool observable = false,
            string contentType = "application/json"
        ) =>
            schema.AsProperty(
                href,
                FormOperationExtensions.FromPropertyAccess(readable, writable, observable),
                observable: observable ? true : null,
                contentType: contentType
            );
    }

    extension(NumberSchema schema)
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="minimum">Specifies the minimum value.</param>
        /// <param name="maximum">Specifies the maximum value.</param>
        /// <returns>The resulting instance or value.</returns>
        public NumberSchema WithRange(double? minimum = null, double? maximum = null) =>
            schema with
            {
                Minimum = minimum ?? schema.Minimum,
                Maximum = maximum ?? schema.Maximum,
            };
    }

    extension(IntegerSchema schema)
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="minimum">Specifies the minimum value.</param>
        /// <param name="maximum">Specifies the maximum value.</param>
        /// <returns>The resulting instance or value.</returns>
        public IntegerSchema WithRange(long? minimum = null, long? maximum = null) =>
            schema with
            {
                Minimum = minimum ?? schema.Minimum,
                Maximum = maximum ?? schema.Maximum,
            };
    }

    extension(StringSchema schema)
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="minLength">Specifies the minLength value.</param>
        /// <param name="maxLength">Specifies the maxLength value.</param>
        /// <returns>The resulting instance or value.</returns>
        public StringSchema WithLength(int? minLength = null, int? maxLength = null) =>
            schema with
            {
                MinLength = minLength ?? schema.MinLength,
                MaxLength = maxLength ?? schema.MaxLength,
            };

        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="pattern">Specifies the pattern value.</param>
        /// <returns>The resulting instance or value.</returns>
        public StringSchema WithPattern(string pattern) => schema with { Pattern = pattern };
    }

    extension(ObjectSchema schema)
    {
        /// <summary>
        /// Configures the value and returns the updated instance.
        /// </summary>
        /// <param name="fieldName">Specifies the fieldName value.</param>
        /// <param name="fieldSchema">Specifies the fieldSchema value.</param>
        /// <param name="required">Specifies the required value.</param>
        /// <returns>The resulting instance or value.</returns>
        public ObjectSchema WithField(
            string fieldName,
            DataSchema fieldSchema,
            bool required = false
        )
        {
            var props = schema.Properties is null
                ? new Dictionary<string, DataSchema>()
                : new Dictionary<string, DataSchema>(schema.Properties);

            props[fieldName] = fieldSchema;

            var req = schema.Required?.ToList() ?? [];
            if (required && !req.Contains(fieldName, StringComparer.Ordinal))
                req.Add(fieldName);

            return schema with
            {
                Properties = props,
                Required = req.Count > 0 ? req : null,
            };
        }
    }

    extension(DataSchema)
    {
        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <param name="default">Specifies the default value.</param>
        /// <param name="readOnly">Specifies the readOnly value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static StringSchema FromEnum<TEnum>(
            string? title = null,
            string? description = null,
            TEnum? @default = null,
            bool? readOnly = null
        )
            where TEnum : struct, Enum
        {
            var names = Enum.GetNames<TEnum>();
            var enumElements = names.Select(n => JsonSerializer.SerializeToElement(n)).ToArray();

            JsonElement? defaultElement = @default.HasValue
                ? JsonSerializer.SerializeToElement(@default.Value.ToString())
                : null;

            return new StringSchema
            {
                SchemaType = "string",
                Title = title,
                Description = description,
                ReadOnly = readOnly,
                Default = defaultElement,
                Enum = enumElements,
            };
        }

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <typeparam name="T">The type of the T parameter.</typeparam>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static DataSchema FromType<T>(string? title = null, string? description = null) =>
            FromType(typeof(T), title, description, visited: []);

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="type">Specifies the type value.</param>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static DataSchema FromType(
            Type type,
            string? title = null,
            string? description = null
        ) => FromType(type, title, description, visited: []);

        /// <summary>
        /// Performs the StringEnum operation.
        /// </summary>
        /// <param name="allowedValues">Specifies the allowedValues value.</param>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <param name="default">Specifies the default value.</param>
        /// <param name="readOnly">Specifies the readOnly value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static StringSchema StringEnum(
            IEnumerable<string> allowedValues,
            string? title = null,
            string? description = null,
            string? @default = null,
            bool? readOnly = null
        )
        {
            var elements = allowedValues
                .Select(v => JsonSerializer.SerializeToElement(v))
                .ToArray();
            return new StringSchema
            {
                SchemaType = "string",
                Title = title,
                Description = description,
                ReadOnly = readOnly,
                Default = @default is null ? null : JsonSerializer.SerializeToElement(@default),
                Enum = elements,
            };
        }

        private static DataSchema FromType(
            Type type,
            string? title,
            string? description,
            HashSet<Type> visited
        )
        {
            var nonNullable = Nullable.GetUnderlyingType(type) ?? type;

            if (nonNullable.IsEnum)
            {
                var names = Enum.GetNames(nonNullable);
                return new StringSchema
                {
                    SchemaType = "string",
                    Title = title,
                    Description = description,
                    Enum = names.Select(n => JsonSerializer.SerializeToElement(n)).ToArray(),
                };
            }

            if (nonNullable == typeof(bool))
                return new BooleanSchema
                {
                    SchemaType = "boolean",
                    Title = title,
                    Description = description,
                };

            if (
                nonNullable == typeof(string)
                || nonNullable == typeof(Uri)
                || nonNullable == typeof(DateTimeOffset)
            )
                return new StringSchema
                {
                    SchemaType = "string",
                    Title = title,
                    Description = description,
                };

            if (
                nonNullable == typeof(byte)
                || nonNullable == typeof(sbyte)
                || nonNullable == typeof(short)
                || nonNullable == typeof(ushort)
                || nonNullable == typeof(int)
                || nonNullable == typeof(uint)
                || nonNullable == typeof(long)
                || nonNullable == typeof(ulong)
                || nonNullable == typeof(BigInteger)
            )
                return new IntegerSchema
                {
                    SchemaType = "integer",
                    Title = title,
                    Description = description,
                };

            if (
                nonNullable == typeof(float)
                || nonNullable == typeof(double)
                || nonNullable == typeof(decimal)
                || nonNullable == typeof(Decimal32)
                || nonNullable == typeof(Decimal64)
                || nonNullable == typeof(Decimal128)
            )
                return new NumberSchema
                {
                    SchemaType = "number",
                    Title = title,
                    Description = description,
                };

            if (nonNullable.IsArray)
            {
                var elemType = nonNullable.GetElementType()!;
                return new ArraySchema
                {
                    SchemaType = "array",
                    Title = title,
                    Description = description,
                    Items = FromType(elemType, null, null, visited),
                };
            }

            var dictionaryType =
                nonNullable.IsGenericType
                && (
                    nonNullable.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                    || nonNullable.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>)
                )
                    ? nonNullable
                    : nonNullable
                        .GetInterfaces()
                        .FirstOrDefault(i =>
                            i.IsGenericType
                            && (
                                i.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                                || i.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>)
                            )
                        );

            if (dictionaryType is not null)
            {
                throw new NotSupportedException(
                    $"Dictionary type '{nonNullable.FullName}' cannot be represented as a WoT DataSchema."
                );
            }

            var enumerableType =
                nonNullable.IsGenericType
                && nonNullable.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                    ? nonNullable
                    : nonNullable
                        .GetInterfaces()
                        .FirstOrDefault(i =>
                            i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                        );

            if (enumerableType is not null)
            {
                var elementType = enumerableType.GetGenericArguments()[0];

                return new ArraySchema
                {
                    Items = FromType(elementType, null, null, visited),
                    Title = title,
                    Description = description,
                };
            }

            if (!visited.Add(nonNullable))
            {
                throw new NotSupportedException(
                    $"Recursive type '{nonNullable.FullName}' cannot be represented without schema references."
                );
            }

            try
            {
                var props = new Dictionary<string, DataSchema>();
                var required = new List<string>();

                foreach (
                    var prop in nonNullable.GetProperties(
                        BindingFlags.Public | BindingFlags.Instance
                    )
                )
                {
                    if (prop.GetIndexParameters().Length > 0)
                        continue;

                    var ignore = prop.GetCustomAttribute<JsonIgnoreAttribute>();

                    if (ignore?.Condition == JsonIgnoreCondition.Always)
                        continue;

                    var jsonName = prop.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
                        ?? JsonNamingPolicy.CamelCase.ConvertName(prop.Name);

                    var propDesc = prop.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    var _schema = FromType(prop.PropertyType, null, propDesc, visited);

                    if (prop.GetCustomAttribute<RangeAttribute>() is { } range)
                    {
                        _schema = ApplyRange(_schema, range.Minimum, range.Maximum);
                    }

                    if (_schema is StringSchema strSchema)
                    {
                        var minLen = prop.GetCustomAttribute<MinLengthAttribute>()?.Length;
                        var maxLen = prop.GetCustomAttribute<MaxLengthAttribute>()?.Length;
                        if (minLen is not null || maxLen is not null)
                        {
                            strSchema = strSchema with
                            {
                                MinLength = minLen ?? strSchema.MinLength,
                                MaxLength = maxLen ?? strSchema.MaxLength,
                            };
                            _schema = strSchema;
                        }
                    }

                    props[jsonName] = _schema;

                    if (prop.GetCustomAttribute<RequiredAttribute>() is not null)
                        required.Add(jsonName);
                }

                return new ObjectSchema
                {
                    SchemaType = "object",
                    Title = title,
                    Description = description,
                    Properties = props.Count > 0 ? props : null,
                    Required = required.Count > 0 ? required : null,
                };
            }
            finally
            {
                visited.Remove(nonNullable);
            }
        }

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static BooleanSchema FromBoolean(string? title = null, string? description = null) =>
            new() { Title = title, Description = description };

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static StringSchema FromString(string? title = null, string? description = null) =>
            new() { Title = title, Description = description };

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static NumberSchema FromNumber(string? title = null, string? description = null) =>
            new() { Title = title, Description = description };

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static IntegerSchema FromInteger(string? title = null, string? description = null) =>
            new() { Title = title, Description = description };

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="items">Specifies the items value.</param>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static ArraySchema FromArray(DataSchema items, string? title = null, string? description = null) =>
            new()
            {
                Items = items,
                Title = title,
                Description = description,
            };

        /// <summary>
        /// Creates a data schema from the supplied value.
        /// </summary>
        /// <param name="title">Specifies the title value.</param>
        /// <param name="description">Specifies the description value.</param>
        /// <returns>The resulting instance or value.</returns>
        public static ObjectSchema FromObject(string? title = null, string? description = null) =>
            new() { Title = title, Description = description };

        private static DataSchema ApplyRange(DataSchema schema, object min, object max) =>
            schema switch
            {
                IntegerSchema intSchema => intSchema with
                {
                    Minimum = Convert.ToInt64(min, CultureInfo.InvariantCulture),
                    Maximum = Convert.ToInt64(max, CultureInfo.InvariantCulture),
                },
                NumberSchema numSchema => numSchema with
                {
                    Minimum = Convert.ToDouble(min, CultureInfo.InvariantCulture),
                    Maximum = Convert.ToDouble(max, CultureInfo.InvariantCulture),
                },
                _ => schema,
            };
    }

    private static Dictionary<string, JsonElement>? GetSchemaExtensions(DataSchema schema)
    {
        var json = JsonSerializer.SerializeToElement(
            schema,
            schema.GetType(),
            WebOfThingsJsonOptions.Default.ForConcrete()
        );

        var excluded = new HashSet<string>(StringComparer.Ordinal)
        {
            "type",
            "title",
            "description",
            "unit",
            "readOnly",
            "writeOnly",
            "const",
            "default",
            "enum",
            "oneOf",
        };

        var extensions = new Dictionary<string, JsonElement>();

        foreach (var property in json.EnumerateObject())
        {
            if (!excluded.Contains(property.Name))
            {
                extensions[property.Name] = property.Value.Clone();
            }
        }

        return extensions.Count > 0 ? extensions : null;
    }
}
