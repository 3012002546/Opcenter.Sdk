namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Deletes an existing DocumentCategory
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class DeleteDocumentCategory
    : AppCommandBase<DeleteDocumentCategory, DeleteDocumentCategory.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteDocumentCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteDocumentCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the DocumentCategory to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the DocumentCategory to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
