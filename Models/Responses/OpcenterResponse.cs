using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// Base for responses returned by the Opcenter OData Service Layer.
/// </summary>
public abstract class OpcenterResponse
{
    /// <summary>
    /// The OData context URL describing the response payload.
    /// </summary>
    [JsonPropertyName("@odata.context")]
    public string? Context { get; init; }
}
