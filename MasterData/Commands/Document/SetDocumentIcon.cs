namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Associates a new icon to the Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class SetDocumentIcon
    : AppCommandBase<SetDocumentIcon, SetDocumentIcon.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetDocumentIcon(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetDocumentIcon.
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

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? NewIcon { get; init; }
    }
}
