namespace Opcenter.Sdk;

/// <summary>
/// Contains a read-only snapshot of an outgoing Opcenter OData HTTP request.
/// </summary>
public sealed class ODataRequestEventArgs : EventArgs
{
    internal ODataRequestEventArgs(HttpMethod method, Uri requestUri, string? requestBody)
    {
        RequestId = Guid.NewGuid();
        Method = method;
        RequestUri = requestUri;
        RequestBody = requestBody;
    }

    /// <summary>
    /// Gets the identifier shared by both events for this HTTP request.
    /// </summary>
    public Guid RequestId { get; }

    /// <summary>
    /// Gets the HTTP method.
    /// </summary>
    public HttpMethod Method { get; }

    /// <summary>
    /// Gets the absolute request URI, including the query string.
    /// </summary>
    public Uri RequestUri { get; }

    /// <summary>
    /// Gets the serialized request body, or null when absent or omitted by the event capture limit.
    /// </summary>
    public string? RequestBody { get; }
}
