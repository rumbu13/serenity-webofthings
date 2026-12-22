using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Links;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Security;

namespace Serenity.WebOfThings.Tests;

public class ThingDescriptionTests
{
    [Fact]
    public void Create_SetsRequiredMetadataAndSecurityCollections()
    {
        var id = new Uri("urn:example:lamp");
        var baseUri = new Uri("https://example.com/things/lamp/");

        var thing = ThingDescription.Create("Lamp", id, baseUri);

        Assert.Equal("Lamp", thing.Title);
        Assert.Same(id, thing.Id);
        Assert.Same(baseUri, thing.Base);
        Assert.Empty(thing.SecurityDefinitions);
        Assert.Empty(thing.Security);
        Assert.Equal(
            "https://www.w3.org/2022/wot/td/v2",
            Assert.Single(thing.Context) switch
            {
                string uri => uri,
                _ => null,
            }
        );
    }

    [Fact]
    public void FluentMetadata_ReturnsUpdatedCopyWithoutMutatingOriginal()
    {
        var original = ThingDescription.Create("Weather Station");

        var updated = original
            .WithType("https://example.org/WeatherStation")
            .WithTitle("en", "Weather Station")
            .WithDescription("en", "Reports local readings")
            .WithVersion("1.0.0", "2026-12");

        Assert.Null(original.Type);
        Assert.Null(original.Titles);
        Assert.Null(original.Version);
        Assert.Equal(["https://example.org/WeatherStation"], updated.Type);
        Assert.Equal("Weather Station", updated.Titles!["en"]);
        Assert.Equal("Reports local readings", updated.Descriptions!["en"]);
        Assert.Equal("1.0.0", updated.Version!.Instance);
        Assert.Equal("2026-12", updated.Version.Model);
    }

    [Fact]
    public void WithContextTerm_MergesTermsIntoOneDictionaryEntry()
    {
        var thing = ThingDescription.Create("Lamp")
            .WithContextTerm("lamp", "https://example.org/lamp/");

        Assert.Equal(2, thing.Context.Count);
        var terms = Assert.IsType<ContextDefinition>(thing.Context[1]) switch
        {
            IReadOnlyDictionary<string, string> dictionary => dictionary,
            _ => throw new InvalidOperationException("Expected a context term dictionary."),
        };
        Assert.Equal("https://example.org/lamp/", terms["lamp"]);

        var updated = thing.WithContextTerm("vendor", "https://example.org/vendor/");

        Assert.Equal(2, updated.Context.Count);
        var updatedTerms = Assert.Single(updated.Context, item => item is IReadOnlyDictionary<string, string>) switch
        {
            IReadOnlyDictionary<string, string> dictionary => dictionary,
            _ => throw new InvalidOperationException("Expected a context term dictionary."),
        };
        Assert.Equal("https://example.org/lamp/", updatedTerms["lamp"]);
        Assert.Equal("https://example.org/vendor/", updatedTerms["vendor"]);
    }

    [Fact]
    public void PropertyFactories_CreateReadableWritableAndWriteOnlyAffordances()
    {
        var thing = ThingDescription.Create("Device")
            .WithReadProperty<int>("temperature", "/temperature", title: "Temperature", unit: "Cel", observable: true)
            .WithWritableProperty<string>("display", "/display", description: "Display text", unit: "text");

        var temperature = Assert.Single(thing.Properties!, pair => pair.Key == "temperature").Value;
        Assert.Equal("integer", temperature.SchemaType);
        Assert.True(temperature.ReadOnly);
        Assert.True(temperature.Observable);
        Assert.Equal("Cel", temperature.Unit);
        Assert.Equal(["readproperty", "observeproperty"], temperature.Forms.Single().Op);

        var display = Assert.Single(thing.Properties!, pair => pair.Key == "display").Value;
        Assert.Equal("string", display.SchemaType);
        Assert.True(display.WriteOnly);
        Assert.Equal("Display text", display.Description);
        Assert.Equal(["writeproperty"], display.Forms.Single().Op);
    }

