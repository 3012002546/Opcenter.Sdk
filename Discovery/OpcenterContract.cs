using System.Text.Json;

namespace Opcenter.Sdk;

internal sealed class ContractTypes
{
    internal readonly Dictionary<string, EntityMetadata> Structured;
    internal readonly Dictionary<string, EnumMetadata> Enums;

    internal ContractTypes(OpcenterMetadata? model)
    {
        Structured = model == null ? new() : model.EntityTypes.Concat(model.ComplexTypes).ToDictionary(t => t.Name);
        Enums = model == null ? new() : model.EnumTypes.ToDictionary(t => t.Name);
    }

    internal static string Element(string type) => type.StartsWith("Collection(", StringComparison.Ordinal)
        ? type.Substring(11, type.Length - 12) : type;

    internal void Describe(Dictionary<string, string> fields, IEnumerable<string> types)
    {
        var queue = new Queue<string>(types);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        while (queue.Count != 0)
        {
            string name = Element(queue.Dequeue());
            if (!seen.Add(name) || name.StartsWith("Edm.", StringComparison.Ordinal)) continue;
            if (Enums.TryGetValue(name, out var values))
            {
                foreach (var member in values.Members)
                    fields[name + "." + member.Key] = member.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            else if (Structured.TryGetValue(name, out var type))
            {
                fields[name + ".$base"] = type.BaseType ?? "";
                fields[name + ".$keys"] = JsonSerializer.Serialize(type.Keys);
                foreach (var p in type.Properties)
                {
                    fields[name + "." + p.Name] = JsonSerializer.Serialize(p);
                    queue.Enqueue(p.Type);
                }
                foreach (var p in type.NavigationProperties)
                    fields[name + ".$navigation." + p.Name] = p.Type;
            }
            else throw new InvalidDataException($"Unknown EDM type '{name}'.");
        }
    }
}

/// <summary>
/// A published endpoint. Inspect Issue before invoking a dynamic operation.
/// </summary>
public sealed class OpcenterContract
{
    /// <summary>
    /// The App that publishes this endpoint.
    /// </summary>
    public string App { get; }

    /// <summary>
    /// Published route segment, which may differ from the internal declaration.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Endpoint category.
    /// </summary>
    public ContractKind Kind { get; }

    /// <summary>
    /// Entity type or the unwrapped operation input type.
    /// </summary>
    public EntityMetadata? Model { get; }

    /// <summary>
    /// All matching EDM declarations, including overloads.
    /// </summary>
    public IReadOnlyList<OperationMetadata> Operations { get; }

    /// <summary>
    /// Required wire names. Nullability is a separate constraint.
    /// </summary>
    public IReadOnlyList<string> Required { get; } = Array.Empty<string>();

    /// <summary>
    /// Source documents that contributed to this entry.
    /// </summary>
    public string Source { get; }

    /// <summary>
    /// Optional documentation supplied by the deployment.
    /// </summary>
    public string? Summary { get; }

    /// <summary>
    /// Optional OpenAPI documentation, for display only.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Diagnostic for incomplete or ambiguous contracts. Such entries cannot be invoked dynamically.
    /// </summary>
    public string? Issue { get; }

    /// <summary>
    /// Signature of the endpoint and the types it references.
    /// </summary>
    public string ContractVersion { get; }

    internal readonly Dictionary<string, string> SignatureFields = new(StringComparer.Ordinal);
    internal readonly ContractTypes Types;
    internal readonly ApiCommand? Api;
    internal readonly JsonElement Schema;

    internal OpcenterContract(string app, ContractKind kind, string name, ContractTypes types,
        EntityMetadata? entity = null, OperationMetadata[]? operations = null, ApiCommand? api = null)
    {
        App = app;
        Name = name;
        Kind = kind;
        Types = types;
        Api = api;
        Operations = Array.AsReadOnly(operations ?? Array.Empty<OperationMetadata>());
        Model = entity;
        Summary = api?.Operation.Text("summary");
        Description = api?.Operation.Text("description");
        Source = api == null ? "metadata" : Operations.Count == 0 ? "openapi" : "metadata+openapi";
        SignatureFields["route"] = $"{kind}/{app}/{name}";
        try
        {
            ODataRoute.ValidateSegment(name, nameof(name));
            if (entity != null) types.Describe(SignatureFields, new[] { entity.Name });
            else
            {
                if (api?.Conflict == true || Operations.Count != 1 || Operations[0].IsBound)
                    throw new InvalidDataException("Missing, bound or ambiguous operation import.");
                var op = Operations[0];
                var args = op.Parameters;
                string wrapper = kind == ContractKind.Command ? "command" : "function";
                if (args.Count == 0 || args[0].Name != wrapper || ContractTypes.Element(args[0].Type) != args[0].Type ||
                    args.Count > 1 && (kind != ContractKind.Command || args.Count != 2 || args[1].Name != "additional") ||
                    !types.Structured.TryGetValue(args[0].Type, out var input))
                    throw new InvalidDataException($"Unsupported {wrapper} wrapper.");
                Model = input;
                SignatureFields["operation"] = JsonSerializer.Serialize(new { op.Name, op.ReturnType, args });
                types.Describe(SignatureFields, args.Select(p => p.Type).Concat(
                    op.ReturnType == null ? Array.Empty<string>() : new[] { op.ReturnType }));
                if (kind == ContractKind.ReadingFunction)
                {
                    if (op.ReturnType == null || !op.ReturnType.StartsWith("Collection(", StringComparison.Ordinal))
                        throw new InvalidDataException("Expected a collection result.");
                    Required = Array.AsReadOnly(input.Properties.Where(p => !p.Nullable).Select(p => p.Name).ToArray());
                }
                else
                {
                    if (api == null) throw new InvalidDataException("Missing OpenAPI POST definition.");
                    api.Describe(SignatureFields);
                    var body = api.Schema(api.Operation.Field("requestBody"));
                    Schema = api.Resolve(body.Field("properties").Field("command"));
                    if (Schema.Field("properties").ValueKind != JsonValueKind.Object)
                        throw new InvalidDataException("Missing command.properties.");
                    var response = api.Schema(api.Operation.Field("responses").Field("200"));
                    if (api.Resolve(response.Field("properties").Field("Succeeded")).Text("type") != "boolean")
                        throw new InvalidDataException("Missing Succeeded response.");
                    var required = new HashSet<string>(Schema.Required(), StringComparer.Ordinal);
                    foreach (var field in body.Required())
                    {
                        if (field == "command") continue;
                        if (field == "additional") throw new InvalidDataException("Required additional arguments.");
                        required.Add(field);
                    }
                    Required = Array.AsReadOnly(required.OrderBy(x => x, StringComparer.Ordinal).ToArray());
                    ContractInput.CheckSchema(this);
                }
            }
        }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or ArgumentException or JsonException)
        {
            Issue = ex is InvalidDataException ? ex.Message : "Invalid or conflicting schema.";
            SignatureFields["issue"] = Issue;
        }
        ContractVersion = Signature.Compute(SignatureFields.Select(p => JsonSerializer.Serialize(new[] { p.Key, p.Value })));
    }

    internal void EnsureUsable()
    {
        if (Issue != null) throw new InvalidDataException($"{App}/{Name}: {Issue}");
    }

    /// <summary>
    /// Checks the input locally. Throws an argument exception with the failing wire path on invalid input.
    /// </summary>
    public JsonElement Validate(object arguments)
    {
        EnsureUsable();
        if (Kind == ContractKind.Entity) throw new InvalidOperationException("Select an operation.");
        return ContractInput.Bind(this, arguments);
    }
}
