namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Locks a Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class LockDocument
    : AppCommandBase<LockDocument, LockDocument.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Document to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Document to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
