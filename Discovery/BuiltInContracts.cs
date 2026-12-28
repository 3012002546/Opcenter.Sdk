using System.Reflection;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

// Only inspect this SDK's published App sets and operation classes. Never load project DLLs.
internal static class BuiltInContracts
{
    private static readonly Lazy<Dictionary<(string App, ContractKind Kind, string Name), Type>> Index = new(Collect);

    private static Dictionary<(string, ContractKind, string), Type> Collect()
    {
        var result = new Dictionary<(string, ContractKind, string), Type>();
        foreach (var t in typeof(OpcenterSdk).Assembly.GetExportedTypes())
        {
            if (t.IsAbstract && t.IsSealed)
            {
                foreach (var p in t.GetProperties(BindingFlags.Static | BindingFlags.Public))
                {
                    var set = p.PropertyType;
                    if (!set.IsGenericType || set.GetGenericTypeDefinition() != typeof(ODataEntitySet<>)) continue;
                    var obj = p.GetValue(null);
                    var app = (string)set.GetProperty("App")!.GetValue(obj)!;
                    var name = (string)set.GetProperty("Name")!.GetValue(obj)!;
                    result.Add((app, ContractKind.Entity, name), set.GetGenericArguments()[0]);
                }
            }
            else if (!t.IsAbstract && t.GetCustomAttribute<OpcenterAppAttribute>() is { } attr)
            {
                for (var parent = t.BaseType; parent != null; parent = parent.BaseType)
                {
                    if (!parent.IsGenericType) continue;
                    var def = parent.GetGenericTypeDefinition();
                    var command = def == typeof(AppCommandBase<,,>);
                    if (!command && def != typeof(ReadingFunctionBase<,,>)) continue;
                    var kind = command ? ContractKind.Command : ContractKind.ReadingFunction;
                    result.Add((attr.Name, kind, t.Name), parent.GetGenericArguments()[1]);
                    break;
                }
            }
        }
        return result;
    }

    internal static IEnumerable<ContractDifference> Compare(OpcenterCatalog catalog)
    {
        foreach (var app in catalog.Apps.Values)
        {
            var local = Index.Value.Where(x => x.Key.App == app.App)
                .ToDictionary(x => (x.Key.Kind, x.Key.Name), x => x.Value);
            foreach (var remote in app.Contracts)
            {
                ContractDifference Difference(string path, string? before, string? after)
                    => new(app.App, remote.Kind, remote.Name, path, before, after);

                var key = (remote.Kind, remote.Name);
                if (!local.TryGetValue(key, out var type))
                {
                    yield return Difference("$endpoint", null, remote.Name);
                    continue;
                }
                local.Remove(key);
                if (remote.Model == null || remote.Issue != null)
                {
                    yield return Difference("$unknown", type.Name, remote.Issue);
                    continue;
                }
                var fields = remote.Model.Properties.Concat(remote.Model.NavigationProperties).ToDictionary(p => p.Name);
                foreach (var p in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
                {
                    if (p.GetCustomAttribute<PublishedInAttribute>()?.Supports(app.App) == false ||
                        p.GetCustomAttribute<JsonIgnoreAttribute>() != null && p.Name != "Facets") continue;
                    var name = p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? p.Name;
                    var clr = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                    if (!fields.TryGetValue(name, out var edm))
                        yield return Difference(name, clr.Name, null);
                    else if (edm.Type.StartsWith("Edm.", StringComparison.Ordinal) && !clr.IsEnum &&
                        edm.Type != (clr == typeof(byte[]) ? "Edm.Binary" : clr == typeof(TimeSpan) ? "Edm.Duration" : "Edm." + clr.Name))
                        yield return Difference(name, clr.Name, edm.Type);
                    fields.Remove(name);
                }
                foreach (var p in fields.Values) yield return Difference(p.Name, null, p.Type);
            }
            foreach (var pair in local)
                yield return new(app.App, pair.Key.Kind, pair.Key.Name,
                    app.Issues.Count == 0 ? "$endpoint" : "$unknown", pair.Value.Name, null);
        }
    }
}
