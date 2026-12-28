using System.Text.Json;

namespace Opcenter.Sdk;

/// <summary>
/// A single JSON object. Missing properties never silently become default value types.
/// </summary>
public class OpcenterRecord
{
    private readonly JsonElement _row;

    internal OpcenterRecord(JsonElement row)
    {
        if (row.ValueKind != JsonValueKind.Object) throw new JsonException("Expected an Opcenter object.");
        _row = row;
    }

    /// <summary>
    /// Gets a raw wire value, including explicit null.
    /// </summary>
    public JsonElement this[string name] => _row.GetProperty(name);

    /// <summary>
    /// True even for a field whose value is null.
    /// </summary>
    public bool Contains(string name) => _row.TryGetProperty(name, out _);

    /// <summary>
    /// Reads a value by exact wire name. Missing keys and invalid conversions throw separately.
    /// </summary>
    public T Get<T>(string name) => this[name].Deserialize<T>(ContractInput.Json)!;

    /// <summary>
    /// Attempts to read a present, convertible field.
    /// </summary>
    public bool TryGet<T>(string name, out T? value)
    {
        value = default;
        if (!Contains(name)) return false;
        try { value = Get<T>(name); return true; }
        catch (JsonException) { return false; }
    }

    /// <summary>
    /// Reads a complex object, preserving a JSON null.
    /// </summary>
    public OpcenterRecord? GetObject(string name) => this[name].ValueKind == JsonValueKind.Null ? null : new(this[name]);

    /// <summary>
    /// Reads an expanded collection, preserving null and empty arrays separately.
    /// </summary>
    public IReadOnlyList<OpcenterRecord>? GetList(string name) => this[name].ValueKind == JsonValueKind.Null
        ? null : this[name].EnumerateArray().Select(e => new OpcenterRecord(e)).ToArray();

    /// <summary>
    /// Converts to an application-supplied DTO.
    /// </summary>
    public T ToObject<T>() => _row.Deserialize<T>(ContractInput.Json)!;

    /// <summary>
    /// Returns the original unredacted JSON. Do not log credentials or sensitive business fields.
    /// </summary>
    public string ToJson() => _row.GetRawText();
}

/// <summary>
/// Command result with typed status and direct access to deployment-specific output fields.
/// </summary>
public sealed class DynamicCommandResult : OpcenterRecord
{
    internal DynamicCommandResult(JsonElement payload) : base(payload) { }

    /// <summary>
    /// Business outcome from OP, independently of HTTP success.
    /// </summary>
    public bool Succeeded => Get<bool>("Succeeded");

    /// <summary>
    /// Business error details, when supplied.
    /// </summary>
    public ExecutionError? Error => Contains("Error") ? Get<ExecutionError?>("Error") : null;

    /// <summary>
    /// Optional execution diagnostics.
    /// </summary>
    public JsonElement? SitUafExecutionDetail => Contains("SitUafExecutionDetail") ? this["SitUafExecutionDetail"] : null;
}
