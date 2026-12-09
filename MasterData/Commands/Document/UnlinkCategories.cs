namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Unlink one or more Categories from a Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class UnlinkCategories
    : AppCommandBase<UnlinkCategories, UnlinkCategories.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlinkCategories(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlinkCategories.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="documentId">
        /// The primary key identifier of the Document.
        /// </param>
        /// <param name="categoryIds">
        /// List of primary key identifiers of the categories to unlink from Document.
        /// </param>
        public Request(Guid documentId, List<Guid> categoryIds)
        {
            ArgumentNullException.ThrowIfNull(categoryIds);

            DocumentId = documentId;
            CategoryIds = categoryIds;
        }

        /// <summary>
        /// The primary key identifier of the Document.
        /// </summary>
        public Guid DocumentId { get; }

        /// <summary>
        /// List of primary key identifiers of the categories to unlink from Document.
        /// </summary>
        public List<Guid> CategoryIds { get; }
    }
}
