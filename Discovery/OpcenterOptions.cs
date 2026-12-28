namespace Opcenter.Sdk;

/// <summary>
/// App scope for explicit initialization and refresh.
/// </summary>
public enum AppLoadMode
{
    /// <summary>
    /// Discover the solution's published command routes.
    /// </summary>
    All,
    /// <summary>
    /// Only preload the configured Apps.
    /// </summary>
    Specified,
    /// <summary>
    /// Load on first use and refresh previously loaded Apps.
    /// </summary>
    OnDemand
}

/// <summary>
/// Settings copied when the SDK is configured. Configuration never performs network I/O.
/// </summary>
public sealed class OpcenterOptions
{
    /// <summary>
    /// Server host and optional scheme and port.
    /// </summary>
    public string ServerAddress { get; set; } = "";

    /// <summary>
    /// Optional plant segment.
    /// </summary>
    public string? PlantId { get; set; }

    /// <summary>
    /// Login for SDK-managed authentication.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Password for SDK-managed authentication.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Optional transport owned by the caller. Use one identity per connection.
    /// </summary>
    public HttpClient? HttpClient { get; set; }

    /// <summary>
    /// Default scope used only by explicit initialization or refresh.
    /// </summary>
    public AppLoadMode LoadMode { get; set; } = AppLoadMode.All;

    /// <summary>
    /// App names for Specified mode.
    /// </summary>
    public string[] Apps { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Lifetime of successful in-memory discovery snapshots. Zero disables reuse.
    /// </summary>
    public TimeSpan CacheDuration { get; set; } = TimeSpan.FromMinutes(15);
}

/// <summary>
/// Shared entry points for discovery and dynamic operations.
/// </summary>
public static partial class OpcenterSdk
{
    /// <summary>
    /// Sets up a new connection with an empty, isolated discovery cache.
    /// </summary>
    public static void Configure(Action<OpcenterOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var options = new OpcenterOptions();
        configure(options);
        ConfigureCore(options.ServerAddress, options.PlantId, options.HttpClient, options.Username, options.Password, options);
    }

    /// <summary>
    /// Gets a snapshot of the current connection's in-memory catalog, without HTTP requests.
    /// </summary>
    public static OpcenterCatalog Catalog => GetClient().Catalog;

    /// Fetches an App document or the solution OpenAPI document without updating the cache.
    public static Task<OpcenterOpenApi> GetOpenApiAsync(string? app = null, CancellationToken cancellationToken = default)
        => GetClient().GetOpenApiAsync(app, cancellationToken);

    /// <summary>
    /// Preloads the configured scope. Inspect Issues for partial discovery failures.
    /// </summary>
    public static Task<OpcenterCatalog> InitializeAsync(CancellationToken cancellationToken = default)
        => GetClient().InitializeAsync(cancellationToken);

    /// <summary>
    /// Loads the specified App, reusing valid cached documents.
    /// </summary>
    public static Task<OpcenterCatalog> LoadAppAsync(string app, CancellationToken cancellationToken = default)
        => DiscoverAsync(app, cancellationToken);

    /// <summary>
    /// Discovers a single App.
    /// </summary>
    public static Task<OpcenterCatalog> DiscoverAsync(string app, CancellationToken cancellationToken = default)
        => GetClient().DiscoverAsync(new[] { app }, cancellationToken);

    /// <summary>
    /// Discovers only the requested Apps.
    /// </summary>
    public static Task<OpcenterCatalog> DiscoverAsync(IEnumerable<string> apps, CancellationToken cancellationToken = default)
        => GetClient().DiscoverAsync(apps, cancellationToken);

    /// <summary>
    /// Loads the solution's OpenAPI document and App metadata.
    /// </summary>
    public static Task<OpcenterCatalog> DiscoverAllAsync(CancellationToken cancellationToken = default)
        => GetClient().DiscoverAllAsync(cancellationToken);

    /// <summary>
    /// Refreshes the configured scope, bypassing cached results.
    /// </summary>
    public static Task<OpcenterCatalog> RefreshAsync(CancellationToken cancellationToken = default)
        => GetClient().RefreshAsync(cancellationToken);

    /// <summary>
    /// Refreshes one App, independently of the configured preload scope.
    /// </summary>
    public static Task<OpcenterCatalog> RefreshAsync(string app, CancellationToken cancellationToken = default)
        => GetClient().RefreshAsync(app, cancellationToken);

    /// <summary>
    /// Clears one App or all current discovery entries. No network requests are made.
    /// </summary>
    public static void ClearCache(string? app = null) => GetClient().ClearCache(app);

    /// <summary>
    /// Rechecks a published endpoint against fresh documents. Defaults to a command.
    /// </summary>
    public static Task<ContractCheck> CheckContractAsync(string app, string name, string expectedVersion,
        ContractKind kind = ContractKind.Command, CancellationToken cancellationToken = default)
        => GetClient().CheckContractAsync(app, name, expectedVersion, kind, cancellationToken);
}
