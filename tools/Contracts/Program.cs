using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

// Deliberately load one selected assembly per process, including for baseline comparisons.
var sdk = Assembly.LoadFrom(Path.GetFullPath(args[0]));
var types = sdk.GetExportedTypes().OrderBy(t => t.FullName, StringComparer.Ordinal).ToArray();
Type Sdk(string name) => sdk.GetType("Opcenter.Sdk." + name, true)!;
var entity = Sdk("EntityBase");
var nullability = new NullabilityInfoContext();
var models = new SortedDictionary<string, object?>(StringComparer.Ordinal);
var sets = new List<object>();
var actions = new List<object>();
var facets = new List<object>();
var requests = new HashSet<Type>();
var entries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var routes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var defaults = new HashSet<Type>();

static Type? FindBase(Type type, Type definition)
{
    for (var current = type.BaseType; current != null; current = current.BaseType)
        if (current.IsGenericType && current.GetGenericTypeDefinition() == definition)
            return current;
    return null;
}

static object Read(object instance, string key) => instance.GetType().GetProperty(key)!.GetValue(instance)!;
static string Id(Type type) => type.FullName!.Substring("Opcenter.Sdk.".Length);
static string Wire(PropertyInfo p) => p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? p.Name;
static Type Element(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)
    ? type.GetGenericArguments()[0] : type;
object App(Type type) => type.GetCustomAttribute(Sdk("OpcenterAppAttribute"), true)!;

void Register(string kind, string app, string route, string entry)
{
    if (!routes.Add($"{kind}/{app}/{route}") || !entries.Add($"{kind}/{app}/{entry}"))
        throw new InvalidDataException($"Duplicate {app}/{route} or {entry}");
}

foreach (var type in types.Where(t => !t.IsAbstract))
{
    var command = FindBase(type, Sdk("AppCommandBase`3"));
    var endpoint = command ?? FindBase(type, Sdk("ReadingFunctionBase`3"));
    if (endpoint == null) continue;
    var signature = endpoint.GetGenericArguments();
    var app = (string)Read(App(type), "Name");
    var kind = command != null ? "commands" : "functions";
    Register(kind, app, type.Name, type.Name);
    requests.Add(signature[1]);
    actions.Add(new { kind, app, name = type.Name, request = Id(signature[1]), response = Id(signature[2]) });
}

// Reuse the binder's exact constructor-to-wire rules, including underscore aliases.
HashSet<string> Required(Type type) => (HashSet<string>)Sdk("RequestParameterBinder`1").MakeGenericType(type)
    .GetField("RequiredParameters", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;

string Describe(Type type)
{
    type = Nullable.GetUnderlyingType(type) ?? type;
    if (type == typeof(byte[])) return "Base64";
    if (Element(type) != type) return Describe(Element(type)) + "[]";
    if (type.Assembly != sdk)
    {
        if (type.IsGenericType) throw new InvalidDataException(type.FullName);
        return type.Name;
    }

    var id = Id(type);
    if (!models.TryAdd(id, null)) return id;
    if (type.IsEnum)
    {
        models[id] = new { values = Enum.GetNames(type).ToDictionary(n => n, n => Convert.ToInt64(Enum.Parse(type, n))) };
        return id;
    }

    var required = requests.Contains(type) ? Required(type) : new HashSet<string>();
    var fields = new SortedDictionary<string, object>(StringComparer.Ordinal);
    var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var p in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
    {
        if (p.GetMethod?.IsPublic != true || (p.IsDefined(typeof(JsonIgnoreAttribute)) && p.Name != "Facets")) continue;
        var publish = p.CustomAttributes.SingleOrDefault(a => a.AttributeType == Sdk("PublishedInAttribute"));
        var apps = publish == null ? null :
            ((IEnumerable<CustomAttributeTypedArgument>)publish.ConstructorArguments[0].Value!)
                .Select(a => (string)a.Value!).OrderBy(a => a, StringComparer.Ordinal).ToArray();
        var wire = Wire(p);
        if (!names.Add(wire)) throw new InvalidDataException($"{id}.{wire}");
        fields.Add(wire, new
        {
            clr = p.Name, type = Describe(p.PropertyType),
            nullable = nullability.Create(p).ReadState == NullabilityState.Nullable,
            required = required.Contains(wire), nav = entity.IsAssignableFrom(Element(p.PropertyType)), apps
        });
    }

    if (!required.IsSubsetOf(fields.Keys)) throw new InvalidDataException(id);
    models[id] = new { fields, constructors = type.GetConstructors().Select(c => string.Join(",", c.GetParameters()
        .Select(p => $"{p.ParameterType}:{p.Name}:{p.IsOptional}"))).OrderBy(s => s, StringComparer.Ordinal) };
    return id;
}

foreach (var type in types)
{
    foreach (var p in type.GetProperties(BindingFlags.Static | BindingFlags.Public).OrderBy(p => p.Name, StringComparer.Ordinal))
    {
        if (!p.PropertyType.IsGenericType || p.PropertyType.GetGenericTypeDefinition() != Sdk("ODataEntitySet`1")) continue;
        var set = p.GetValue(null)!;
        var app = (string)Read(set, "App");
        var name = (string)Read(set, "Name");
        var row = p.PropertyType.GetGenericArguments()[0];
        var attr = App(row);
        var primary = attr != null && (string)Read(attr, "Name") == app && ((string?)Read(attr, "EntitySet") ?? row.Name) == name;
        Register("sets", app, name, p.Name);
        if (primary) defaults.Add(row);
        sets.Add(new { app, name, owner = Id(type), entry = p.Name, model = Describe(row), primary });
    }

    if (requests.Contains(type)) Describe(type);
    var action = FindBase(type, Sdk("AppCommandBase`3")) ?? FindBase(type, Sdk("ReadingFunctionBase`3"));
    if (!type.IsAbstract && action != null) Describe(action.GetGenericArguments()[2]);
}

var facetNames = (IReadOnlyDictionary<Type, string>)Sdk("StandardFacetTypes")
    .GetField("Names", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
foreach (var pair in facetNames.OrderBy(x => x.Value, StringComparer.Ordinal))
{
    var root = FindBase(pair.Key, Sdk("Facet`1"))!.GetGenericArguments()[0];
    facets.Add(new { root = Id(root), entityType = pair.Value, model = Describe(pair.Key) });
}

File.WriteAllText(args[1], JsonSerializer.Serialize(new { sets, actions, facets, models }));
Console.WriteLine($"{sets.Count} sets, {defaults.Count} defaults, {actions.Count} actions, {facets.Count} facets, {models.Count} models");
