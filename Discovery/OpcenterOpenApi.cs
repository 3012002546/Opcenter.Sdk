using System.Text.Json;

namespace Opcenter.Sdk;

/// <summary>
/// OP's OpenAPI 3.0 JSON subset. Only local schema references and published command paths are used.
/// </summary>
public sealed class OpcenterOpenApi
{
    private readonly Dictionary<string, Dictionary<string, ApiCommand>> _apps = new(StringComparer.Ordinal);

    /// <summary>
    /// Apps exposing at least one command path.
    /// </summary>
    public IReadOnlyList<string> Apps => _apps.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray();

    internal IReadOnlyDictionary<string, ApiCommand> For(string app) =>
        _apps.TryGetValue(app, out var map) ? map : new Dictionary<string, ApiCommand>();

    /// <summary>
    /// Reads a solution or App document. The caller owns the stream. No referenced URL is fetched.
    /// </summary>
    public static OpcenterOpenApi Parse(Stream stream, string? app = null)
    {
        if (app != null) ODataRoute.ValidateSegment(app, nameof(app));
        using var buffer = new MemoryStream();
        var block = new byte[81920];
        int read;
        while ((read = stream.Read(block, 0, block.Length)) != 0)
        {
            if (buffer.Length + read > 32 * 1024 * 1024) throw new InvalidDataException("OpenAPI exceeds 32 MiB.");
            buffer.Write(block, 0, read);
        }
        buffer.Position = 0;
        using var doc = JsonDocument.Parse(buffer);
        var root = doc.RootElement.Clone();
        if (root.Text("openapi")?.StartsWith("3.0.", StringComparison.Ordinal) != true ||
            root.Field("paths").ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Expected OP OpenAPI 3.0 JSON with paths.");

        var result = new OpcenterOpenApi();
        foreach (var path in root.GetProperty("paths").EnumerateObject())
        {
            if (path.Value.Field("post").ValueKind == JsonValueKind.Undefined) continue;
            var parts = path.Name.Split('/');
            if (parts.Length != 4 || parts[0] != "" || parts[2] != "odata")
                throw new InvalidDataException("Unsupported OP command path.");
            string owner = parts[1], name = parts[3];
            ODataRoute.ValidateSegment(owner, "app");
            ODataRoute.ValidateSegment(name, "name");
            if (app != null && owner != app) throw new InvalidDataException("Unexpected OpenAPI App.");
            if (!result._apps.TryGetValue(owner, out var map))
                result._apps.Add(owner, map = new(StringComparer.Ordinal));
            var operation = path.Value.GetProperty("post");
            var tags = operation.Field("tags");
            var conflict = map.ContainsKey(name) || path.Value.EnumerateObject().Count(p => p.Name == "post") != 1
                || tags.ValueKind == JsonValueKind.Array && tags.GetArrayLength() > 0 &&
                    !tags.EnumerateArray().Any(t => t.ValueKind == JsonValueKind.String && t.GetString() == owner);
            map[name] = new ApiCommand(root, operation, path.Value.Field("parameters"), conflict);
        }
        return result;
    }
}

internal static class SchemaJson
{
    internal static JsonElement Field(this JsonElement value, string key) =>
        value.ValueKind == JsonValueKind.Object && value.TryGetProperty(key, out var field) ? field : default;

    internal static string? Text(this JsonElement value, string key) =>
        value.Field(key) is { ValueKind: JsonValueKind.String } text ? text.GetString() : null;

    internal static IEnumerable<JsonProperty> Members(this JsonElement value) =>
        value.ValueKind == JsonValueKind.Object ? value.EnumerateObject() : Enumerable.Empty<JsonProperty>();

    internal static string[] Required(this JsonElement value)
    {
        var required = value.Field("required");
        if (required.ValueKind == JsonValueKind.Undefined) return Array.Empty<string>();
        if (required.ValueKind != JsonValueKind.Array) throw new InvalidDataException("Invalid required list.");
        return required.EnumerateArray().Select(v => v.GetString() ?? throw new InvalidDataException()).ToArray();
    }
}

internal sealed record ApiCommand(JsonElement Root, JsonElement Operation, JsonElement PathParameters, bool Conflict)
{
    internal JsonElement Resolve(JsonElement node)
    {
        for (int depth = 0; node.Field("$ref").ValueKind != JsonValueKind.Undefined; depth++)
        {
            var pointer = node.Text("$ref");
            if (depth >= 32 || pointer == null || !pointer.StartsWith("#/components/", StringComparison.Ordinal))
                throw new InvalidDataException("Unsupported or circular OpenAPI reference.");
            node = Root;
            foreach (var part in pointer.Substring(2).Split('/'))
                node = node.Field(part.Replace("~1", "/").Replace("~0", "~"));
            if (node.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Missing OpenAPI reference.");
        }
        return node;
    }

    internal JsonElement Schema(JsonElement body) =>
        Resolve(Resolve(body).Field("content").Field("application/json").Field("schema"));

    // Compare structural leaves. Only follow definitions reachable from this operation.
    internal void Describe(IDictionary<string, string> fields)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        void Visit(string path, JsonElement node, int depth, bool names = false)
        {
            if (depth > 96 || fields.Count > 30000) throw new InvalidDataException("Schema too complex.");
            switch (node.ValueKind)
            {
                case JsonValueKind.Object:
                    if (!names && node.Text("$ref") is string reference)
                    {
                        fields.Add(path + ".$ref", reference);
                        if (seen.Add(reference)) Visit(reference, Resolve(node), depth + 1);
                        break;
                    }
                    foreach (var p in node.EnumerateObject())
                    {
                        if (!names && p.Name is "summary" or "description" or "example" or "examples" or "tags" or "title")
                            continue;
                        Visit(path + "." + p.Name, p.Value, depth + 1, !names && p.Name == "properties");
                    }
                    break;
                case JsonValueKind.Array:
                    var items = node.EnumerateArray().AsEnumerable();
                    if (path.EndsWith(".required", StringComparison.Ordinal) || path.EndsWith(".enum", StringComparison.Ordinal))
                        items = items.OrderBy(x => x.GetRawText(), StringComparer.Ordinal);
                    int i = 0;
                    foreach (var item in items) Visit(path + "[" + i++ + "]", item, depth + 1);
                    break;
                default:
                    fields.Add(path, node.GetRawText());
                    break;
            }
        }
        foreach (var list in new[] { PathParameters, Operation.Field("parameters") })
        {
            if (list.ValueKind == JsonValueKind.Undefined) continue;
            if (list.ValueKind != JsonValueKind.Array ||
                list.EnumerateArray().Any(p => Resolve(p).Field("required").ValueKind == JsonValueKind.True))
                throw new InvalidDataException("Unsupported required parameters outside the command body.");
        }
        if (PathParameters.ValueKind != JsonValueKind.Undefined) Visit("path.parameters", PathParameters, 0);
        Visit("POST", Operation, 0);
    }
}
