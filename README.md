# Serenity.WebOfThings

A .NET library for building, configuring, and serializing **W3C Web of Things (WoT) Thing Descriptions 2.0**.

The library provides immutable record models, JSON System.Text.Json converters, and fluent extension methods for common TD elements such as properties, actions, events, security schemes, links, forms, schemas, version metadata, and JSON-LD context terms.

## Installation

```powershell
dotnet add package Serenity.WebOfThings
```

The package targets .NET 11.

## Quick start

Create a Thing Description, add affordances and security, and serialize it as JSON:

```csharp
using System.Text.Json;
using Serenity.WebOfThings;
using Serenity.WebOfThings.Serialization;

var thing = ThingDescription.Create(
        "Smart Lamp",
        id: new Uri("urn:example:smart-lamp")
    )
    .WithType("https://example.org/Lamp")
    .WithDescription("en", "A controllable smart lamp")
    .WithTitle("en", "Smart Lamp")
    .WithContextTerm("example", "https://example.org/")
    .WithNoSecurity()
    .WithReadProperty<bool>(
        "powered",
        "state/powered",
        title: "Powered",
        observable: true
    )
    .WithReadWriteProperty<byte>(
        "brightness",
        "state/brightness",
        title: "Brightness",
        description: "Current brightness level",
        unit: "percent"
    )
    .WithAction<EmptyInput, int>(
        "blink",
        "actions/blink",
        title: "Blink",
        safe: false,
        idempotent: false
    )
    .WithEvent<string>(
        "statusChanged",
        "events/status",
        title: "Status changed"
    )
    .WithCollection("/things", "application/td+json");

string json = JsonSerializer.Serialize(
    thing,
    WebOfThingsJsonOptions.Default
);

Console.WriteLine(json);

public sealed record EmptyInput;
```

`ThingDescription.Create` initializes the TD 2.0 JSON-LD context and empty security collections. Fluent methods return new record instances, preserving the immutable model.

## Thing metadata

Configure common TD fields with fluent methods:

```csharp
var thing = ThingDescription.Create("Weather Station", @base: new Uri("https://weather.example/"))
    .WithType("https://example.org/WeatherStation")
    .WithContextTerm("example", "https://example.org/")
    .WithTitle("en", "Weather Station")
    .WithDescription("en", "Reports local environmental measurements")
    .WithVersion("1.0.0", model: "2026-12")
    .WithType("https://saref.etsi.org/core/Device");
```

The `WithContextTerm` method updates the JSON-LD `@context` mapping. `WithVersion` sets the TD `version.instance` and optional `version.model` fields.

## Properties

Use typed property helpers to infer JSON Schema types from .NET types:

```csharp
var thing = ThingDescription.Create("Sensor")
    .WithReadProperty<double>("temperature", "/temperature", unit: "Cel", observable: true)
    .WithReadWriteProperty<int>("interval", "/interval", unit: "s")
    .WithWritableProperty<string>("displayText", "/display");
```

The inferred schema supports booleans, strings, enums, numeric types, arrays, objects, nullable types, and nested data types. Properties can also be created explicitly from `PropertyAffordance` instances.

## Actions

Add actions with typed input and output schemas:

```csharp
var thing = ThingDescription.Create("Device")
    .WithAction<SetLevelInput, bool>(
        "setLevel",
        "/actions/set-level",
        title: "Set level",
        safe: false,
        idempotent: true
    )
    .WithAction<string>("identify", "/actions/identify")
    .WithAction("restart", "/actions/restart");

public sealed record SetLevelInput(int Level);
```

Overloads are available for input/output, input-only, and no-schema actions. The library also provides `ActionAffordance`, `EventAffordance`, and `PropertyAffordance` models for explicit construction.

## Events

Create an event with a typed payload:

```csharp
var thing = ThingDescription.Create("Sensor")
    .WithEvent<AlarmData>(
        "alarm",
        "/events/alarm",
        title: "Alarm",
        description: "Raised when a threshold is exceeded"
    );

public sealed record AlarmData(string Code, double Value);
```

## Security

Add and activate supported security schemes:

