using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;

namespace Opcenter.Sdk;

/// <summary>
/// The three independently addressable kinds of published endpoints.
/// </summary>
public enum ContractKind
{
    /// <summary>
    /// Entity set.
    /// </summary>
    Entity,
    /// <summary>
    /// Reading function.
    /// </summary>
    ReadingFunction,
    /// <summary>
    /// Public command.
    /// </summary>
    Command
}

/// <summary>
/// Outcome of a live version check.
/// </summary>
public enum ContractStatus
{
    /// <summary>
    /// Matches the expected signature.
    /// </summary>
    Unchanged,
    /// <summary>
    /// A different valid signature was published.
    /// </summary>
    Changed,
    /// <summary>
    /// Successfully loaded documents contain no such endpoint.
    /// </summary>
    Missing,
    /// <summary>
    /// Incomplete, ambiguous or unavailable contract.
    /// </summary>
    Unverifiable
}

/// <summary>
/// Result of checking one endpoint, without invoking it.
/// </summary>
public sealed record ContractCheck(ContractStatus Status, string? Version, string? Reason);

/// <summary>
/// One difference between published contracts. Path identifies a field or signature component.
/// </summary>
public sealed record ContractDifference(string App, ContractKind Kind, string Name, string Path,
    string? Before, string? After);

/// <summary>
/// One failed source. App is null for the solution document.
/// </summary>
public sealed record DiscoveryIssue(string? App, string Source, OpcenterFailure Failure);

/// <summary>
/// One App snapshot including any diagnostics for missing sources.
/// </summary>
public sealed class OpcenterAppCatalog
{
    /// <summary>
    /// Published App route segment.
    /// </summary>
    public string App { get; }

    /// <summary>
    /// Time at which the documents were loaded.
    /// </summary>
    public DateTimeOffset LoadedAt { get; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Available OData declarations including non-imported operations.
    /// </summary>
    public OpcenterMetadata? Metadata { get; }

    /// <summary>
    /// Failed sources. Partial data remains available for inspection.
    /// </summary>
    public IReadOnlyList<DiscoveryIssue> Issues { get; }

    /// <summary>
    /// Endpoints from this App.
    /// </summary>
    public IReadOnlyList<OpcenterContract> Contracts { get; }

    /// <summary>
    /// Structural version of this App.
    /// </summary>
    public string AppVersion { get; }

    internal OpcenterAppCatalog(string app, OpcenterMetadata? metadata, OpcenterOpenApi? api,
        params DiscoveryIssue[] issues)
    {
        App = app;
        Metadata = metadata;
        Issues = Array.AsReadOnly(issues);
        var types = new ContractTypes(metadata);
        var entries = new List<OpcenterContract>();
        var paths = api?.For(app);
        if (metadata != null)
        {
            foreach (var set in metadata.EntitySets)
                entries.Add(new(app, ContractKind.Entity, set.Name, types, set.EntityType));
            AddOperations(metadata.Functions, ContractKind.ReadingFunction);
            AddOperations(metadata.Actions, ContractKind.Command);
        }
        if (paths != null)
            foreach (var path in paths)
                if (!entries.Any(e => e.Kind == ContractKind.Command && e.Name == path.Key))
                    entries.Add(new(app, ContractKind.Command, path.Key, types, api: path.Value));

        void AddOperations(IEnumerable<OperationMetadata> operations, ContractKind kind)
        {
            var groups = operations.SelectMany(op => op.Imports.Select(name => (name, op)))
                .GroupBy(pair => pair.name, StringComparer.Ordinal);
            foreach (var group in groups)
            {
                ApiCommand? command = null;
                if (kind == ContractKind.Command) paths?.TryGetValue(group.Key, out command);
                entries.Add(new(app, kind, group.Key, types, operations: group.Select(p => p.op).ToArray(), api: command));
            }
        }
        Contracts = entries.AsReadOnly();
        AppVersion = Signature.Compute(entries.Select(c => c.ContractVersion));
    }
}

/// <summary>
/// A point-in-time view. Compare snapshots without contacting the server.
/// </summary>
public sealed class OpcenterCatalog
{
    /// <summary>
    /// Loaded Apps, keyed by their exact route names.
    /// </summary>
    public IReadOnlyDictionary<string, OpcenterAppCatalog> Apps { get; }

    /// <summary>
    /// Issues grouped by source, including solution-level failures.
    /// </summary>
    public IReadOnlyList<DiscoveryIssue> Issues { get; }

    /// <summary>
    /// Structural version over the loaded Apps.
    /// </summary>
    public string CatalogVersion { get; }

