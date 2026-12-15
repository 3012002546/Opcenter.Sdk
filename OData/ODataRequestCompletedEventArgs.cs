using System.Net;

namespace Opcenter.Sdk;

/// <summary>
/// Contains the outcome of an Opcenter OData HTTP request.
/// </summary>
public sealed class ODataRequestCompletedEventArgs : EventArgs
{
    internal ODataRequestCompletedEventArgs(
        ODataRequestEventArgs request,
        HttpStatusCode? statusCode,
        string? responseBody,
        TimeSpan elapsed,
        Exception? exception)
    {
        Request = request;
        StatusCode = statusCode;
        ResponseBody = responseBody;
        Elapsed = elapsed;
        Exception = exception;
    }

    /// <summary>
    /// Gets the same request snapshot provided to the sending event.
    /// </summary>
    public ODataRequestEventArgs Request { get; }

    /// <summary>
    /// Gets the HTTP status code when the transport returned a response.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>
    /// Gets the response text, or null when unavailable or omitted by the event capture limit.
    /// </summary>
    public string? ResponseBody { get; }

    /// <summary>
    /// Gets the time spent sending the request and receiving its response body.
    /// </summary>
    public TimeSpan Elapsed { get; }

    /// <summary>
    /// Gets the exception when sending, receiving, or cancellation interrupted the HTTP operation.
    /// </summary>
    public Exception? Exception { get; }
}
