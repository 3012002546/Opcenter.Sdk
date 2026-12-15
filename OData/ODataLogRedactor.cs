using System.Buffers;
using System.Text;
using System.Text.Json;

namespace Opcenter.Sdk;

/// <summary>
/// Creates log text from OData event data without changing HTTP messages or event snapshots.
/// </summary>
public sealed class ODataLogRedactor
{
    private const string Mask = "***";

    private readonly HashSet<string> _sensitiveFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "Password", "RDnLPassword", "ServerCertificate", "ServerCertificates",
        "Authorization", "Cookie", "Set-Cookie", "Token", "SectionToken", "AccessToken", "access_token",
        "RefreshToken", "refresh_token", "ClientSecret", "client_secret", "ApiKey", "api_key",
        "Content", "Data", "Val"
    };

    /// <summary>
    /// Adds application-specific JSON field names to the case-insensitive default set.
    /// </summary>
    public ODataLogRedactor(params string[] additionalSensitiveFields)
    {
        ArgumentNullException.ThrowIfNull(additionalSensitiveFields);
        _sensitiveFields.UnionWith(additionalSensitiveFields);
    }

    /// <summary>
    /// Returns the server and resource path without credentials, query options or function arguments in the query.
    /// </summary>
    public static string RedactUrl(Uri requestUri)
    {
        ArgumentNullException.ThrowIfNull(requestUri);
        return requestUri.GetComponents(UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.UriEscaped);
    }

    /// <summary>
    /// Masks sensitive JSON properties at any depth. Non-JSON text and top-level scalar values are withheld.
    /// </summary>
    public string? RedactBody(string? body)
    {
        if (string.IsNullOrEmpty(body))
        {
            return body;
        }

        try
        {
            using var document = JsonDocument.Parse(body!);
            if (document.RootElement.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
            {
                return Mask;
            }

#if NETSTANDARD2_0
            using var buffer = new MemoryStream();
#else
            var buffer = new ArrayBufferWriter<byte>();
#endif
            using (var writer = new Utf8JsonWriter(buffer))
            {
                WriteElement(writer, document.RootElement);
            }
#if NETSTANDARD2_0
            return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
#else
            return Encoding.UTF8.GetString(buffer.WrittenSpan);
#endif
        }
        catch (JsonException)
        {
            return Mask;
        }
    }

    private void WriteElement(Utf8JsonWriter writer, JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                foreach (var property in element.EnumerateObject())
                {
                    var name = property.Name;
                    writer.WritePropertyName(name);
                    if (_sensitiveFields.Contains(name) || name.EndsWith("@odata.nextLink", StringComparison.OrdinalIgnoreCase)
                        || name.EndsWith("@odata.deltaLink", StringComparison.OrdinalIgnoreCase))
                    {
                        writer.WriteStringValue(Mask);
                    }
                    else
                    {
                        WriteElement(writer, property.Value);
                    }
                }
                writer.WriteEndObject();
                break;
            case JsonValueKind.Array:
                writer.WriteStartArray();
                foreach (var item in element.EnumerateArray())
                {
                    WriteElement(writer, item);
                }
                writer.WriteEndArray();
                break;
            default:
                element.WriteTo(writer);
                break;
        }
    }
}
