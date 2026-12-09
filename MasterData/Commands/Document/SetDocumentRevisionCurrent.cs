namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Sets a Document Revision to Current.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class SetDocumentRevisionCurrent
    : AppCommandBase<SetDocumentRevisionCurrent, SetDocumentRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetDocumentRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetDocumentRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Document.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Document.
        /// </summary>
        public Guid Id { get; }
    }
}
