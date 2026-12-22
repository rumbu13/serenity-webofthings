using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Serenity.WebOfThings.Serialization;

namespace Serenity.WebOfThings;

/// <summary>
/// Represents a JSON-LD context definition for ContextDefinition.
/// </summary>
[JsonConverter(typeof(ContextDefinitionConverter))]
public union ContextDefinition(string, IReadOnlyDictionary<string, string>) { }
