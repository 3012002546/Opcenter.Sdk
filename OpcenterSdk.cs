using System.Net;
using System.Net.Sockets;

namespace Opcenter.Sdk;

/// <summary>
/// Configures the shared Opcenter connection for OData queries and commands.
/// </summary>
public static partial class OpcenterSdk
{
    private static readonly HttpClient DefaultHttpClient = new(CreateHandler());

#if NETSTANDARD2_0
    internal static HttpClientHandler CreateHandler() => new() { AllowAutoRedirect = false };
#else
    internal static SocketsHttpHandler CreateHandler() => new()
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        AllowAutoRedirect = false
    };
#endif

    // Older handlers may leave Content null. Match .NET 6's empty body semantics
    // and let the response dispose the replacement along with its other content.
    internal static HttpContent GetResponseContent(HttpResponseMessage response)
        => response.Content ??= new ByteArrayContent(Array.Empty<byte>());

    private static OpcenterODataClient? _client;
    private static int _maxEventBodyBytes = int.MaxValue;

    /// <summary>
    /// Sets the byte limit for each OData event body. Zero disables capture. Oversized bodies are omitted.
    /// The default preserves full capture for existing subscribers.
    /// </summary>
    public static int MaxEventBodyBytes
    {
        get => Volatile.Read(ref _maxEventBodyBytes);
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            Volatile.Write(ref _maxEventBodyBytes, value);
        }
    }

    /// <summary>
    /// Raised immediately before an OData HTTP request is sent.
    /// </summary>
    public static event EventHandler<ODataRequestEventArgs>? RequestSending;

    /// <summary>
    /// Raised after an OData HTTP response is received or the HTTP operation fails.
    /// </summary>
    public static event EventHandler<ODataRequestCompletedEventArgs>? RequestCompleted;

    /// <summary>
    /// Configures the Opcenter server, optional plant, and authentication for the current process.
    /// </summary>
    /// <param name="serverAddress">
    /// The server IP or DNS name, optionally including a port and an HTTP or HTTPS scheme. Defaults to HTTPS.
    /// </param>
    /// <param name="plantId">
    /// The optional plant identifier. An empty value uses the Application route without a plant segment.
    /// </param>
    /// <param name="httpClient">
    /// An optional caller-owned HTTP client. It can supply authentication when the SDK has no credentials configured.
    /// </param>
    /// <param name="username">
    /// The Opcenter username used for SDK-managed token acquisition.
    /// </param>
    /// <param name="password">
    /// The Opcenter password used for SDK-managed token acquisition.
    /// </param>
    public static void Configure(
        string serverAddress,
        string? plantId = null,
        HttpClient? httpClient = null,
        string? username = null,
        string? password = null)
        => ConfigureCore(serverAddress, plantId, httpClient, username, password, new OpcenterOptions());

    private static void ConfigureCore(string serverAddress, string? plantId, HttpClient? httpClient,
        string? username, string? password, OpcenterOptions options)
    {
        ArgumentNullException.ThrowIfNull(serverAddress);

        var address = serverAddress.Trim();
        if (IPAddress.TryParse(address, out var ipAddress) && ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
        {
            address = $"[{ipAddress}]";
        }

        var serverUrl = address.IndexOf("://", StringComparison.Ordinal) >= 0 ? address : $"https://{address}";
        if (!Uri.TryCreate(serverUrl, UriKind.Absolute, out var server)
            || server.Scheme is not ("http" or "https")
            || string.IsNullOrEmpty(server.Host)
            || server.AbsolutePath != "/"
            || server.UserInfo.Length != 0
            || server.Query.Length != 0
            || server.Fragment.Length != 0)
        {
            throw new ArgumentException("Specify the Opcenter server IP address or DNS name and optional port.",
                nameof(serverAddress));
        }

        var plant = plantId?.Trim();
        if (plant is "." or ".." || (plant is not null && (plant.Contains('/') || plant.Contains('\\'))))
        {
            throw new ArgumentException("The plant ID must be a single path segment.", nameof(plantId));
        }

        var applicationPath = string.IsNullOrEmpty(plant)
            ? "sit-svc/Application/"
            : $"sit-svc/{Uri.EscapeDataString(plant)}/Application/";
        var applicationRoot = new Uri(server, applicationPath);
        var transport = httpClient ?? DefaultHttpClient;
        OpcenterTokenProvider? tokenProvider = null;
        if (username is not null || password is not null)
        {
            ArgumentNullException.ThrowIfNull(username);
            ArgumentNullException.ThrowIfNull(password);
            tokenProvider = new OpcenterTokenProvider(transport, applicationRoot, username!, password!);
        }

        var client = new OpcenterODataClient(transport, applicationRoot, tokenProvider,
            requiresSdkToken: httpClient is null);
        client.SetDiscoveryOptions(options);
        Volatile.Write(ref _client, client);
    }

    /// <summary>
    /// Executes a typed endpoint using the configured Opcenter connection.
    /// </summary>
    /// <typeparam name="TRequest">
    /// The command input type inferred from the endpoint.
    /// </typeparam>
    /// <typeparam name="TResponse">
    /// The command result type inferred from the endpoint.
    /// </typeparam>
    /// <param name="endpoint">
    /// The typed endpoint for the published command.
    /// </param>
    /// <param name="request">
    /// The command input passed to the endpoint.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public static Task<TResponse> InvokeAsync<TRequest, TResponse>(
        CommandEndpoint<TRequest, TResponse> endpoint,
        TRequest request,
        CancellationToken cancellationToken = default)
        where TRequest : class
        where TResponse : CommandResponse
    {
        return GetClient().InvokeAsync(endpoint, request, cancellationToken);
    }

    /// <summary>
    /// Reads an OData entity collection using the configured Opcenter connection.
    /// </summary>
    /// <typeparam name="T">
    /// The entity model returned in the collection.
    /// </typeparam>
    /// <param name="app">
    /// The App that publishes the entity set.
    /// </param>
    /// <param name="entitySet">
    /// The published OData entity set name.
    /// </param>
    /// <param name="query">
    /// Optional OData query options with any required URL encoding.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the HTTP requests and response reads.
    /// </param>
    public static Task<OpcenterReadResult<T>> QueryAsync<T>(
        string app,
        string entitySet,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        return GetClient().QueryAsync<T>(app, entitySet, query, cancellationToken);
    }

    /// <summary>
    /// Reads the current OData V4 schema for a single App.
    /// </summary>
    public static Task<OpcenterMetadata> GetMetadataAsync(string app, CancellationToken cancellationToken = default)
        => GetClient().GetMetadataAsync(app, cancellationToken);

    /// <summary>
    /// Checks the current connection and optionally reads one entity without returning its values.
    /// </summary>
    public static Task<OpcenterConnectionResult> CheckConnectionAsync(string app, string? entity = null,
        CancellationToken cancellationToken = default)
        => GetClient().CheckConnectionAsync(app, entity, cancellationToken);

    internal static Task<OpcenterReadResult<TResponse>> QueryReadingFunctionAsync<TRequest, TResponse>(
        string app,
        string functionName,
        TRequest request,
        string? query,
        CancellationToken cancellationToken)
        where TRequest : class
    {
        return GetClient().QueryReadingFunctionAsync<TRequest, TResponse>(app, functionName, request, query, cancellationToken);
    }

    internal static async Task<List<T>> QueryEntitiesAsync<T>(
        string app,
        string entitySet,
        string? query,
        CancellationToken cancellationToken)
    {
        var result = await GetClient().ReadCollectionAsync<T>(app, entitySet, query, null, cancellationToken)
            .ConfigureAwait(false);
        return result.Value!;
    }

    internal static Uri ApplicationRoot => GetClient().ApplicationRoot;

    internal static Uri GetQueryAddress(string app, string entitySet, string query)
    {
        return GetClient().GetQueryAddress(app, entitySet, query);
    }

    internal static (
        EventHandler<ODataRequestEventArgs>? Sending,
        EventHandler<ODataRequestCompletedEventArgs>? Completed) GetRequestHandlers()
    {
        return (RequestSending, RequestCompleted);
    }

    internal static OpcenterODataClient GetClient()
    {
        return Volatile.Read(ref _client)
            ?? throw new InvalidOperationException("Call OpcenterSdk.Configure with the Opcenter server address before sending requests.");
    }
}