    /// <summary>
    /// All published entity sets.
    /// </summary>
    public IEnumerable<OpcenterContract> Entities => All.Where(c => c.Kind == ContractKind.Entity);

    /// <summary>
    /// All commands, including entries which can only be inspected.
    /// </summary>
    public IEnumerable<OpcenterContract> Commands => All.Where(c => c.Kind == ContractKind.Command);

    /// <summary>
    /// All published function imports.
    /// </summary>
    public IEnumerable<OpcenterContract> ReadingFunctions => All.Where(c => c.Kind == ContractKind.ReadingFunction);

    internal IEnumerable<OpcenterContract> All => Apps.Values.SelectMany(a => a.Contracts);

    internal OpcenterCatalog(IEnumerable<OpcenterAppCatalog> apps, params DiscoveryIssue[] issues)
    {
        Apps = new ReadOnlyDictionary<string, OpcenterAppCatalog>(apps.ToDictionary(a => a.App, StringComparer.Ordinal));
        Issues = Array.AsReadOnly(issues.Concat(Apps.Values.SelectMany(a => a.Issues)).ToArray());
        CatalogVersion = Signature.Compute(Apps.Values.Select(a => a.App + ":" + a.AppVersion));
    }

    /// <summary>
    /// Combines locally parsed App metadata and an App or solution OpenAPI document.
    /// </summary>
    public static OpcenterCatalog Create(OpcenterMetadata metadata, OpcenterOpenApi api) =>
        new(new[] { new OpcenterAppCatalog(metadata.App, metadata, api) });

    /// <summary>
    /// Finds an entity by published set name.
    /// </summary>
    public OpcenterContract GetEntity(string app, string name) => Get(app, ContractKind.Entity, name);

    /// <summary>
    /// Finds a command by published import name.
    /// </summary>
    public OpcenterContract GetCommand(string app, string name) => Get(app, ContractKind.Command, name);

    /// <summary>
    /// Finds a reading function by published import name.
    /// </summary>
    public OpcenterContract GetReadingFunction(string app, string name) => Get(app, ContractKind.ReadingFunction, name);

    internal OpcenterContract Get(string app, ContractKind kind, string name) =>
        Apps.TryGetValue(app, out var entry) &&
        entry.Contracts.FirstOrDefault(c => c.Name == name && c.Kind == kind) is { } contract
            ? contract : throw new KeyNotFoundException($"No published {kind} '{app}/{name}' in this snapshot.");

    /// <summary>
    /// Compares overlapping App scopes. Missing sources are reported as unknown rather than deletions.
    /// </summary>
    public IEnumerable<ContractDifference> Compare(OpcenterCatalog newer)
    {
        foreach (var app in Apps.Keys.Union(newer.Apps.Keys, StringComparer.Ordinal))
        {
            Apps.TryGetValue(app, out var left);
            newer.Apps.TryGetValue(app, out var right);
            var before = left?.Contracts.ToDictionary(c => (c.Kind, c.Name)) ?? new();
            var after = right?.Contracts.ToDictionary(c => (c.Kind, c.Name)) ?? new();
            foreach (var key in before.Keys.Union(after.Keys))
            {
                before.TryGetValue(key, out var a);
                after.TryGetValue(key, out var b);
                if (a?.ContractVersion == b?.ContractVersion) continue;
                if (left?.Issues.Count != 0 || right?.Issues.Count != 0)
                    yield return new(app, key.Kind, key.Name, "$unknown", a?.ContractVersion, b?.ContractVersion);
                else if (a == null || b == null)
                    yield return new(app, key.Kind, key.Name, "$endpoint", a?.ContractVersion, b?.ContractVersion);
                else
                    foreach (var path in a.SignatureFields.Keys.Union(b.SignatureFields.Keys))
                    {
                        a.SignatureFields.TryGetValue(path, out var x);
                        b.SignatureFields.TryGetValue(path, out var y);
                        if (x != y) yield return new(app, key.Kind, key.Name, path, x, y);
                    }
            }
        }
    }

    /// <summary>
    /// Compares available Apps with the SDK's built-in endpoints and CLR fields.
    /// </summary>
    public IEnumerable<ContractDifference> CompareWithBuiltIn() => BuiltInContracts.Compare(this);
}

internal static class Signature
{
    internal static string Compute(IEnumerable<string> parts)
    {
        using var sha = SHA256.Create();
        var text = string.Concat(parts.OrderBy(s => s, StringComparer.Ordinal).Select(s =>
            s.Length.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + s));
        return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(text)));
    }
}
