namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Deletes an existing Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class DeleteDocument
    : AppCommandBase<DeleteDocument, DeleteDocument.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Document to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Document to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
