using System.Net;
using System.Text.Json;

namespace Opcenter.Sdk;

/// <summary>
/// Describes an OData HTTP failure. Raw response data and query arguments can be sensitive.
/// </summary>
public sealed class OpcenterRequestException : HttpRequestException
{
    internal OpcenterRequestException(ODataRequestEventArgs request, HttpStatusCode? statusCode,
        string? responseBody, HttpRequestException? inner = null)
#if NETSTANDARD2_0
        : base(GetMessage(request, statusCode), inner)
#else
        : base(GetMessage(request, statusCode), inner, statusCode)
#endif
    {
#if NETSTANDARD2_0
        StatusCode = statusCode;
#endif
        RequestId = request.RequestId;
        RequestUri = request.RequestUri;
        ResponseBody = responseBody;
        if (responseBody is null)
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            if (!root.TryGetProperty("error", out var error) && !root.TryGetProperty("Error", out error))
            {
                error = root;
            }

            if (error.ValueKind == JsonValueKind.Object)
            {
                ErrorCode = ReadField(error, "code") ?? ReadField(error, "ErrorCode");
                ErrorMessage = ReadField(error, "message") ?? ReadField(error, "ErrorMessage");
            }
        }
        catch (JsonException)
        {
            // A proxy or server may return plain text or HTML instead of an OData error.
        }
    }

    /// <summary>
    /// A status-based category suitable for client diagnostics.
    /// </summary>
    public OpcenterErrorCategory Category => OpcenterFailure.FromException(this).Category;

    /// <summary>
    /// Identifies the HTTP attempt in the SDK request events.
    /// </summary>
    public Guid RequestId { get; }

    /// <summary>
    /// Gets the original request URI, including query arguments.
    /// </summary>
    public Uri RequestUri { get; }

    /// <summary>
    /// Gets the service error code, when provided.
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// Gets the service error message, when provided.
    /// </summary>
    public string? ErrorMessage { get; }

    /// <summary>
    /// Gets the unredacted error response when available.
    /// </summary>
    public string? ResponseBody { get; }

#if NETSTANDARD2_0
    /// <summary>
    /// Gets the HTTP response status when available.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }
#endif

    private static string GetMessage(ODataRequestEventArgs request, HttpStatusCode? statusCode)
        => statusCode is null ? $"Opcenter {request.Method} transport failed."
            : $"Opcenter {request.Method} failed with HTTP {(int)statusCode}.";

    private static string? ReadField(JsonElement error, string name)
    {
        if (!error.TryGetProperty(name, out var field))
        {
            return null;
        }

        return field.ValueKind switch
        {
            JsonValueKind.String => field.GetString(),
            JsonValueKind.Number => field.GetRawText(),
            JsonValueKind.Object when field.TryGetProperty("value", out var value)
                && value.ValueKind == JsonValueKind.String => value.GetString(),
            _ => null
        };
    }
}
