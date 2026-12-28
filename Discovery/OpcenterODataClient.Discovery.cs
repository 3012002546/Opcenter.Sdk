using System.Collections.Concurrent;
using System.Text.Json;

namespace Opcenter.Sdk;

public sealed partial class OpcenterODataClient
{
    private sealed class Slot
    {
        internal readonly SemaphoreSlim Gate = new(1, 1);
        internal volatile OpcenterAppCatalog? Current;
        internal bool RefreshFailed;
    }

    private readonly ConcurrentDictionary<string, Slot> _slots = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _parallel = new(4, 4);
    private readonly SemaphoreSlim _solutionGate = new(1, 1);
    private string[] _solutionApps = Array.Empty<string>();
    private DateTimeOffset _solutionLoadedAt;
    private AppLoadMode _loadMode;
    private string[] _configured = Array.Empty<string>();
    private TimeSpan _lifetime = TimeSpan.FromMinutes(15);

    internal void SetDiscoveryOptions(OpcenterOptions options)
    {
        _configured = ValidateApps(options.Apps);
        _loadMode = options.LoadMode;
        _lifetime = options.CacheDuration;
        if (!Enum.IsDefined(typeof(AppLoadMode), _loadMode) || _lifetime < TimeSpan.Zero ||
            _loadMode == AppLoadMode.Specified && _configured.Length == 0)
            throw new ArgumentException("Check the App scope, names and cache duration.", nameof(options));
    }

    private static string[] ValidateApps(IEnumerable<string> apps)
    {
        ArgumentNullException.ThrowIfNull(apps);
        var names = apps.Distinct(StringComparer.Ordinal).ToArray();
        foreach (var app in names) ODataRoute.ValidateSegment(app, nameof(apps));
        return names;
    }

    /// <summary>
    /// Current connection snapshot. An unsuccessful refresh does not replace a successful cached entry.
    /// </summary>
    public OpcenterCatalog Catalog => new(_slots.Values.Select(s => s.Current).OfType<OpcenterAppCatalog>());

    /// <summary>
    /// Clears entries from this connection, including pending cache publications.
    /// </summary>
    public void ClearCache(string? app = null)
    {
        if (app == null) _slots.Clear();
        else _slots.TryRemove(app, out _);
    }

    /// <summary>
    /// Preloads the selected scope without starting any background work.
    /// </summary>
    public Task<OpcenterCatalog> InitializeAsync(CancellationToken cancellationToken = default)
        => ScopeAsync(false, cancellationToken);

    /// <summary>
    /// Refreshes just the selected scope.
    /// </summary>
    public Task<OpcenterCatalog> RefreshAsync(CancellationToken cancellationToken = default)
        => ScopeAsync(true, cancellationToken);

    private Task<OpcenterCatalog> ScopeAsync(bool refresh, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        return _loadMode switch
        {
            AppLoadMode.Specified => LoadManyAsync(_configured, refresh, null, token),
            AppLoadMode.OnDemand => refresh
                ? LoadManyAsync(Catalog.Apps.Keys, true, null, token)
                : Task.FromResult(Catalog),
            _ => SolutionAsync(refresh, token)
        };
    }

    /// <summary>
    /// Refreshes one App. Check Issues on the returned snapshot before use.
    /// </summary>
    public Task<OpcenterCatalog> RefreshAsync(string app, CancellationToken cancellationToken = default)
        => LoadManyAsync(new[] { app }, true, null, cancellationToken);

    /// <summary>
    /// Loads a single App.
    /// </summary>
    public Task<OpcenterCatalog> DiscoverAsync(string app, CancellationToken cancellationToken = default)
        => DiscoverAsync(new[] { app }, cancellationToken);

    /// <summary>
    /// Loads the supplied Apps and reports failures per source.
    /// </summary>
    public Task<OpcenterCatalog> DiscoverAsync(IEnumerable<string> apps, CancellationToken cancellationToken = default)
        => LoadManyAsync(apps, false, null, cancellationToken);

    /// <summary>
    /// Loads command-publishing Apps from the solution document.
    /// </summary>
    public Task<OpcenterCatalog> DiscoverAllAsync(CancellationToken cancellationToken = default)
        => SolutionAsync(false, cancellationToken);

    /// <summary>
    /// Gets the solution document when app is null, otherwise the App OpenAPI document.
    /// </summary>
    public async Task<OpcenterOpenApi> GetOpenApiAsync(string? app = null, CancellationToken cancellationToken = default)
    {
        if (app != null) ODataRoute.ValidateSegment(app, nameof(app));
        var address = app == null ? new Uri(ApplicationRoot, "$openapi") : BuildReadAddress(app, "$openapi", null);
        using var response = await GetAsync(address, cancellationToken).ConfigureAwait(false);
        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return OpcenterOpenApi.Parse(stream, app);
    }

    private static bool SourceFailure(Exception e, CancellationToken token) =>
        !token.IsCancellationRequested && e is HttpRequestException or IOException or InvalidDataException
            or JsonException or OperationCanceledException or TimeoutException or InvalidOperationException or ArgumentException;

