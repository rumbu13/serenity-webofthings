using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Schemas;

namespace Serenity.WebOfThings.Tests;

public class DataSchemaTests
{
    [Fact]
    public void FromType_InfersObjectPropertiesAndRequiredMembers()
    {
        var schema = Assert.IsType<ObjectSchema>(DataSchemaExtensions.FromType<MeasuredReading>("Reading", "One measurement"));

        Assert.Equal("Reading", schema.Title);
        Assert.Equal("One measurement", schema.Description);
        Assert.Equal(["temperature", "labels"], schema.Required);
        Assert.IsType<IntegerSchema>(schema.Properties!["temperature"]);
        Assert.IsType<ArraySchema>(schema.Properties["labels"]);

        var temperature = Assert.IsType<IntegerSchema>(schema.Properties["temperature"]);
        Assert.Equal(0, temperature.Minimum);
        Assert.Equal(100, temperature.Maximum);

        var labels = Assert.IsType<ArraySchema>(schema.Properties["labels"]);
        Assert.IsType<StringSchema>(labels.Items);
    }

    [Fact]
    public void FromType_IncludesEnumNamesAndNullablePrimitiveTypes()
    {
        var enumSchema = Assert.IsType<StringSchema>(DataSchemaExtensions.FromType<State>());
        Assert.Equal(["Off", "On"], enumSchema.Enum!.Select(element => element.GetString()));

        var nullableSchema = Assert.IsType<IntegerSchema>(DataSchemaExtensions.FromType<int?>());
        Assert.Equal("integer", nullableSchema.SchemaType);
    }

    [Fact]
    public void ObjectSchema_WithField_PreservesExistingFieldsAndRequiredNames()
    {
        var schema = DataSchemaExtensions.FromObject("Address")
            .WithField("host", DataSchemaExtensions.FromString(), required: true)
            .WithField("port", DataSchemaExtensions.FromInteger().WithRange(1, 65535), required: true);

        Assert.Equal(2, schema.Properties!.Count);
        Assert.Equal(["host", "port"], schema.Required);
        Assert.Equal(1, Assert.IsType<IntegerSchema>(schema.Properties["port"]).Minimum);
        Assert.Equal(65535, Assert.IsType<IntegerSchema>(schema.Properties["port"]).Maximum);
    }

    [Fact]
    public void WithDefaultAndConst_StoreJsonValues()
    {
        var schema = DataSchemaExtensions.FromInteger()
            .WithDefault(10)
            .WithConst(10);

        Assert.Equal(10, schema.Default!.Value.GetInt32());
        Assert.Equal(10, schema.Const!.Value.GetInt32());
    }

    [Fact]
    public void FromType_ThrowsForRecursiveTypeInsteadOfOverflowing()
    {
        Assert.Throws<NotSupportedException>(() => DataSchemaExtensions.FromType<RecursiveNode>());
    }

    private enum State
    {
        Off,
        On,
    }

    private sealed record MeasuredReading
    {
        [Required]
        [Range(0, 100)]
        public int Temperature { get; init; }

        [Required]
        [MinLength(1)]
        [MaxLength(3)]
        public string[] Labels { get; init; } = [];

        [JsonIgnore]
        public string Ignored { get; init; } = "";
    }

    private sealed record RecursiveNode
    {
        public RecursiveNode? Child { get; init; }
    }
}
