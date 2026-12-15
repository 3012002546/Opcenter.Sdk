using Opcenter.Sdk.Librarys.TSK_MS.Entities;

namespace Opcenter.Sdk.Librarys.SearchTask_MS.Facets;

/// <summary>
/// The SearchTaskDefinition facet published by SearchTask_MS for TaskDefinition.
/// </summary>
public interface ISearchTaskDefinition : ITaskDefinitionFacet
{
    /// <summary>
    /// The maximum number of Hit elements a search can return.
    /// </summary>
    int? MaxHitsAllowed { get; }

    /// <summary>
    /// The number of Hit elements to be displayed on a single page.
    /// </summary>
    int? PageSize { get; }

    /// <summary>
    /// TRUE, if the search bar has to be displayed in the Search Task Execution screen; FALSE otherwise.
    /// </summary>
    bool? SearchBarVisible { get; }

    /// <summary>
    /// The Search Provider that has to answer the search query. Maximum length: 255
    /// </summary>
    string? SearchProvider { get; }
}

/// <summary>
/// The SearchTask_MS extension of TaskDefinition.
/// </summary>
public sealed class SearchTaskDefinition : TaskDefinitionFacet, ISearchTaskDefinition
{
    /// <inheritdoc />
    public int? MaxHitsAllowed { get; set; }

    /// <inheritdoc />
    public int? PageSize { get; set; }

    /// <inheritdoc />
    public bool? SearchBarVisible { get; set; }

    /// <inheritdoc />
    public string? SearchProvider { get; set; }
}
