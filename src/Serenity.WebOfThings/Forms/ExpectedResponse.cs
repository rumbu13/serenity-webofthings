using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Forms;

/// <summary>
/// Represents the ExpectedResponse record.
/// </summary>
public sealed record ExpectedResponse
{
    /// <summary>
    /// Gets or initializes the ContentType value.
    /// </summary>
    [JsonPropertyName("contentType")]
    public required string ContentType { get; init; }
}
