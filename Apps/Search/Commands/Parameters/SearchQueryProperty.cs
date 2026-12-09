namespace Opcenter.Sdk.Apps.Search.Commands.Parameters;

/// <summary>
/// Use this parameter type to define a search query property.
/// </summary>
public sealed class SearchQueryProperty
{
    /// <summary>
    /// Creates the SearchQueryProperty payload with its required fields.
    /// </summary>
    /// <param name="propertyName">
    /// The Opcenter PropertyName value.
    /// </param>
    /// <param name="propertyValues">
    /// The Opcenter PropertyValues value.
    /// </param>
    public SearchQueryProperty(string propertyName, List<string> propertyValues)
    {
        ArgumentNullException.ThrowIfNull(propertyName);
        PropertyName = propertyName;
        ArgumentNullException.ThrowIfNull(propertyValues);
        PropertyValues = propertyValues;
    }

    /// <summary>
    /// The name of the property. Maximum length is 255.
    /// </summary>
    public string PropertyName { get; init; }

    /// <summary>
    /// List of values of the property.
    /// </summary>
    public List<string> PropertyValues { get; init; }
}