```csharp
using Serenity.WebOfThings.Security;

var thing = ThingDescription.Create("Protected Thing")
    .WithBasicAuth(description: "Basic HTTP authentication")
    .WithBearerAuth(format: "JWT", alg: "RS256")
    .WithApiKeyHeader("X-API-Key")
    .WithNoSecurity("development_nosec");
```

Built-in schemes include no security, basic authentication, bearer authentication, API key, digest, PSK, OAuth 2.0, auto, and combined schemes.

Custom schemes can be supplied with `WithSecurity`:

```csharp
var thing = ThingDescription.Create("Custom Security")
    .WithSecurity("custom_sc", new AutoSecurityScheme(), activate: true);
```

## Links

Add TD relationships and locate existing links:

```csharp
using Serenity.WebOfThings.Links;

var thing = ThingDescription.Create("Registry Item")
    .WithLink("https://device.example/td", "describedby", "application/td+json")
    .WithCollection("https://registry.example/things")
    .WithItem("https://registry.example/things/device-1")
    .WithIcon("/icon.png", "image/png", "512x512")
    .WithServiceDoc("/docs", "text/html");

IEnumerable<Link> collectionLinks = thing.LinksByRel(LinkRelations.Collection);
IEnumerable<Uri> linkedUris = thing.LinkedUris(LinkRelations.Item);
```

## Schemas and forms

Create schemas directly or build on inferred schemas:

```csharp
using Serenity.WebOfThings.Schemas;

var port = DataSchemaExtensions.FromInteger("Port", "TCP port")
    .WithRange(1, 65535);

var address = DataSchemaExtensions.FromObject("Address")
    .WithField("host", DataSchemaExtensions.FromString())
    .WithField("port", port, required: true);

var reading = DataSchemaExtensions.FromArray(
    DataSchemaExtensions.FromNumber(),
    "Readings"
);
```

Form helpers are available for reading, writing, invoking actions, and subscribing to events:

```csharp
using Serenity.WebOfThings.Forms;

var readForm = Form.Read("/properties/status", observable: true);
var readWriteForm = Form.ReadWrite("/properties/level");
var invokeForm = Form.Invoke("/actions/reset");
var subscribeForm = Form.Subscribe("/events/updated");
```

## Extension data

WoT TD allows additional fields. Serialize custom values into the TD extension data or retrieve them later:

```csharp
var thing = ThingDescription.Create("Device")
    .WithExtension("vendor", new { Manufacturer = "Example", Firmware = "2.1" });

if (thing.TryGetExtension<VendorMetadata>("vendor", out var vendor))
{
    Console.WriteLine(vendor?.Manufacturer);
}

public sealed record VendorMetadata(string Manufacturer, string Firmware);
```

## JSON serialization

Use `WebOfThingsJsonOptions.Default` for library-aware serialization. It writes indented JSON and omits null values.

```csharp
using System.Text.Json;
using Serenity.WebOfThings.Serialization;

string json = JsonSerializer.Serialize(thing, WebOfThingsJsonOptions.Default);
var roundTrip = JsonSerializer.Deserialize<ThingDescription>(json, WebOfThingsJsonOptions.Default);
```

The converters serialize polymorphic data schemas and security schemes from their concrete types and support both single and repeated TD values such as `@type`, `@context`, `security`, and forms.

## Development

Open `Serenity.WebOfThings.slnx` in Visual Studio, then run the solution build and tests.

### Work on a library at the same time

```powershell
pwsh scripts/Use-Library.ps1 Some.Library
```

This opens `Serenity.WebOfThings.Dev.slnx`. Open `Serenity.WebOfThings.slnx` again to return.

### Release

```powershell
pwsh scripts/Publish-Release.ps1            # next patch, to the feed in release.json (github)
pwsh scripts/Publish-Release.ps1 nuget.org  # override the feed once
pwsh scripts/Publish-Release.ps1 -Bump minor
```

### New PC

```powershell
gh auth login
```

Clone the repository and, for private feeds, run:

```powershell
pwsh scripts/Connect-Feeds.ps1
```
