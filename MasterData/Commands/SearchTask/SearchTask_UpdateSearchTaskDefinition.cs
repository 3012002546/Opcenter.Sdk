namespace Opcenter.Sdk.MasterData.Commands.SearchTask;

/// <summary>
/// Updates one or more properties of an existing SearchTask Definition.
/// </summary>
[OpcenterApp(OpcenterApps.SearchTask)]
public sealed class SearchTask_UpdateSearchTaskDefinition
    : AppCommandBase<SearchTask_UpdateSearchTaskDefinition, SearchTask_UpdateSearchTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SearchTask_UpdateSearchTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SearchTask_UpdateSearchTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the SearchTask Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The name assigned to the SearchTask Definition. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the SearchTask Definition. Maximum length: 512
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The maximum number of Hit elements a search can return.
        /// </summary>
        public int? MaxHitsAllowed { get; init; }

        /// <summary>
        /// The number of Hit elements to be displayed on a single page.
        /// </summary>
        public int? PageSize { get; init; }

        /// <summary>
        /// TRUE, if the search bar must be displayed in the search screen; FALSE otherwise.
        /// </summary>
        public bool? SearchBarVisible { get; init; }

        /// <summary>
        /// The Search Provider that has to answer the search query. Maximum length: 255
        /// </summary>
        public string? SearchProvider { get; init; }

        /// <summary>
        /// The primary key identifier of the SearchTask Definition.
        /// </summary>
        public Guid Id { get; }
    }
}
