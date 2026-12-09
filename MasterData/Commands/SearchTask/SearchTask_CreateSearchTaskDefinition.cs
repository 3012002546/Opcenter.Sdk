using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SearchTask;

/// <summary>
/// Creates a new Search Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.SearchTask)]
public sealed class SearchTask_CreateSearchTaskDefinition
    : AppCommandBase<SearchTask_CreateSearchTaskDefinition, SearchTask_CreateSearchTaskDefinition.Request, SearchTask_CreateSearchTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SearchTask_CreateSearchTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SearchTask_CreateSearchTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the SearchTask Definition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the SearchTask Definition. Maximum length: 128.
        /// </param>
        /// <param name="maxHitsAllowed">
        /// The maximum number of Hit elements a search can return.
        /// </param>
        /// <param name="pageSize">
        /// The number of Hit elements to be displayed on a single page.
        /// </param>
        /// <param name="searchBarVisible">
        /// TRUE, if the search bar has to be displayed in the Search Task Execution screen; FALSE otherwise.
        /// </param>
        /// <param name="searchProvider">
        /// The Search Provider that has to answer the search query. Maximum length: 255
        /// </param>
        /// <param name="searchParameters">
        /// The list of parameters that are associated with the SearchTask Definition. They correspond to the
        /// properties of the entity managed by the search provider.
        /// </param>
        public Request(
            string nId,
            string revision,
            int maxHitsAllowed,
            int pageSize,
            bool searchBarVisible,
            string searchProvider,
            List<Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterParameterType> searchParameters)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(searchProvider);
            ArgumentNullException.ThrowIfNull(searchParameters);

            NId = nId;
            Revision = revision;
            MaxHitsAllowed = maxHitsAllowed;
            PageSize = pageSize;
            SearchBarVisible = searchBarVisible;
            SearchProvider = searchProvider;
            SearchParameters = searchParameters;
        }

        /// <summary>
        /// The natural key identifier of the SearchTask Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the SearchTask Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the SearchTask Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The revision of the SearchTask Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The maximum number of Hit elements a search can return.
        /// </summary>
        public int MaxHitsAllowed { get; }

        /// <summary>
        /// The number of Hit elements to be displayed on a single page.
        /// </summary>
        public int PageSize { get; }

        /// <summary>
        /// TRUE, if the search bar has to be displayed in the Search Task Execution screen; FALSE otherwise.
        /// </summary>
        public bool SearchBarVisible { get; }

        /// <summary>
        /// The Search Provider that has to answer the search query. Maximum length: 255
        /// </summary>
        public string SearchProvider { get; }

        /// <summary>
        /// The list of parameters that are associated with the SearchTask Definition. They correspond to the
        /// properties of the entity managed by the search provider.
        /// </summary>
        public List<TaskDefinitionParameterParameterType> SearchParameters { get; }
    }

    /// <summary>
    /// The result returned by SearchTask_CreateSearchTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new SearchTask Definition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }
    }
}
