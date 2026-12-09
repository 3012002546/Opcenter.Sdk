namespace Opcenter.Sdk;

internal static class ODataQueryOptions
{
    internal static string Encode(IReadOnlyDictionary<string, string> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var pairs = new List<string>(options.Count);
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (name, value) in options)
        {
            var option = name.StartsWith('$') || name.StartsWith('@') ? name : $"${name}";
            if (option.Length == 1 || !option.Skip(1).All(character => char.IsLetterOrDigit(character) || character == '_')
                || !names.Add(option))
            {
                throw new ArgumentException($"Invalid or repeated OData option '{name}'.", nameof(options));
            }

            pairs.Add($"{option[0]}{Uri.EscapeDataString(option[1..])}={Uri.EscapeDataString(value)}");
        }

        return string.Join("&", pairs);
    }
}
