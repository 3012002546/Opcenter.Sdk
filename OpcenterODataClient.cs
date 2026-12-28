using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// Sends queries and public commands through the Opcenter OData Service Layer.
/// </summary>
public sealed partial class OpcenterODataClient
{
    private static readonly JsonSerializerOptions ODataJson = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;
    private readonly bool _requiresSdkToken;
    private readonly OpcenterTokenProvider? _tokenProvider;

    private static class ExpandedResponse<T>
    {
        internal static readonly JsonSerializerOptions Options = ODataFacetConverter<T>.CreateOptions(ODataJson);
    }

    private static JsonSerializerOptions GetReadOptions<T>(string? query)
    {
        return query is not null && query.IndexOf("Facets", StringComparison.Ordinal) >= 0
            ? ExpandedResponse<T>.Options : ODataJson;
    }

    /// <summary>
    /// Creates an Opcenter client for a deployed solution.
    /// </summary>
    /// <param name="httpClient">
    /// The caller-owned HTTP client configured for Opcenter authentication.
    /// </param>
    /// <param name="applicationRoot">
    /// The App service root, for example https://server/sit-svc/PlantId/Application/.
    /// </param>
    public OpcenterODataClient(HttpClient httpClient, Uri applicationRoot)
        : this(httpClient, applicationRoot, null, requiresSdkToken: false)
    {
    }

    internal OpcenterODataClient(
        HttpClient httpClient,
        Uri applicationRoot,
        OpcenterTokenProvider? tokenProvider,
        bool requiresSdkToken)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(applicationRoot);

        if (!applicationRoot.IsAbsoluteUri
            || applicationRoot.Scheme is not ("http" or "https")
            || applicationRoot.Query.Length != 0
            || applicationRoot.Fragment.Length != 0)
        {
            throw new ArgumentException("The application root must be an absolute HTTP or HTTPS URL without a query or fragment.",
                nameof(applicationRoot));
        }