    [Fact]
    public void ActionAndEventFactories_CreateExpectedFormsAndSchemas()
    {
        var thing = ThingDescription.Create("Controller")
            .WithAction<int, bool>("setLevel", "/actions/set-level", safe: false, idempotent: true)
            .WithEvent<string>("statusChanged", "/events/status", title: "Status changed");

        var action = Assert.Single(thing.Actions!).Value;
        Assert.Equal("integer", action.Input!.SchemaType);
        Assert.Equal("boolean", action.Output!.SchemaType);
        Assert.False(action.Safe);
        Assert.True(action.Idempotent);
        Assert.Equal(["invokeaction"], action.Forms.Single().Op);

        var @event = Assert.Single(thing.Events!).Value;
        Assert.Equal("string", @event.Data!.SchemaType);
        Assert.Equal("Status changed", @event.Title);
        Assert.Equal(["subscribeevent"], @event.Forms.Single().Op);
    }

    [Fact]
    public void PropertyFactories_CoverReadWriteApiKeyAndNoSecurityHelpers()
    {
        var thing = ThingDescription.Create("Configured Device")
            .WithReadWriteProperty<double>(
                "target",
                "/target",
                title: "Target",
                description: "Target value",
                unit: "Cel",
                observable: true
            )
            .WithApiKeyHeader("X-Device-Key", "device_key")
            .WithNoSecurity("dev_nosec");

        var target = Assert.Single(thing.Properties!).Value;
        Assert.Equal("number", target.SchemaType);
        Assert.False(target.ReadOnly);
        Assert.True(target.Observable);
        Assert.Equal(["readproperty", "writeproperty", "observeproperty"], target.Forms.Single().Op);

        var apiKey = Assert.IsType<ApiKeySecurityScheme>(thing.SecurityDefinitions["device_key"]);
        Assert.Equal("header", apiKey.In);
        Assert.Equal("X-Device-Key", apiKey.Name);
        Assert.Contains("dev_nosec", thing.Security);
    }

    [Fact]
    public void SecurityAndLinkExtensions_PreserveDefinitionsAndRelationshipFilters()
    {
        var thing = ThingDescription.Create("Protected Registry Item")
            .WithBasicAuth("basic", "Basic credentials", activate: true)
            .WithSecurity("development", new NoSecurityScheme(), activate: false)
            .WithCollection("https://registry.example/things")
            .WithItem("https://registry.example/things/device-1");

        Assert.Contains("basic", thing.Security);
        Assert.DoesNotContain("development", thing.Security);
        Assert.IsType<BasicSecurityScheme>(thing.SecurityDefinitions["basic"]);
        Assert.IsType<NoSecurityScheme>(thing.SecurityDefinitions["development"]);

        Assert.Equal("https://registry.example/things", Assert.Single(thing.LinksByRel(LinkRelations.Collection)).Href);
        Assert.Equal(
            new Uri("https://registry.example/things/device-1"),
            Assert.Single(thing.LinkedUris(LinkRelations.Item))
        );

        var linked = thing
            .WithIcon("/icon.png", "image/png", "512x512")
            .WithServiceDoc("/docs", "text/html");

        Assert.Equal("image/png", Assert.Single(linked.LinksByRel(LinkRelations.Icon)).Type);
        Assert.Equal("512x512", Assert.Single(linked.LinksByRel(LinkRelations.Icon)).Sizes);
        Assert.Equal("text/html", Assert.Single(linked.LinksByRel(LinkRelations.ServiceDoc)).Type);
    }

    [Fact]
    public void ExtensionData_RoundTripsStronglyTypedValue()
    {
        var thing = ThingDescription.Create("Vendor Device")
            .WithExtension("vendor", new VendorMetadata("Example", "2.1"));

        Assert.True(thing.TryGetExtension<VendorMetadata>("vendor", out var vendor));
        Assert.NotNull(vendor);
        Assert.Equal("Example", vendor!.Manufacturer);
        Assert.Equal("2.1", vendor.Firmware);
        Assert.Null(thing.GetExtension<VendorMetadata>("missing"));
    }

    [Fact]
    public void FindUnboundUriVariables_IgnoresDeclaredAndReturnsUniqueMissingVariables()
    {
        var affordance = AffordanceExtensions.CreateAction(
            "/devices/{deviceId}/set/{level}",
            input: DataSchemaExtensions.FromInteger()
        ).WithUriVariable("deviceId", DataSchemaExtensions.FromString());

        Assert.Equal(["level"], affordance.FindUnboundUriVariables());
    }

    private sealed record VendorMetadata(string Manufacturer, string Firmware);
}