    private async Task<OpcenterCatalog> SolutionAsync(bool force, CancellationToken token)
    {
        await _solutionGate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (!force && DateTimeOffset.UtcNow - _solutionLoadedAt < _lifetime &&
                _solutionApps.Length > 0 && _solutionApps.All(a => _slots.ContainsKey(a)))
                return await LoadManyAsync(_solutionApps, false, null, token).ConfigureAwait(false);

            OpcenterOpenApi api;
            try { api = await GetOpenApiAsync(null, token).ConfigureAwait(false); }
            catch (Exception e) when (SourceFailure(e, token))
            {
                _solutionLoadedAt = default;
                return new(Array.Empty<OpcenterAppCatalog>(), new DiscoveryIssue(null, "$openapi",
                    OpcenterFailure.FromException(e, readOnly: true)));
            }
            var names = api.Apps.ToArray();
            var snapshot = await LoadManyAsync(names, true, api, token).ConfigureAwait(false);
            // Preserve manually added query-only Apps outside the solution's command inventory.
            foreach (var old in _solutionApps.Except(names, StringComparer.Ordinal))
                _slots.TryRemove(old, out _);
            _solutionApps = names;
            _solutionLoadedAt = DateTimeOffset.UtcNow;
            return snapshot;
        }
        finally { _solutionGate.Release(); }
    }

    private async Task<OpcenterCatalog> LoadManyAsync(IEnumerable<string> apps, bool force, OpcenterOpenApi? solution,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var tasks = ValidateApps(apps).Select(app => LoadAsync(app, force, solution, token));
        return new(await Task.WhenAll(tasks).ConfigureAwait(false));
    }

    private async Task<OpcenterAppCatalog> LoadAsync(string app, bool force, OpcenterOpenApi? solution, CancellationToken token)
    {
        var slot = _slots.GetOrAdd(app, _ => new Slot());
        await slot.Gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (!force && !slot.RefreshFailed && slot.Current is { } current && current.Issues.Count == 0 &&
                DateTimeOffset.UtcNow - current.LoadedAt < _lifetime) return current;

            await _parallel.WaitAsync(token).ConfigureAwait(false);
            try
            {
                OpcenterMetadata? model = null;
                var issues = new List<DiscoveryIssue>();
                try { model = await GetMetadataAsync(app, token).ConfigureAwait(false); }
                catch (Exception e) when (SourceFailure(e, token))
                {
                    issues.Add(new(app, "$metadata", OpcenterFailure.FromException(e, readOnly: true)));
                }
                if (solution == null)
                {
                    try { solution = await GetOpenApiAsync(app, token).ConfigureAwait(false); }
                    catch (Exception e) when (SourceFailure(e, token))
                    {
                        issues.Add(new(app, "$openapi", OpcenterFailure.FromException(e, readOnly: true)));
                    }
                }
                token.ThrowIfCancellationRequested();
                var fresh = new OpcenterAppCatalog(app, model, solution, issues.ToArray());
                slot.RefreshFailed = issues.Count != 0;
                if (issues.Count == 0 || slot.Current == null && (model != null || solution != null))
                    slot.Current = fresh;
                return fresh;
            }
            finally { _parallel.Release(); }
        }
        finally { slot.Gate.Release(); }
    }

    internal async Task<OpcenterContract> ResolveAsync(string app, string name, ContractKind kind, CancellationToken token)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        ODataRoute.ValidateSegment(name, nameof(name));
        var entry = await LoadAsync(app, false, null, token).ConfigureAwait(false);
        if (entry.Metadata == null || kind == ContractKind.Command && entry.Issues.Count != 0)
            throw new InvalidDataException($"Cannot verify {app}/{name}: {entry.Issues.FirstOrDefault()?.Failure.Category}.");
        var contract = entry.Contracts.FirstOrDefault(x => x.Kind == kind && x.Name == name)
            ?? throw new KeyNotFoundException($"Unknown {kind} '{app}/{name}'.");
        contract.EnsureUsable();
        return contract;
    }

    /// <summary>
    /// Forces an App read. A failed read cannot validate an older version.
    /// </summary>
    public async Task<ContractCheck> CheckContractAsync(string app, string name, string expectedVersion,
        ContractKind kind = ContractKind.Command, CancellationToken cancellationToken = default)
    {
        ODataRoute.ValidateSegment(name, nameof(name));
        var report = await RefreshAsync(app, cancellationToken).ConfigureAwait(false);
        if (report.Issues.Count != 0)
            return new(ContractStatus.Unverifiable, null, report.Issues[0].Failure.Message);
        var item = report.All.SingleOrDefault(c => c.Kind == kind && c.Name == name);
        if (item == null)
        {
            var model = report.Apps[app].Metadata!;
            var declarations = kind == ContractKind.Command ? model.Actions : model.Functions;
            if (kind != ContractKind.Entity && declarations.Any(op => op.Name.Split('.').Last() == name && op.Imports.Count == 0))
                return new(ContractStatus.Unverifiable, null, "Declaration without operation import.");
            return new(ContractStatus.Missing, null, "Endpoint not published.");
        }
        if (item.Issue != null) return new(ContractStatus.Unverifiable, null, item.Issue);
        return new(item.ContractVersion == expectedVersion ? ContractStatus.Unchanged : ContractStatus.Changed,
            item.ContractVersion, null);
    }
}