        _httpClient = httpClient;
        ApplicationRoot = new Uri(applicationRoot.AbsoluteUri.TrimEnd('/') + "/");
        _requiresSdkToken = requiresSdkToken;
        _tokenProvider = tokenProvider;
    }

    internal Uri ApplicationRoot { get; }

    /// <summary>
    /// Invokes a published Opcenter command and returns its typed result.
    /// </summary>
    /// <typeparam name="TRequest">
    /// The command input type inferred from the endpoint.
    /// </typeparam>
    /// <typeparam name="TResponse">
    /// The command result type inferred from the endpoint.
    /// </typeparam>
    /// <param name="endpoint">
    /// The endpoint for the published command.
    /// </param>
    /// <param name="request">
    /// The command input sent in the OData request body.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP operation and response read.
    /// </param>
    /// <returns>
    /// The Opcenter command result, including any business error.
    /// </returns>
    public async Task<TResponse> InvokeAsync<TRequest, TResponse>(
        CommandEndpoint<TRequest, TResponse> endpoint,
        TRequest request,
        CancellationToken cancellationToken = default)
        where TRequest : class
        where TResponse : CommandResponse
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        RequestParameterBinder<TRequest>.ValidateCommand(request);

        return await SendCommandAsync(endpoint.App, endpoint.Name, request, payload =>
            payload.Deserialize<TResponse>(ODataJson)
                ?? throw new JsonException($"Opcenter {endpoint.Name} returned an empty command result."),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<TResult> SendCommandAsync<TRequest, TResult>(string app, string name, TRequest request,
        Func<JsonElement, TResult> readResult, CancellationToken cancellationToken) where TRequest : class
    {
        var body = new OpcenterRequest<TRequest>(request);
        var commandPath = $"{app}/odata/{name}";
        var commandUri = new Uri(ApplicationRoot, commandPath);
        using var message = new HttpRequestMessage(HttpMethod.Post, commandUri)
        {
            Content = JsonContent.Create(body, options: ODataJson)
        };
        using var result = await SendAsync(message, cancellationToken).ConfigureAwait(false);

        using var stream = await result.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
        var payload = document.RootElement;
        if (payload.ValueKind != JsonValueKind.Object
            || !payload.TryGetProperty(nameof(CommandResponse.Succeeded), out var succeeded)
            || succeeded.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            throw new JsonException($"Opcenter {commandPath} did not return a command result with Succeeded.");
        }

        return readResult(payload);
    }

    /// <summary>
    /// Reads the first page of an Opcenter OData entity collection.
    /// </summary>
    /// <typeparam name="T">
    /// The entity model returned in the collection.
    /// </typeparam>
    /// <param name="app">
    /// The App that exposes the entity set.
    /// </param>
    /// <param name="entitySet">
    /// The published OData entity set name.
    /// </param>
    /// <param name="query">
    /// Optional OData query options with any required URL encoding.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP operation and response read.
    /// </param>
    public async Task<OpcenterReadResult<T>> QueryAsync<T>(
        string app,
        string entitySet,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        return await ReadPageAsync<T>(GetQueryAddress(app, entitySet, query), GetReadOptions<T>(query), cancellationToken)
            .ConfigureAwait(false);
    }

    internal Task<OpcenterReadResult<TResponse>> QueryReadingFunctionAsync<TRequest, TResponse>(
        string app,
        string functionName,
        TRequest request,
        string? query,
        CancellationToken cancellationToken)
        where TRequest : class
    {
        ArgumentNullException.ThrowIfNull(request);
        ODataRoute.ValidateSegment(app, nameof(app));
        ODataRoute.ValidateSegment(functionName, nameof(functionName));

        var options = query?.TrimStart('?');
        if (options is not null && options.Split('&').Any(option =>
            string.Equals(Uri.UnescapeDataString(option.Split(new[] { '=' }, 2)[0]), "@x", StringComparison.Ordinal)))
        {
            throw new ArgumentException("The @x alias is reserved for Reading Function parameters.", nameof(query));
        }

        var parameters = Uri.EscapeDataString(JsonSerializer.Serialize(request, ODataJson));
        var queryString = string.IsNullOrEmpty(options) ? $"@x={parameters}" : $"@x={parameters}&{options}";
        var address = BuildReadAddress(app, $"{functionName}(function=@x)", queryString);
        return ReadPageAsync<TResponse>(address, GetReadOptions<TResponse>(query), cancellationToken);
    }

    internal async Task<OpcenterReadResult<T>> ReadCollectionAsync<T>(
        string app, string entitySet, string? query, int? limit, CancellationToken cancellationToken)
    {
        OpcenterReadResult<T>? result = null;
        await foreach (var page in ReadPagesAsync<T>(app, entitySet, query, limit, cancellationToken).ConfigureAwait(false))
        {
            if (result is null)
            {
                result = new OpcenterReadResult<T> { Context = page.Context, Count = page.Count, Value = page.Value };
            }
            else
            {
                result.Value!.AddRange(page.Value!);
            }
        }

        return result ?? throw new JsonException("Opcenter did not return any OData page.");
    }

    internal async IAsyncEnumerable<OpcenterReadResult<T>> ReadPagesAsync<T>(
        string app, string entitySet, string? query, int? limit, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var address = GetQueryAddress(app, entitySet, query);
        var options = GetReadOptions<T>(query);
        var visited = new HashSet<Uri> { address };
        while (true)
        {
            var page = await ReadPageAsync<T>(address, options, cancellationToken).ConfigureAwait(false);
            if (!page.Succeeded)
            {
                throw new JsonException(page.Error?.Message ?? "Opcenter did not return an OData entity collection.");
            }

            if (limit is int remaining)
            {
                if (page.Value.Count > remaining)
                {
                    page.Value.RemoveRange(remaining, page.Value.Count - remaining);
                }
                limit -= page.Value.Count;
            }

            yield return page;
            if (limit == 0 || string.IsNullOrWhiteSpace(page.NextLink))
            {
                yield break;
            }

            if (!Uri.TryCreate(address, page.NextLink, out var next)
                || Uri.Compare(address, next, UriComponents.SchemeAndServer, UriFormat.UriEscaped,
                    StringComparison.OrdinalIgnoreCase) != 0
                || next.AbsolutePath != address.AbsolutePath || next.UserInfo.Length != 0 || next.Fragment.Length != 0
                || !visited.Add(next))
            {
                throw new JsonException("Opcenter returned an invalid or repeated OData next link for this entity set.");
            }

            address = next;
        }
    }

    internal Uri GetQueryAddress(string app, string entitySet, string? query)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        ODataRoute.ValidateSegment(entitySet, nameof(entitySet));
        return BuildReadAddress(app, entitySet, query);
    }

    private Uri BuildReadAddress(string app, string resourcePath, string? query)
    {
        return new UriBuilder(new Uri(ApplicationRoot, $"{app}/odata/{resourcePath}"))
        {
            Query = query ?? string.Empty
        }.Uri;
    }

    private async Task<OpcenterReadResult<T>> ReadPageAsync<T>(
        Uri address, JsonSerializerOptions options, CancellationToken cancellationToken)
    {
        using var result = await GetAsync(address, cancellationToken).ConfigureAwait(false);
        return await result.Content.ReadFromJsonAsync<OpcenterReadResult<T>>(options, cancellationToken)
            .ConfigureAwait(false) ?? throw new JsonException("Opcenter returned an empty OData query result.");
    }

    private async Task<HttpResponseMessage> GetAsync(Uri address, CancellationToken cancellationToken)
    {
        async Task<HttpResponseMessage> Once()
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, address);
            return await SendAsync(message, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            return await Once().ConfigureAwait(false);
        }
        catch (OpcenterRequestException error) when (_tokenProvider is not null
            && error.StatusCode == HttpStatusCode.Unauthorized && error.InnerException is null)
        {
            // SendAsync invalidated this token. Only retry SDK-authenticated reads, never a command.
            cancellationToken.ThrowIfCancellationRequested();
            return await Once().ConfigureAwait(false);
        }
    }

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage message, CancellationToken cancellationToken)
    {
        var token = _tokenProvider is null
            ? null
            : await _tokenProvider.GetTokenAsync(cancellationToken).ConfigureAwait(false);
        if (token is not null)
        {
            message.Headers.Authorization = token.Header;
        }
        else if (_requiresSdkToken)
        {
            throw new InvalidOperationException("Supply the Opcenter username and password or an authenticated HttpClient to OpcenterSdk.Configure.");
        }

        var (sending, completed) = OpcenterSdk.GetRequestHandlers();
        var bodyLimit = sending is null && completed is null ? 0 : OpcenterSdk.MaxEventBodyBytes;
        string? requestBody = null;
        if (bodyLimit > 0 && message.Content is not null)
        {
            // JsonContent has no known length until serialized. Reuse its buffer for the actual POST.
            cancellationToken.ThrowIfCancellationRequested();
            await message.Content.LoadIntoBufferAsync().ConfigureAwait(false);
            if (message.Content.Headers.ContentLength <= bodyLimit)
            {
                requestBody = await message.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        var request = new ODataRequestEventArgs(message.Method, message.RequestUri!, requestBody);
        Notify(sending, request);

        // The default HTTP completion mode also buffers the response body within the request timeout.
        var timer = completed is null ? null : Stopwatch.StartNew();
        HttpResponseMessage result;
        try
        {
            result = await _httpClient.SendAsync(message, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            timer?.Stop();
#if NETSTANDARD2_0
            HttpStatusCode? status = null;
#else
            var status = (exception as HttpRequestException)?.StatusCode;
#endif
            var failure = exception is HttpRequestException transport
                ? new OpcenterRequestException(request, status, null, transport) : null;
            if (timer is not null)
            {
                Notify(completed, new ODataRequestCompletedEventArgs(request, null, null, timer.Elapsed, failure ?? exception));
            }

            if (failure is not null)
            {
                throw failure;
            }

            throw;
        }

        timer?.Stop();
        if (token is not null && result.StatusCode == HttpStatusCode.Unauthorized)
        {
            _tokenProvider?.Invalidate(token);
        }

        var content = OpcenterSdk.GetResponseContent(result);
        var captureResponse = timer is not null && bodyLimit > 0 && content.Headers.ContentLength <= bodyLimit;
        var body = captureResponse || !result.IsSuccessStatusCode
            ? await CaptureResponseBodyAsync(content).ConfigureAwait(false) : null;
        if (timer is not null)
        {
            Notify(completed, new ODataRequestCompletedEventArgs(request, result.StatusCode,
                captureResponse ? body : null, timer.Elapsed, null));
        }

        if (!result.IsSuccessStatusCode)
        {
            using (result)
            {
                throw new OpcenterRequestException(request, result.StatusCode, body);
            }
        }

        return result;
    }

    private static async Task<string?> CaptureResponseBodyAsync(HttpContent content)
    {
        try
        {
            return await content.ReadAsStringAsync().ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // An invalid response charset must not change normal response handling.
            return null;
        }
    }

    private void Notify<TEventArgs>(EventHandler<TEventArgs>? handlers, TEventArgs args) where TEventArgs : EventArgs
    {
        if (handlers is null)
        {
            return;
        }

        foreach (EventHandler<TEventArgs> handler in handlers.GetInvocationList())
        {
            try
            {
                handler(this, args);
            }
            catch (Exception)
            {
                // Keep logging failures from affecting the request or other subscribers.
            }
        }
    }
}
