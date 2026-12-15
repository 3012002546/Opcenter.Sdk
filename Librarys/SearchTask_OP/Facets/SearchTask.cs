using Opcenter.Sdk.Librarys.TSK_OP.Entities;

namespace Opcenter.Sdk.Librarys.SearchTask_OP.Facets;

/// <summary>
/// The SearchTask facet published by SearchTask_OP for Task.
/// </summary>
public interface ISearchTask : ITaskFacet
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
    /// The Search Provider that has to answer the search Query. Maximum length: 255
    /// </summary>
    string? SearchProvider { get; }
}

/// <summary>
/// The SearchTask_OP extension of Task.
/// </summary>
public sealed class SearchTask : TaskFacet, ISearchTask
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
