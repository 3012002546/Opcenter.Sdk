using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// The response from an Opcenter OData collection query.
/// </summary>
/// <typeparam name="T">
/// The type of each item returned.
/// </typeparam>
public sealed class OpcenterReadResult<T> : OpcenterResponse
{
    /// <summary>
    /// The items in the current page. An empty list represents a successful query with no rows.
    /// </summary>
    [JsonPropertyName("value")]
    public List<T>? Value { get; init; }

    /// <summary>
    /// The total number of matching items when the service includes a count.
    /// </summary>
    [JsonPropertyName("@odata.count")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long? Count { get; init; }

    /// <summary>
    /// The URL of the next page, if the service returned a partial result.
    /// </summary>
    [JsonPropertyName("@odata.nextLink")]
    public string? NextLink { get; init; }

    /// <summary>
    /// The protocol error returned by the OData service.
    /// </summary>
    [JsonPropertyName("error")]
    public ODataError? Error { get; init; }

    /// <summary>
    /// Indicates that the response contains a collection result and no OData error.
    /// </summary>
    [JsonIgnore]
    [MemberNotNullWhen(true, nameof(Value))]
    public bool Succeeded => Error is null && Value is not null;
}

/// <summary>
/// Describes an error returned by the OData service.
/// </summary>
public sealed class ODataError
{
    /// <summary>
    /// The error code supplied by the OData service.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>
    /// The error message supplied by the OData service.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
