namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Link one or more Categories to a Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class LinkCategories
    : AppCommandBase<LinkCategories, LinkCategories.Request, LinkCategories.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LinkCategories(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LinkCategories.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="documentId">
        /// The primary key identifier of the Document.
        /// </param>
        /// <param name="documentCategoryNIds">
        /// The list of Categories NId to link.
        /// </param>
        public Request(Guid documentId, List<string> documentCategoryNIds)
        {
            ArgumentNullException.ThrowIfNull(documentCategoryNIds);

            DocumentId = documentId;
            DocumentCategoryNIds = documentCategoryNIds;
        }

        /// <summary>
        /// The primary key identifier of the Document.
        /// </summary>
        public Guid DocumentId { get; }

        /// <summary>
        /// The list of Categories NId to link.
        /// </summary>
        public List<string> DocumentCategoryNIds { get; }
    }

    /// <summary>
    /// The result returned by LinkCategories.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the linked Categories.
        /// </summary>
        public List<Guid>? CategoryIds { get; init; }
    }
}
