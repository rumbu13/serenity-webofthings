using System.Text.Json;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Security;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings.Tests;

public class SerializationTests
{
    [Fact]
    public void SerializeAndDeserialize_PreservesThingDescriptionAffordancesAndSecurity()
    {
        var original = ThingDescription.Create("Lamp", new Uri("urn:example:lamp"))
            .WithType("https://example.org/Lamp")
            .WithReadProperty<bool>("powered", "/powered", observable: true)
            .WithBearerAuth(format: "JWT", alg: "RS256")
            .WithExtension("vendor", new { Manufacturer = "Example" });

        var json = JsonSerializer.Serialize(original, WebOfThingsJsonOptions.Default);
        var restored = JsonSerializer.Deserialize<ThingDescription>(json, WebOfThingsJsonOptions.Default);

        Assert.NotNull(restored);
        Assert.Equal("Lamp", restored!.Title);
        Assert.Equal("urn:example:lamp", restored.Id!.OriginalString);
        Assert.Contains("urn:example:lamp", json);
        Assert.Contains("\"scheme\": \"bearer\"", json);
        Assert.IsType<BearerSecurityScheme>(restored.SecurityDefinitions["bearer_sc"]);
        Assert.Equal("JWT", Assert.IsType<BearerSecurityScheme>(restored.SecurityDefinitions["bearer_sc"]).Format);
        Assert.True(restored.Properties!["powered"].Observable);
        Assert.True(restored.TryGetExtension<JsonElement>("vendor", out var vendor));
        Assert.Equal("Example", vendor.GetProperty("Manufacturer").GetString());
    }

    [Theory]
    [InlineData("nosec")]
    [InlineData("basic")]
    [InlineData("bearer")]
    [InlineData("apikey")]
    [InlineData("digest")]
    [InlineData("psk")]
    [InlineData("oauth2")]
    [InlineData("auto")]
    [InlineData("combo")]
    public void SecuritySchemeConverter_RoundTripsSupportedDiscriminators(string scheme)
    {
        SecurityScheme value = scheme switch
        {
            "nosec" => new NoSecurityScheme(),
            "basic" => new BasicSecurityScheme { Description = "Basic" },
            "bearer" => new BearerSecurityScheme { Format = "JWT" },
            "apikey" => new ApiKeySecurityScheme { In = "header", Name = "X-Key" },
            "digest" => new DigestSecurityScheme { Qop = "auth" },
            "psk" => new PskSecurityScheme { Identity = "device" },
            "oauth2" => new OAuth2SecurityScheme { Flow = "implicit", Authorization = new Uri("https://example.com/authorize") },
            "auto" => new AutoSecurityScheme(),
            "combo" => new ComboSecurityScheme { OneOf = ["basic", "bearer"] },
            _ => throw new ArgumentOutOfRangeException(nameof(scheme)),
        };

        var json = JsonSerializer.Serialize<SecurityScheme>(value, WebOfThingsJsonOptions.Default);
        var restored = JsonSerializer.Deserialize<SecurityScheme>(json, WebOfThingsJsonOptions.Default);

        Assert.NotNull(restored);
        Assert.Equal(scheme, restored!.Scheme);
        Assert.Equal(value.GetType(), restored.GetType());
    }

    [Fact]
    public void DataSchemaConverter_RoundTripsConcreteSchemasAndContextTerms()
    {
        var schema = DataSchemaExtensions.FromObject("Address")
            .WithField("host", DataSchemaExtensions.FromString())
            .WithField("port", DataSchemaExtensions.FromInteger().WithRange(1, 65535), required: true);

        var options = WebOfThingsJsonOptions.Default;
        var schemaJson = JsonSerializer.Serialize<DataSchema>(schema, options);
        var restoredSchema = JsonSerializer.Deserialize<DataSchema>(schemaJson, options);

        Assert.IsType<ObjectSchema>(restoredSchema);
        var restoredObject = Assert.IsType<ObjectSchema>(restoredSchema);
        Assert.Equal(["port"], restoredObject.Required);
        Assert.IsType<StringSchema>(restoredObject.Properties!["host"]);
        Assert.Equal(65535, Assert.IsType<IntegerSchema>(restoredObject.Properties["port"]).Maximum);

        var context = ThingDescription.Create("Lamp")
            .WithContextTerm("lamp", "https://example.org/lamp/");
        var contextJson = JsonSerializer.Serialize(context, options);
        var restoredContext = JsonSerializer.Deserialize<ThingDescription>(contextJson, options);

        Assert.NotNull(restoredContext);
        Assert.Equal(2, restoredContext!.Context.Count);
        var termDictionary = Assert.IsType<ContextDefinition>(restoredContext.Context[1]) switch
        {
            IReadOnlyDictionary<string, string> dictionary => dictionary,
            _ => throw new InvalidOperationException("Expected a context term dictionary."),
        };
        Assert.Equal("https://example.org/lamp/", termDictionary["lamp"]);
    }

    [Fact]
    public void UnsupportedSecuritySchemeDiscriminator_ThrowsJsonException()
    {
        const string json = "{\"scheme\":\"unknown\"}";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SecurityScheme>(json, WebOfThingsJsonOptions.Default));
    }

    [Fact]
    public void OneOrManyConverter_ReadsScalarAndArrayAndWritesArray()
    {
        var options = WebOfThingsJsonOptions.Default;
        var scalar = JsonSerializer.Deserialize<ThingDescription>(
            "{\"title\":\"Lamp\",\"securityDefinitions\":{},\"security\":\"nosec\",\"@type\":\"Lamp\"}",
            options
        );
        var array = JsonSerializer.Deserialize<ThingDescription>(
            "{\"title\":\"Lamp\",\"securityDefinitions\":{},\"security\":[\"nosec\",\"bearer\"],\"@type\":[\"Lamp\",\"Device\"]}",
            options
        );

        Assert.Equal(["nosec"], scalar!.Security);
        Assert.Equal(["Lamp"], scalar.Type);
        Assert.Equal(["nosec", "bearer"], array!.Security);
        Assert.Equal(["Lamp", "Device"], array.Type);

        var scalarJson = JsonSerializer.Serialize(scalar, options);
        Assert.Contains("\"security\": [", scalarJson);
        Assert.Contains("\"@type\": [", scalarJson);
    }
}
