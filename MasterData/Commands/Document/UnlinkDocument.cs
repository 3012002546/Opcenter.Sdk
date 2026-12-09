namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Removes the link between a certain Entity and the Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class UnlinkDocument
    : AppCommandBase<UnlinkDocument, UnlinkDocument.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlinkDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlinkDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the DocumentEntityLink to be unlinked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the DocumentEntityLink to be unlinked.
        /// </summary>
        public Guid Id { get; }
    }
}
