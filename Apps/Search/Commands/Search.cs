using Opcenter.Sdk.Apps.Search.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Search.Commands;

/// <summary>
/// This command is used to trigger a search request.
/// </summary>
[OpcenterApp(OpcenterApps.Search)]
public sealed class Search
    : AppCommandBase<Search, Search.Request, Search.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public Search(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Search App command Search.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="context">
        /// The Opcenter Context value.
        /// </param>
        /// <param name="queries">
        /// The Opcenter Queries value.
        /// </param>
        /// <param name="searchId">
        /// The Opcenter SearchId value.
        /// </param>
        public Request(Context context, List<SearchQuery> queries, Guid searchId)
        {
            ArgumentNullException.ThrowIfNull(context);
            Context = context;
            ArgumentNullException.ThrowIfNull(queries);
            Queries = queries;
            SearchId = searchId;
        }

        /// <summary>
        /// The Context of the search. It may be used by the subscribers to the SearchRequested event to
        /// further refine the search.
        /// </summary>
        public Context Context { get; init; }

        /// <summary>
        /// The list of SearchQueries used to run the search.
        /// </summary>
        public List<SearchQuery> Queries { get; init; }

        /// <summary>
        /// The unique identifier of the initiator of the Search Request. It is used to return the results
        /// from the subscribers to the SearchRequested event to the initiator of the request.
        /// </summary>
        public Guid SearchId { get; init; }

        /// <summary>
        /// The unique identifier associated to one specific call of the Search command. It is used to
        /// associate the results from the subscribers to the SearchRequested event with the specific call
        /// that triggered the event. If empty, a new identifier will be generated each time the command is
        /// called, and its value will be propagated in output and to the SearchRequested event.
        /// </summary>
        public Guid? RequestId { get; init; }
    }

    /// <summary>
    /// Output of the Search App command Search.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique identifier associated to one specific call of the Search command. It is used to
        /// associate the results from the subscribers to the SearchRequested event with the specific call
        /// that triggered the event.
        /// </summary>
        public Guid RequestId { get; init; }
    }
}
