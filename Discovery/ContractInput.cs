using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

internal static class ContractInput
{
    // Explicit null must be preserved even though the generated request DTOs omit null properties.
    internal static readonly JsonSerializerOptions Json = new()
    {
        Converters = { new JsonStringEnumConverter() },
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        MaxDepth = 48
    };

    internal static void CheckSchema(OpcenterContract contract)
    {
        var seen = new HashSet<(string, JsonElement)>();
        var api = contract.Api!;
        void Check(EntityMetadata model, JsonElement schema, string path, int depth)
        {
            if (!seen.Add((model.Name, schema))) return;
            if (depth > 32) throw new InvalidDataException("Input schema exceeds maximum depth.");
            var properties = schema.Field("properties");
            if (properties.ValueKind != JsonValueKind.Object) throw new InvalidDataException($"Missing {path}.properties.");
            foreach (var field in model.Properties)
                if (!field.Name.EndsWith("Flag0", StringComparison.Ordinal) &&
                    properties.Field(field.Name).ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException($"No OpenAPI field for {path}.{field.Name}.");
            foreach (var required in depth == 0 ? contract.Required : schema.Required())
                if (properties.Field(required).ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException($"Unresolved required field {path}.{required}.");
            foreach (var prop in properties.Members())
            {
                var field = model.Properties.SingleOrDefault(p => p.Name == prop.Name);
                var key = path + "." + prop.Name;
                if (field == null) throw new InvalidDataException($"No EDM field for {key}.");
                var type = ContractTypes.Element(field.Type);
                var node = api.Resolve(prop.Value);
                if (type != field.Type)
                {
                    if (node.Text("type") != "array") throw new InvalidDataException($"Expected array at {key}.");
                    node = api.Resolve(node.Field("items"));
                }
                if (contract.Types.Structured.TryGetValue(type, out var child))
                    Check(child, node, key, depth + 1);
                else
                {
                    var expected = type switch
                    {
                        "Edm.Boolean" => "boolean",
                        "Edm.Decimal" or "Edm.Single" or "Edm.Double" => "number",
                        "Edm.Byte" or "Edm.SByte" or "Edm.Int16" or "Edm.Int32" or "Edm.Int64" => "integer",
                        _ => "string"
                    };
                    if (node.Text("type") != expected)
                        throw new InvalidDataException($"Incompatible type for {key}.");
                }
            }
        }
        Check(contract.Model!, contract.Schema, "command", 0);
    }

    internal static JsonElement Bind(OpcenterContract contract, object arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        var input = JsonSerializer.SerializeToElement(arguments, arguments.GetType(), Json);
        var path = contract.Kind == ContractKind.Command ? "command" : "function";
        ValidateObject(contract, contract.Model!, contract.Schema, input, path, contract.Required);
        return input;
    }

    private static void ValidateObject(OpcenterContract contract, EntityMetadata type, JsonElement schema,
        JsonElement value, string path, IReadOnlyList<string>? required = null)
    {
        if (value.ValueKind != JsonValueKind.Object) throw new ArgumentException($"Expected object at {path}.");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var api = contract.Api;
        foreach (var member in value.EnumerateObject())
        {
            var key = path + "." + member.Name;
            var field = type.Properties.SingleOrDefault(f => f.Name == member.Name);
            var node = schema.Field("properties").Field(member.Name);
            if (field == null || !seen.Add(member.Name) ||
                api != null && node.ValueKind != JsonValueKind.Object ||
                member.Name.EndsWith("Flag0", StringComparison.Ordinal) && node.ValueKind == JsonValueKind.Undefined)
                throw new ArgumentException($"Unknown or repeated field {key}.");
            node = api?.Resolve(node) ?? node;
            bool mustSupply = required?.Contains(member.Name) ?? (api == null ? !field.Nullable : schema.Required().Contains(member.Name));
            if (member.Value.ValueKind == JsonValueKind.Null)
            {
                if (!field.Nullable || node.Field("nullable").ValueKind == JsonValueKind.False ||
                    mustSupply && node.Field("nullable").ValueKind != JsonValueKind.True)
                    throw new ArgumentException($"Null is not allowed at {key}.");
                continue;
            }
            var scalar = ContractTypes.Element(field.Type);
            if (scalar != field.Type)
            {
                if (member.Value.ValueKind != JsonValueKind.Array) throw new ArgumentException($"Expected array at {key}.");
                int i = 0;
                var itemSchema = api?.Resolve(node.Field("items")) ?? default;
                foreach (var item in member.Value.EnumerateArray())
                    ValidateValue(contract, field, scalar, itemSchema, item, key + "[" + i++ + "]");
            }
            else ValidateValue(contract, field, scalar, node, member.Value, key);
        }
        required ??= api == null ? type.Properties.Where(p => !p.Nullable).Select(p => p.Name).ToArray() : schema.Required();
        foreach (var key in required)
            if (!seen.Contains(key)) throw new ArgumentException($"Missing required field {path}.{key}.");
    }

    private static void ValidateValue(OpcenterContract contract, PropertyMetadata field, string type,
        JsonElement schema, JsonElement value, string path)
    {
        if (contract.Types.Structured.TryGetValue(type, out var model))
        {
            ValidateObject(contract, model, schema, value, path);
            return;
        }
        bool number = value.ValueKind == JsonValueKind.Number;
        var text = value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        bool valid = type switch
        {
            "Edm.String" => text != null && !(text.Length > field.MaxLength) &&
                !(schema.Field("maxLength") is { ValueKind: JsonValueKind.Number } size && text.Length > size.GetInt32()),
            "Edm.Guid" => text != null && Guid.TryParse(text, out _),
            "Edm.Boolean" => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
            "Edm.Binary" => text != null && value.TryGetBytesFromBase64(out var data) && !(data.Length > field.MaxLength),
            "Edm.DateTimeOffset" => text != null && value.TryGetDateTimeOffset(out _),
            "Edm.Date" => text != null && DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            "Edm.Duration" or "Edm.TimeOfDay" => text != null && TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out _),
            "Edm.Int16" => number && value.TryGetInt16(out _),
            "Edm.Int32" => number && value.TryGetInt32(out _),
            "Edm.Int64" => number && value.TryGetInt64(out _),
            "Edm.Byte" => number && value.TryGetByte(out _),
            "Edm.SByte" => number && value.TryGetSByte(out _),
            "Edm.Single" => number && value.TryGetSingle(out var f) && !float.IsInfinity(f),
            "Edm.Double" => number && value.TryGetDouble(out var d) && !double.IsInfinity(d),
            "Edm.Decimal" => number && value.TryGetDecimal(out var dec) && Fits(dec, field),
            _ => text != null && contract.Types.Enums.TryGetValue(type, out var e) && e.Members.ContainsKey(text)
        };
        var choices = schema.Field("enum");
        if (!valid || choices.ValueKind == JsonValueKind.Array && !choices.EnumerateArray().Any(x => x.ToString() == value.ToString()))
            throw new ArgumentException($"Invalid {type} at {path}.");
    }

    private static bool Fits(decimal value, PropertyMetadata field)
    {
        var parts = value.ToString(CultureInfo.InvariantCulture).TrimStart('-').Split('.');
        int scale = parts.Length == 1 ? 0 : parts[1].TrimEnd('0').Length;
        return !(scale > field.Scale || parts[0].TrimStart('0').Length + (field.Scale ?? scale) > field.Precision);
    }
}
