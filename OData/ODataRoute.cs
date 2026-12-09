namespace Opcenter.Sdk;

internal static class ODataRoute
{
    internal static void ValidateSegment(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value) || value is "." or ".." || Uri.EscapeDataString(value) != value)
        {
            throw new ArgumentException("The name must be a single OData URL path segment.", parameterName);
        }
    }
}
