namespace Opcenter.Sdk.Apps.Search.Commands.Parameters;

/// <summary>
/// Use this parameter type to define a search query.
/// </summary>
public sealed class SearchQuery
{
    /// <summary>
    /// Creates the SearchQuery payload with its required fields.
    /// </summary>
    /// <param name="entityName">
    /// The Opcenter EntityName value.
    /// </param>
    public SearchQuery(string entityName)
    {
        ArgumentNullException.ThrowIfNull(entityName);
        EntityName = entityName;
    }

    /// <summary>
    /// The name of the entity. Maximum length is 255.
    /// </summary>
    public string EntityName { get; init; }

    /// <summary>
    /// The properties of the entity.
    /// </summary>
    public List<SearchQueryProperty>? Properties { get; init; }
}
