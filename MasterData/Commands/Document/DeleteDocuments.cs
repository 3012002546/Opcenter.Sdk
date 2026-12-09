namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Deletes a list of existing Documents.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class DeleteDocuments
    : AppCommandBase<DeleteDocuments, DeleteDocuments.Request, DeleteDocuments.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteDocuments(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteDocuments.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The list of the primary key identifiers of the Documents Repository to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The list of the primary key identifiers of the Documents Repository to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteDocuments.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of Document not deleted
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
