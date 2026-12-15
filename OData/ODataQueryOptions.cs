namespace Opcenter.Sdk;

internal static class ODataQueryOptions
{
    internal static string Encode(IReadOnlyDictionary<string, string> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var pairs = new List<string>(options.Count);
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pair in options)
        {
            var name = pair.Key;
            var value = pair.Value;
            var option = name.Length > 0 && name[0] is '$' or '@' ? name : $"${name}";
            if (option.Length == 1 || !option.Skip(1).All(character => char.IsLetterOrDigit(character) || character == '_')
                || !names.Add(option))
            {
                throw new ArgumentException($"Invalid or repeated OData option '{name}'.", nameof(options));
            }

            pairs.Add($"{option[0]}{Uri.EscapeDataString(option.Substring(1))}={Uri.EscapeDataString(value)}");
        }

        return string.Join("&", pairs);
    }
}
