using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

internal static class RequestParameterBinder<TRequest> where TRequest : class
{
    private static readonly JsonSerializerOptions ParameterJson = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly Dictionary<string, PropertyInfo> RequestProperties = typeof(TRequest)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .ToDictionary(GetWireName, StringComparer.OrdinalIgnoreCase);

    private static readonly HashSet<string> RequiredParameters = GetRequiredParameters();

    internal static void ValidateCommand(TRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        foreach (var name in RequiredParameters)
        {
            var property = RequestProperties[name];
            if (!property.PropertyType.IsValueType || Nullable.GetUnderlyingType(property.PropertyType) is not null)
            {
                RequireValue(property.GetValue(request), "command", name, nameof(request));
            }
        }
    }

    internal static TRequest BindCommand(object parameters)
    {
        if (parameters is TRequest request)
        {
            return request;
        }

        var values = ReadParameters(parameters, "command", fromEntity: parameters is EntityBase);
        try
        {
            return JsonSerializer.SerializeToElement(values, ParameterJson).Deserialize<TRequest>(ParameterJson)
                ?? throw new ArgumentException($"Specify parameters for {typeof(TRequest).Name}.", nameof(parameters));
        }
        catch (JsonException error) when (parameters is EntityBase)
        {
            throw new ArgumentException(
                $"Cannot bind {parameters.GetType().Name} to {typeof(TRequest).FullName} at {error.Path}. "
                + "Supply the command fields explicitly with an anonymous object or a typed request.",
                nameof(parameters), error);
        }
    }

    internal static Dictionary<string, object?> BindReadingFunction(object parameters)
    {
        return ReadParameters(parameters, "Reading Function")
            .Where(parameter => parameter.Value is not null)
            .ToDictionary(parameter => parameter.Key, parameter =>
                JsonSerializer.SerializeToElement(parameter.Value, ParameterJson)
                    .Deserialize(RequestProperties[parameter.Key].PropertyType, ParameterJson));
    }

    private static Dictionary<string, object?> ReadParameters(
        object parameters,
        string kind,
        bool fromEntity = false)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        var remaining = new HashSet<string>(RequestProperties.Keys, StringComparer.OrdinalIgnoreCase);
        var values = new Dictionary<string, object?>();
        var supplied = parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.GetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0);
        foreach (var property in supplied)
        {
            var name = GetWireName(property);
            if (fromEntity && !RequestProperties.ContainsKey(name))
            {
                continue;
            }

            if (!remaining.Remove(name))
            {
                throw new ArgumentException($"Unknown or repeated {kind} parameter '{name}'.", nameof(parameters));
            }

            var value = property.GetValue(parameters);
            var target = RequestProperties[name];
            var wireName = GetWireName(target);
            if (RequiredParameters.Contains(wireName))
            {
                RequireValue(value, kind, wireName, nameof(parameters));
            }
            else if (fromEntity && Nullable.GetUnderlyingType(target.PropertyType) is not null
                && property.PropertyType.IsValueType && Nullable.GetUnderlyingType(property.PropertyType) is null
                && Equals(value, Activator.CreateInstance(property.PropertyType)))
            {
                // A non-nullable entity cannot distinguish an omitted value from an intentional zero.
                throw new ArgumentException(
                    $"The optional command field '{wireName}' has an ambiguous default on {parameters.GetType().Name}. "
                    + "Use an anonymous object or a typed request to explicitly include or omit it.", nameof(parameters));
            }

            values.Add(wireName, value);
        }

        var missing = RequiredParameters.FirstOrDefault(remaining.Contains);
        if (missing is not null)
        {
            throw new ArgumentException($"Missing required {kind} parameter '{missing}'.", nameof(parameters));
        }

        return values;
    }

    private static void RequireValue(object? value, string kind, string name, string parameterName)
    {
        if (value is null)
        {
            throw new ArgumentException($"The {kind} parameter '{name}' requires a value.", parameterName);
        }
    }

    private static HashSet<string> GetRequiredParameters()
    {
        var constructors = typeof(TRequest).GetConstructors();
        var jsonConstructor = constructors.FirstOrDefault(constructor => constructor.IsDefined(typeof(JsonConstructorAttribute)));
        var constructor = jsonConstructor ?? (constructors.Length == 1 ? constructors[0] : null);
        var required = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var parameter in constructor?.GetParameters() ?? Array.Empty<ParameterInfo>())
        {
            if (parameter.IsOptional || parameter.Name is null)
            {
                continue;
            }

            var property = RequestProperties.Values.FirstOrDefault(property =>
                property.Name.Equals(parameter.Name, StringComparison.OrdinalIgnoreCase));
            // A CLR constructor parameter can omit underscores that are part of the OP field name.
            property ??= RequestProperties.Values.FirstOrDefault(property =>
                property.Name.Replace("_", string.Empty, StringComparison.Ordinal)
                    .Equals(parameter.Name, StringComparison.OrdinalIgnoreCase));
            if (property is not null)
            {
                required.Add(GetWireName(property));
            }
        }

        return required;
    }

    private static string GetWireName(PropertyInfo property)
    {
        return property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? property.Name;
    }
}
